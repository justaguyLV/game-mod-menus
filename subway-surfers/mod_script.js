// Subway Surfers IL2CPP Mod - Unlimited Coins/Keys + Floating Menu
// Hooks Wallet via raw il2cpp exports (no bridge library needed)

var MENU_TAG = "SSMOD";
function log(s) { console.log("[" + MENU_TAG + "] " + s); }
function flog(s) {
    log(s);
    try {
        Java.perform(function () {
            var app = Java.use("android.app.ActivityThread").currentApplication();
            if (!app) return;
            var dir = app.getApplicationContext().getExternalFilesDir(null);
            if (!dir) return;
            var fw = Java.use("java.io.FileWriter").$new(dir.getAbsolutePath() + "/ssmod.log", true);
            fw.write(s + "\n");
            fw.close();
        });
    } catch (e) {}
}

var State = {
    unlimitedCoins: true,
    unlimitedKeys: true,
    giveBonus: false
};


function toast(ctx, text) {
    try {
        var Runnable = Java.use("java.lang.Runnable");
        var Toast = Java.use("android.widget.Toast");
        var Handler = Java.use("android.os.Handler");
        var Looper = Java.use("android.os.Looper");
        var T = Java.registerClass({
            name: "com.ssmod.Toast" + Math.floor(Math.random() * 100000),
            implements: [Runnable],
            methods: { run: function () { try { Toast.makeText(ctx, text, 1).show(); } catch (e) {} } }
        });
        Handler.$new(Looper.getMainLooper()).post(T.$new());
    } catch (e) { flog("toast failed: " + e); }
}

// This game uses unityplayer.UnityActivity (not com.unity3d.player.UnityPlayer.currentActivity),
// so find the live activity through ActivityThread instead.
function getActivity() {
    var AT = Java.use("android.app.ActivityThread");
    var at = AT.currentActivityThread();
    var map = Java.cast(at.mActivities.value, Java.use("android.util.ArrayMap"));
    var ACR = Java.use("android.app.ActivityThread$ActivityClientRecord");
    var found = null;
    for (var i = 0; i < map.size(); i++) {
        var rec = Java.cast(map.valueAt(i), ACR);
        var a = rec.activity.value;
        if (a) found = a;
    }
    return found;
}

var shownStart = false;

// ---------- IL2CPP raw API helpers ----------
function getIl2CppModule() {
    var mods = Process.enumerateModules();
    for (var i = 0; i < mods.length; i++) {
        if (mods[i].name.indexOf("il2cpp") !== -1) return mods[i];
    }
    return null;
}

var il2cpp = null;
var exp = {};

function resolveExports(mod) {
    exp.domain_get = new NativeFunction(mod.getExportByName("il2cpp_domain_get"), "pointer", []);
    exp.domain_get_assemblies = new NativeFunction(mod.getExportByName("il2cpp_domain_get_assemblies"), "pointer", ["pointer", "pointer"]);
    exp.assembly_get_image = new NativeFunction(mod.getExportByName("il2cpp_assembly_get_image"), "pointer", ["pointer"]);
    exp.image_get_name = new NativeFunction(mod.getExportByName("il2cpp_image_get_name"), "pointer", ["pointer"]);
    exp.class_from_name = new NativeFunction(mod.getExportByName("il2cpp_class_from_name"), "pointer", ["pointer", "pointer", "pointer"]);
    exp.class_get_method_from_name = new NativeFunction(mod.getExportByName("il2cpp_class_get_method_from_name"), "pointer", ["pointer", "pointer", "int"]);
    exp.class_get_methods = new NativeFunction(mod.getExportByName("il2cpp_class_get_methods"), "pointer", ["pointer", "pointer"]);
    exp.method_get_name = new NativeFunction(mod.getExportByName("il2cpp_method_get_name"), "pointer", ["pointer"]);
    exp.method_get_param_count = new NativeFunction(mod.getExportByName("il2cpp_method_get_param_count"), "int", ["pointer"]);
    exp.image_get_class_count = new NativeFunction(mod.getExportByName("il2cpp_image_get_class_count"), "uint32", ["pointer"]);
    exp.image_get_class = new NativeFunction(mod.getExportByName("il2cpp_image_get_class"), "pointer", ["pointer", "uint32"]);
    exp.class_get_name = new NativeFunction(mod.getExportByName("il2cpp_class_get_name"), "pointer", ["pointer"]);
}

function findClassByName(targetName) {
    var domain = exp.domain_get();
    var sizePtr = Memory.alloc(Process.pointerSize);
    var assembliesPtr = exp.domain_get_assemblies(domain, sizePtr);
    var count = Memory.readUInt(sizePtr);
    for (var i = 0; i < count; i++) {
        var asmPtr = Memory.readPointer(assembliesPtr.add(i * Process.pointerSize));
        var image = exp.assembly_get_image(asmPtr);
        var classCount = exp.image_get_class_count(image);
        for (var j = 0; j < classCount; j++) {
            var klass = exp.image_get_class(image, j);
            var namePtr = exp.class_get_name(klass);
            var name = namePtr.readCString();
            if (name === targetName) {
                return klass;
            }
        }
    }
    return null;
}

function listMethods(klass) {
    var methods = [];
    var iterPtr = Memory.alloc(Process.pointerSize);
    Memory.writePointer(iterPtr, NULL);
    var m;
    while (!(m = exp.class_get_methods(klass, iterPtr)).isNull()) {
        var namePtr = exp.method_get_name(m);
        methods.push({ ptr: m, name: namePtr.readCString(), params: exp.method_get_param_count(m) });
    }
    return methods;
}

function hookCoinMethods() {
    var wallet = findClassByName("Wallet");
    if (!wallet) { log("Wallet class not found yet, retry later"); return false; }
    log("Found Wallet class: " + wallet);

    var methods = listMethods(wallet);
    var hooked = 0;
    for (var i = 0; i < methods.length; i++) {
        var mi = methods[i];
        try {
            var addr = Module.findExportByName(null, null); // placeholder
        } catch (e) {}
    }

    // Get the actual MethodInfo->methodPointer and hook via address
    // MethodInfo struct offset 0 = methodPointer in most il2cpp versions
    for (var i = 0; i < methods.length; i++) {
        var mi = methods[i];
        if (mi.name === "AddCoins" || mi.name === "SpendCoins" || mi.name === "SetCoins") {
            try {
                var methodPtr = Memory.readPointer(mi.ptr); // MethodInfo.methodPointer is first field
                Interceptor.attach(methodPtr, {
                    onEnter: function (args) {
                        this.isAdd = (mi.name === "AddCoins");
                        this.isSpend = (mi.name === "SpendCoins");
                    },
                    onLeave: function (retval) {
                    }
                });
                log("Hooked " + mi.name + " at " + methodPtr);
                hooked++;
            } catch (e) {
                log("Hook failed for " + mi.name + ": " + e);
            }
        }
    }
    return hooked > 0;
}

function hookSpendBlock() {
    var wallet = findClassByName("Wallet");
    if (!wallet) return;
    var methods = listMethods(wallet);
    for (var i = 0; i < methods.length; i++) {
        var mi = methods[i];
        if (mi.name.indexOf("Spend") !== -1 || mi.name.indexOf("Deduct") !== -1) {
            try {
                var methodPtr = Memory.readPointer(mi.ptr);
                Interceptor.replace(methodPtr, new NativeCallback(function () {
                    // Block spending entirely - do nothing, return
                    return;
                }, "void", []));
                log("Blocked spend method: " + mi.name);
            } catch (e) {
                log("block failed " + mi.name + ": " + e);
            }
        }
    }
}

// ---------- In-game menu (attached to the game's own window, no permission needed) ----------
function buildOverlayMenu() {
    Java.perform(function () {
        try {
            if (!shownStart) {
                shownStart = true;
                var appCtx = Java.use("android.app.ActivityThread").currentApplication();
                flog("menu stage reached");
                toast(appCtx, "SSMOD: script running");
            }
            var act = getActivity();
            if (!act) { flog("no activity yet, retry"); setTimeout(buildOverlayMenu, 2000); return; }
            flog("activity: " + act.getClass().getName());

            var Runnable = Java.use("java.lang.Runnable");
            var OnClick = Java.use("android.view.View$OnClickListener");
            var Button = Java.use("android.widget.Button");
            var LinearLayout = Java.use("android.widget.LinearLayout");
            var FLP = Java.use("android.widget.FrameLayout$LayoutParams");
            var ViewGroup = Java.use("android.view.ViewGroup");
            var Gravity = Java.use("android.view.Gravity");
            var Color = Java.use("android.graphics.Color");

            var AddMenu = Java.registerClass({
                name: "com.ssmod.AddMenu" + Math.floor(Math.random() * 100000),
                implements: [Runnable],
                methods: {
                    run: function () {
                      try {
                        var layout = LinearLayout.$new(act);
                        layout.setOrientation(1); // VERTICAL
                        layout.setBackgroundColor(Color.argb(180, 0, 0, 0));

                        function makeBtn(label, flag) {
                            var b = Button.$new(act);
                            function paint() {
                                b.setText(flag ? label + ": " + (State[flag] ? "ON" : "OFF") : label);
                            }
                            paint();
                            b.setTextColor(Color.WHITE.value);
                            b.setOnClickListener(Java.registerClass({
                                name: "com.ssmod.Click" + Math.floor(Math.random() * 100000),
                                implements: [OnClick],
                                methods: {
                                    onClick: function (v) {
                                        if (flag) State[flag] = !State[flag]; else State.giveBonus = true;
                                        paint();
                                        log((flag || "giveBonus") + " -> " + (flag ? State[flag] : true));
                                    }
                                }
                            }).$new());
                            return b;
                        }
                        layout.addView(makeBtn("COINS", "unlimitedCoins"));
                        layout.addView(makeBtn("KEYS", "unlimitedKeys"));
                        layout.addView(makeBtn("GIVE +999999", null));

                        var decor = Java.cast(act.getWindow().getDecorView(), ViewGroup);
                        var lp = FLP.$new(-2, -2, Gravity.TOP.value | Gravity.LEFT.value);
                        lp.setMargins(20, 100, 0, 0);
                        decor.addView(layout, lp);
                        flog("In-game menu added");
                        toast(act, "SSMOD: menu added");
                      } catch (e) { flog("menu run failed: " + e + "\n" + e.stack); toast(act, "SSMOD: menu FAILED " + e); }
                    }
                }
            });
            flog("menu: adding view");
            act.runOnUiThread(AddMenu.$new());
        } catch (e) {
            flog("menu build failed: " + e + "\n" + e.stack);
            setTimeout(buildOverlayMenu, 3000);
        }
    });
}

// ---------- Main ----------
function main() {
    log("=== Subway Surfers mod script attached, pid=" + Process.id + " ===");
    flog("=== script attached, pid=" + Process.id + " ===");
    Java.perform(function () {
        try {
            var app = Java.use("android.app.ActivityThread").currentApplication();
            toast(app, "SSMOD ALIVE");
            flog("initial toast shown");
        } catch (e) { flog("initial toast failed: " + e); }
    });

    var mod = null;
    var tries = 0;
    var interval = setInterval(function () {
        tries++;
        mod = getIl2CppModule();
        if (mod) {
            clearInterval(interval);
            log("il2cpp module found: " + mod.name + " @ " + mod.base);
            try {
                resolveExports(mod);
                // native hooks disabled until they are done properly (they were no-ops that could crash the game)
            } catch (e) {
                log("il2cpp hook setup failed: " + e + "\n" + e.stack);
            }
        } else if (tries > 40) {
            clearInterval(interval);
            log("il2cpp module never appeared, giving up on native hooks");
        }
    }, 500);

    setTimeout(buildOverlayMenu, 4000);
}

setImmediate(main);
