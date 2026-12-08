// Subway Surfers mod menu v3 (local wallet only, personal use)
// v3 fixes vs v2 (v2 crashed on launch):
//  * Java.retain() the Activity before using it later (stale local ref = ART abort)
//  * wait for il2cpp_init + attach the Frida thread before calling any il2cpp API
//  * only scan Assembly-CSharp, never touch methods whose shape we do not expect
//  * everything is wrapped so a failure disables the feature instead of killing the game
//  * logs to  <app external files>/ssmod.log  (no adb needed), incl. class/method dump

var TAG = "SSMOD";
var CFG = {
    walletClass: "Wallet",
    coinAdd:   ["AddCoins"],
    coinSpend: ["SpendCoins", "DeductCoins", "RemoveCoins"],
    keyAdd:    ["AddKeys"],
    keySpend:  ["SpendKeys", "DeductKeys", "RemoveKeys"],
    dumpHints: ["wallet", "coin", "currency", "key", "inventory", "purchase"]
};

var State = { coins: true, keys: true };
var H = { wallet: null, addCoins: null, addKeys: null };
var exp = {};
var curAct = null;
var menuRoot = null;
var il2cppSetupDone = false;

// ---------------- logging ----------------
var pendingLogs = [];
var logPath = null;
function log(s) {
    try { console.log("[" + TAG + "] " + s); } catch (e) {}
    pendingLogs.push(new Date().toISOString().substr(11, 8) + " " + s);
    flushLogs();
}
var flushing = false;
function flushLogs() {
    if (flushing || pendingLogs.length === 0 || !Java.available) return;
    flushing = true;
    try {
        Java.perform(function () {
            try {
                var app = Java.use("android.app.ActivityThread").currentApplication();
                if (!app) return;
                if (!logPath) {
                    var dir = app.getExternalFilesDir(null);
                    if (!dir) return;
                    logPath = dir.getAbsolutePath() + "/ssmod.log";
                }
                var FW = Java.use("java.io.FileWriter");
                var w = FW.$new(logPath, true);
                var lines = pendingLogs.splice(0, pendingLogs.length);
                w.write(lines.join("\n") + "\n");
                w.close();
            } catch (e) { /* keep pending, retry later */ }
        });
    } catch (e) {}
    flushing = false;
}
setInterval(flushLogs, 3000);

// ---------------- IL2CPP ----------------
function resolveExports(mod) {
    function nf(name, ret, args, optional) {
        var p = mod.findExportByName(name);
        if (!p) { if (optional) return null; throw new Error("missing export " + name); }
        return new NativeFunction(p, ret, args);
    }
    exp.domain_get = nf("il2cpp_domain_get", "pointer", []);
    exp.domain_get_assemblies = nf("il2cpp_domain_get_assemblies", "pointer", ["pointer", "pointer"]);
    exp.assembly_get_image = nf("il2cpp_assembly_get_image", "pointer", ["pointer"]);
    exp.image_get_name = nf("il2cpp_image_get_name", "pointer", ["pointer"]);
    exp.image_get_class_count = nf("il2cpp_image_get_class_count", "uint32", ["pointer"]);
    exp.image_get_class = nf("il2cpp_image_get_class", "pointer", ["pointer", "uint32"]);
    exp.class_get_name = nf("il2cpp_class_get_name", "pointer", ["pointer"]);
    exp.class_get_methods = nf("il2cpp_class_get_methods", "pointer", ["pointer", "pointer"]);
    exp.method_get_name = nf("il2cpp_method_get_name", "pointer", ["pointer"]);
    exp.method_get_param_count = nf("il2cpp_method_get_param_count", "int", ["pointer"]);
    exp.method_is_instance = nf("il2cpp_method_is_instance", "bool", ["pointer"], true);
    exp.thread_attach = nf("il2cpp_thread_attach", "pointer", ["pointer"]);
}

function gameImage() {
    var dom = exp.domain_get();
    if (dom.isNull()) return null;
    var sizePtr = Memory.alloc(Process.pointerSize);
    var asms = exp.domain_get_assemblies(dom, sizePtr);
    if (asms.isNull()) return null;
    var count = sizePtr.readUInt();
    for (var i = 0; i < count; i++) {
        var img = exp.assembly_get_image(asms.add(i * Process.pointerSize).readPointer());
        if (img.isNull()) continue;
        var nm = exp.image_get_name(img).readCString();
        if (nm && nm.indexOf("Assembly-CSharp") === 0) return img;
    }
    return null;
}

function listMethods(klass) {
    var out = [];
    var iter = Memory.alloc(Process.pointerSize);
    iter.writePointer(NULL);
    var m;
    var guard = 0;
    while (guard++ < 500 && !(m = exp.class_get_methods(klass, iter)).isNull()) {
        out.push({ info: m, name: exp.method_get_name(m).readCString(), params: exp.method_get_param_count(m) });
    }
    return out;
}

function dumpCandidates(img) {
    var n = exp.image_get_class_count(img);
    log("Assembly-CSharp has " + n + " classes; dumping candidates");
    var shown = 0;
    for (var i = 0; i < n && shown < 40; i++) {
        var k = exp.image_get_class(img, i);
        var cn = exp.class_get_name(k).readCString() || "";
        var low = cn.toLowerCase();
        var hit = false;
        for (var h = 0; h < CFG.dumpHints.length; h++) if (low.indexOf(CFG.dumpHints[h]) >= 0) { hit = true; break; }
        if (!hit) continue;
        shown++;
        var ms = [];
        try { listMethods(k).slice(0, 30).forEach(function (m) { ms.push(m.name + "/" + m.params); }); } catch (e) {}
        log("class " + cn + ": " + ms.join(", "));
    }
}

function findClass(img, target) {
    var n = exp.image_get_class_count(img);
    for (var i = 0; i < n; i++) {
        var k = exp.image_get_class(img, i);
        if (exp.class_get_name(k).readCString() === target) return k;
    }
    return null;
}

function hookWallet(img) {
    var klass = findClass(img, CFG.walletClass);
    if (!klass) { log("class not found: " + CFG.walletClass + " (see dump above, adjust CFG)"); return false; }
    var n = 0;
    listMethods(klass).forEach(function (m) {
        try {
            var isCoinAdd = CFG.coinAdd.indexOf(m.name) >= 0;
            var isKeyAdd = CFG.keyAdd.indexOf(m.name) >= 0;
            var isCoinSpend = CFG.coinSpend.indexOf(m.name) >= 0;
            var isKeySpend = CFG.keySpend.indexOf(m.name) >= 0;
            if (!(isCoinAdd || isKeyAdd || isCoinSpend || isKeySpend)) return;
            if (exp.method_is_instance && !exp.method_is_instance(m.info)) { log("skip static " + m.name); return; }
            if (m.params < 1 || m.params > 3) { log("skip odd arity " + m.name + "/" + m.params); return; }
            var fn = m.info.readPointer(); // MethodInfo.methodPointer
            if (fn.isNull()) return;

            if (isCoinAdd || isKeyAdd) {
                var types = ["pointer", "int"];
                for (var i = 1; i < m.params; i++) types.push("pointer");
                types.push("pointer"); // trailing MethodInfo*
                var entry = { fn: new NativeFunction(fn, "void", types), arity: types.length };
                if (isCoinAdd) H.addCoins = entry; else H.addKeys = entry;
                Interceptor.attach(fn, { onEnter: function (a) { H.wallet = a[0]; } });
            } else {
                Interceptor.attach(fn, {
                    onEnter: function (a) {
                        if ((isCoinSpend && State.coins) || (isKeySpend && State.keys)) a[1] = ptr(0);
                    }
                });
            }
            n++;
            log("hooked " + m.name + "/" + m.params);
        } catch (e) { log("hook failed " + m.name + ": " + e); }
    });
    return n > 0;
}

function setupIl2cpp(mod, tries) {
    if (il2cppSetupDone) return;
    try {
        if (!exp.domain_get) resolveExports(mod);
        var dom = exp.domain_get();
        if (dom.isNull()) throw new Error("domain not ready");
        exp.thread_attach(dom);
        var img = gameImage();
        if (!img) throw new Error("Assembly-CSharp not loaded yet");
        il2cppSetupDone = true;
        log("il2cpp ready");
        try { dumpCandidates(img); } catch (e) { log("dump failed: " + e); }
        log("wallet hooked: " + hookWallet(img));
    } catch (e) {
        if (tries < 40) setTimeout(function () { setupIl2cpp(mod, tries + 1); }, 1500);
        else log("il2cpp setup gave up: " + e);
    }
}

var il2cppWatching = false;
function onIl2cppModule(mod, alreadyLoaded) {
    if (il2cppWatching) return;
    il2cppWatching = true;
    log("libil2cpp.so " + (alreadyLoaded ? "already loaded" : "just loaded"));
    var init = mod.findExportByName("il2cpp_init");
    if (init && !alreadyLoaded) {
        Interceptor.attach(init, {
            onLeave: function () { setTimeout(function () { setupIl2cpp(mod, 0); }, 4000); }
        });
    } else {
        setTimeout(function () { setupIl2cpp(mod, 0); }, 8000);
    }
}

function watchIl2cpp() {
    var mod = Process.findModuleByName("libil2cpp.so");
    if (mod) { onIl2cppModule(mod, true); return; }
    var names = ["android_dlopen_ext", "dlopen"];
    names.forEach(function (nm) {
        var p = Module.findExportByName(null, nm);
        if (!p) return;
        Interceptor.attach(p, {
            onEnter: function (a) {
                try { this.path = a[0].isNull() ? null : a[0].readCString(); } catch (e) { this.path = null; }
            },
            onLeave: function () {
                if (this.path && this.path.indexOf("libil2cpp.so") >= 0) {
                    var m = Process.findModuleByName("libil2cpp.so");
                    if (m) onIl2cppModule(m, false);
                }
            }
        });
    });
}

// ---------------- give / toast ----------------
function give(kind, amount) {
    var e = kind === "coins" ? H.addCoins : H.addKeys;
    if (!e) { toast("No add method hooked for " + kind); return; }
    if (!H.wallet) { toast("Open the shop or finish a run once, then retry"); return; }
    try {
        exp.thread_attach(exp.domain_get());
        var args = [H.wallet, amount];
        for (var i = 2; i < e.arity; i++) args.push(NULL);
        e.fn.apply(null, args);
        toast("+" + amount + " " + kind);
    } catch (err) {
        log("give failed: " + err);
        toast("Failed: " + err);
    }
}

function toast(msg) {
    try {
        Java.scheduleOnMainThread(function () {
            try {
                if (!curAct) return;
                var Toast = Java.use("android.widget.Toast");
                var Str = Java.use("java.lang.String");
                Toast.makeText(curAct, Str.$new(String(msg)), 0).show();
            } catch (e) { log("toast failed: " + e); }
        });
    } catch (e) {}
}

// ---------------- Menu UI ----------------
var uid = 0;
function buildMenu(act) {
    curAct = act;
    Java.scheduleOnMainThread(function () {
        try {
            var Color = Java.use("android.graphics.Color");
            var GD = Java.use("android.graphics.drawable.GradientDrawable");
            var LL = Java.use("android.widget.LinearLayout");
            var LLP = Java.use("android.widget.LinearLayout$LayoutParams");
            var TV = Java.use("android.widget.TextView");
            var ViewGroup = Java.use("android.view.ViewGroup");
            var FLP = Java.use("android.widget.FrameLayout$LayoutParams");
            var ME = Java.use("android.view.MotionEvent");
            var ClickL = Java.use("android.view.View$OnClickListener");
            var TouchL = Java.use("android.view.View$OnTouchListener");
            var JStr = Java.use("java.lang.String");

            if (menuRoot) {
                try {
                    var old = menuRoot.getParent();
                    if (old) Java.cast(old, ViewGroup).removeView(menuRoot);
                } catch (e) {}
                menuRoot = null;
            }

            var density = act.getResources().getDisplayMetrics().density.value;
            function dp(v) { return Math.round(v * density); }
            function bg(color, radius, stroke) {
                var g = GD.$new();
                g.setColor(Color.parseColor(color));
                g.setCornerRadius(dp(radius));
                if (stroke) g.setStroke(dp(1.5), Color.parseColor(stroke));
                return g;
            }
            function onClick(fn) {
                return Java.registerClass({
                    name: "com.ssmod.Click" + (uid++),
                    implements: [ClickL],
                    methods: { onClick: function (v) { try { fn(); } catch (e) { log("click: " + e); } } }
                }).$new();
            }
            function onTouch(fn) {
                return Java.registerClass({
                    name: "com.ssmod.Touch" + (uid++),
                    implements: [TouchL],
                    methods: { onTouch: function (v, e) { try { return fn(Java.cast(e, ME)); } catch (x) { log("touch: " + x); return false; } } }
                }).$new();
            }
            function label(text, color, sizeSp) {
                var t = TV.$new(act);
                t.setText(JStr.$new(text));
                t.setTextColor(Color.parseColor(color));
                t.setTextSize(sizeSp);
                return t;
            }
            function add(parent, child, topMargin) {
                var lp = LLP.$new(-1, -2);
                lp.setMargins(0, dp(topMargin === undefined ? 6 : topMargin), 0, 0);
                parent.addView(child, lp);
            }
            function mkBtn(text, color, fn) {
                var b = label(text, "#ffffff", 13);
                b.setGravity(17);
                b.setPadding(dp(12), dp(9), dp(12), dp(9));
                b.setBackground(bg(color, 10));
                b.setOnClickListener(onClick(function () { fn(b); }));
                return b;
            }
            function mkToggle(text, key) {
                function paint(b) {
                    b.setText(JStr.$new(text + ": " + (State[key] ? "ON" : "OFF")));
                    b.setBackground(bg(State[key] ? "#2e7d32" : "#c62828", 10));
                }
                var b = mkBtn(text, "#2e7d32", function (self) { State[key] = !State[key]; paint(self); });
                paint(b);
                return b;
            }
            function row(btns) {
                var r = LL.$new(act);
                r.setOrientation(0);
                btns.forEach(function (b, i) {
                    var lp = LLP.$new(0, -2, 1.0);
                    lp.setMargins(i === 0 ? 0 : dp(6), 0, 0, 0);
                    r.addView(b, lp);
                });
                return r;
            }

            var root = LL.$new(act);
            root.setOrientation(1);
            root.setPadding(dp(10), dp(8), dp(10), dp(10));
            root.setMinimumWidth(dp(210));
            root.setBackground(bg("#ee14141f", 16, "#7c4dff"));

            var header = label("\u2630  SS MENU  (tap = fold, drag = move)", "#b39ddb", 12);
            header.setPadding(0, dp(4), 0, dp(4));
            root.addView(header);

            var body = LL.$new(act);
            body.setOrientation(1);
            root.addView(body);

            add(body, label("WALLET", "#9e9e9e", 10), 4);
            add(body, mkToggle("Unlimited Coins", "coins"));
            add(body, mkToggle("Unlimited Keys", "keys"));
            add(body, label("ADD COINS", "#9e9e9e", 10), 10);
            add(body, row([
                mkBtn("+1K", "#5e35b1", function () { give("coins", 1000); }),
                mkBtn("+10K", "#5e35b1", function () { give("coins", 10000); }),
                mkBtn("+100K", "#5e35b1", function () { give("coins", 100000); })
            ]));
            add(body, label("ADD KEYS", "#9e9e9e", 10), 10);
            add(body, row([
                mkBtn("+5", "#00838f", function () { give("keys", 5); }),
                mkBtn("+25", "#00838f", function () { give("keys", 25); }),
                mkBtn("+100", "#00838f", function () { give("keys", 100); })
            ]));

            var dx = 0, dy = 0, sx = 0, sy = 0, moved = false, folded = false;
            header.setOnTouchListener(onTouch(function (e) {
                var a = e.getAction();
                if (a === 0) { sx = e.getRawX(); sy = e.getRawY(); dx = root.getX() - sx; dy = root.getY() - sy; moved = false; return true; }
                if (a === 2) {
                    var nx = e.getRawX(), ny = e.getRawY();
                    if (Math.abs(nx - sx) > dp(6) || Math.abs(ny - sy) > dp(6)) moved = true;
                    if (moved) { root.setX(nx + dx); root.setY(ny + dy); }
                    return true;
                }
                if (a === 1) { if (!moved) { folded = !folded; body.setVisibility(folded ? 8 : 0); } return true; }
                return false;
            }));

            var decor = Java.cast(act.getWindow().getDecorView(), ViewGroup);
            decor.addView(root, FLP.$new(-2, -2));
            root.setX(dp(12));
            root.setY(dp(90));
            menuRoot = root;
            log("menu attached to " + act.getClass().getName());
        } catch (e) {
            log("menu build failed: " + e + "\n" + e.stack);
        }
    });
}

function hookActivity() {
    Java.perform(function () {
        var Activity = Java.use("android.app.Activity");
        var last = null;
        Activity.onResume.implementation = function () {
            this.onResume();
            try {
                var name = this.getClass().getName();
                if (last !== name) {
                    last = name;
                    // IMPORTANT: `this` is only valid inside this call. Retain a global ref
                    // before using it from setTimeout / another thread (v2 crashed here).
                    var act = Java.retain(this);
                    setTimeout(function () { buildMenu(act); }, 1500);
                }
            } catch (e) { log("onResume hook: " + e); }
        };
        log("Activity.onResume hooked");
    });
}

// ---------------- Main ----------------
function main() {
    log("=== Subway Surfers mod v3, pid=" + Process.id + " ===");
    try { watchIl2cpp(); } catch (e) { log("watchIl2cpp failed: " + e); }
    try { hookActivity(); } catch (e) { log("hookActivity failed: " + e); }
}

setImmediate(main);
