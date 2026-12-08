// Subway Surfers mod menu v2 (local wallet only, personal use)
// Frida gadget script. The menu is attached to the game's own window,
// so it needs NO overlay permission. Untested against a real build.

var TAG = "SSMOD";
function log(s) { console.log("[" + TAG + "] " + s); }

// ---- Edit these after checking the Il2CppDumper output ----
var CFG = {
    walletClass: "Wallet",
    coinAdd:   ["AddCoins"],
    coinSpend: ["SpendCoins", "DeductCoins", "RemoveCoins"],
    keyAdd:    ["AddKeys"],
    keySpend:  ["SpendKeys", "DeductKeys", "RemoveKeys"]
};

var State = { coins: true, keys: true };
var H = { wallet: null, addCoins: null, addKeys: null };
var exp = {};
var curAct = null;
var menuRoot = null;

// ---------- IL2CPP helpers ----------
function getIl2CppModule() {
    var mods = Process.enumerateModules();
    for (var i = 0; i < mods.length; i++) {
        if (mods[i].name.indexOf("il2cpp") !== -1) return mods[i];
    }
    return null;
}

function resolveExports(mod) {
    function nf(name, ret, args) { return new NativeFunction(mod.getExportByName(name), ret, args); }
    exp.domain_get = nf("il2cpp_domain_get", "pointer", []);
    exp.domain_get_assemblies = nf("il2cpp_domain_get_assemblies", "pointer", ["pointer", "pointer"]);
    exp.assembly_get_image = nf("il2cpp_assembly_get_image", "pointer", ["pointer"]);
    exp.image_get_class_count = nf("il2cpp_image_get_class_count", "uint32", ["pointer"]);
    exp.image_get_class = nf("il2cpp_image_get_class", "pointer", ["pointer", "uint32"]);
    exp.class_get_name = nf("il2cpp_class_get_name", "pointer", ["pointer"]);
    exp.class_get_methods = nf("il2cpp_class_get_methods", "pointer", ["pointer", "pointer"]);
    exp.method_get_name = nf("il2cpp_method_get_name", "pointer", ["pointer"]);
    exp.method_get_param_count = nf("il2cpp_method_get_param_count", "int", ["pointer"]);
    exp.thread_attach = nf("il2cpp_thread_attach", "pointer", ["pointer"]);
}

function findClassByName(target) {
    var domain = exp.domain_get();
    var sizePtr = Memory.alloc(Process.pointerSize);
    var asms = exp.domain_get_assemblies(domain, sizePtr);
    var count = sizePtr.readUInt();
    for (var i = 0; i < count; i++) {
        var image = exp.assembly_get_image(asms.add(i * Process.pointerSize).readPointer());
        var n = exp.image_get_class_count(image);
        for (var j = 0; j < n; j++) {
            var k = exp.image_get_class(image, j);
            if (exp.class_get_name(k).readCString() === target) return k;
        }
    }
    return null;
}

function listMethods(klass) {
    var out = [];
    var iter = Memory.alloc(Process.pointerSize);
    iter.writePointer(NULL);
    var m;
    while (!(m = exp.class_get_methods(klass, iter)).isNull()) {
        out.push({ info: m, name: exp.method_get_name(m).readCString(), params: exp.method_get_param_count(m) });
    }
    return out;
}

// ---------- Hooks (all driven by the menu toggles) ----------
function hookWallet() {
    var klass = findClassByName(CFG.walletClass);
    if (!klass) { log("class not found: " + CFG.walletClass); return false; }
    var n = 0;
    listMethods(klass).forEach(function (m) {
        var fn = m.info.readPointer(); // MethodInfo.methodPointer is the first field
        var isCoinAdd = CFG.coinAdd.indexOf(m.name) >= 0;
        var isKeyAdd = CFG.keyAdd.indexOf(m.name) >= 0;
        var isCoinSpend = CFG.coinSpend.indexOf(m.name) >= 0;
        var isKeySpend = CFG.keySpend.indexOf(m.name) >= 0;

        if (isCoinAdd || isKeyAdd) {
            // this + params + trailing MethodInfo*
            var types = ["pointer", "int"];
            for (var i = 1; i < m.params; i++) types.push("pointer");
            types.push("pointer");
            var entry = { fn: new NativeFunction(fn, "void", types), arity: types.length };
            if (isCoinAdd) H.addCoins = entry; else H.addKeys = entry;
            Interceptor.attach(fn, { onEnter: function (a) { H.wallet = a[0]; } });
            n++;
        } else if (isCoinSpend || isKeySpend) {
            // zero the amount (first int arg) while the toggle is on
            Interceptor.attach(fn, {
                onEnter: function (a) {
                    if ((isCoinSpend && State.coins) || (isKeySpend && State.keys)) a[1] = ptr(0);
                }
            });
            n++;
        }
        if (n > 0 && (isCoinAdd || isKeyAdd || isCoinSpend || isKeySpend)) log("hooked " + m.name);
    });
    return n > 0;
}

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
    Java.scheduleOnMainThread(function () {
        try {
            var Toast = Java.use("android.widget.Toast");
            var Str = Java.use("java.lang.String");
            Toast.makeText(curAct, Str.$new(String(msg)), 0).show();
        } catch (e) { log("toast failed: " + e); }
    });
}

// ---------- Menu UI ----------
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

            if (menuRoot) {
                try {
                    var old = menuRoot.getParent();
                    if (old) Java.cast(old, ViewGroup).removeView(menuRoot);
                } catch (e) {}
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
                t.setText(Java.use("java.lang.String").$new(text));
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
                    b.setText(Java.use("java.lang.String").$new(text + ": " + (State[key] ? "ON" : "OFF")));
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

            // drag + fold
            var dx = 0, dy = 0, sx = 0, sy = 0, moved = false, folded = false;
            header.setOnTouchListener(onTouch(function (e) {
                var a = e.getAction();
                if (a === 0) {
                    sx = e.getRawX(); sy = e.getRawY();
                    dx = root.getX() - sx; dy = root.getY() - sy;
                    moved = false;
                    return true;
                }
                if (a === 2) {
                    var nx = e.getRawX(), ny = e.getRawY();
                    if (Math.abs(nx - sx) > dp(6) || Math.abs(ny - sy) > dp(6)) moved = true;
                    if (moved) { root.setX(nx + dx); root.setY(ny + dy); }
                    return true;
                }
                if (a === 1) {
                    if (!moved) { folded = !folded; body.setVisibility(folded ? 8 : 0); }
                    return true;
                }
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
            var name = this.getClass().getName();
            if (last !== name) {
                last = name;
                var act = this;
                setTimeout(function () { buildMenu(act); }, 1200);
            }
        };
    });
}

// ---------- Main ----------
function main() {
    log("=== Subway Surfers mod v2, pid=" + Process.id + " ===");
    var tries = 0;
    var timer = setInterval(function () {
        tries++;
        var mod = getIl2CppModule();
        if (mod) {
            clearInterval(timer);
            try {
                resolveExports(mod);
                log("wallet hooked: " + hookWallet());
            } catch (e) { log("hook setup failed: " + e + "\n" + e.stack); }
        } else if (tries > 60) {
            clearInterval(timer);
            log("il2cpp module never appeared");
        }
    }, 500);
    hookActivity();
}

setImmediate(main);
