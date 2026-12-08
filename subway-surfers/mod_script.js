// Subway Surfers IL2CPP Mod - Unlimited Coins/Keys + Floating Menu
// Hooks Wallet via raw il2cpp exports (no bridge library needed)

var MENU_TAG = "SSMOD";
function log(s) { console.log("[" + MENU_TAG + "] " + s); }

var State = {
    unlimitedCoins: true,
    unlimitedKeys: true,
    giveBonus: false
};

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

// ---------- Android overlay menu (floating toggle buttons) ----------
function buildOverlayMenu() {
    Java.perform(function () {
        try {
            var ActivityThread = Java.use("android.app.ActivityThread");
            var app = ActivityThread.currentApplication();
            if (!app) { setTimeout(buildOverlayMenu, 1500); return; }
            var ctx = Java.cast(app.getApplicationContext(), Java.use("android.content.Context"));

            var Settings = Java.use("android.provider.Settings");
            var canDraw = true;
            try {
                canDraw = Settings.canDrawOverlays(ctx);
            } catch (e) { canDraw = false; }

            if (!canDraw) {
                log("No overlay permission - opening the permission screen");
                try {
                    var Intent = Java.use("android.content.Intent");
                    var Uri = Java.use("android.net.Uri");
                    var it = Intent.$new("android.settings.action.MANAGE_OVERLAY_PERMISSION",
                                         Uri.parse("package:" + ctx.getPackageName()));
                    it.addFlags(0x10000000); // FLAG_ACTIVITY_NEW_TASK
                    ctx.startActivity(it);
                } catch (e) { log("permission screen failed: " + e); }
                setTimeout(buildOverlayMenu, 4000); // retry until the user grants it
                return;
            }

            var WindowManager = Java.use("android.view.WindowManager");
            var LayoutParams = Java.use("android.view.WindowManager$LayoutParams");
            var LinearLayout = Java.use("android.widget.LinearLayout");
            var Button = Java.use("android.widget.Button");
            var Gravity = Java.use("android.view.Gravity");
            var Color = Java.use("android.graphics.Color");
            var PixelFormat = Java.use("android.graphics.PixelFormat");

            var wm = Java.cast(ctx.getSystemService("window"), WindowManager);

            var TYPE_APPLICATION_OVERLAY = 2038; // Android 8+
            var params = LayoutParams.$new(
                LayoutParams.WRAP_CONTENT.value,
                LayoutParams.WRAP_CONTENT.value,
                TYPE_APPLICATION_OVERLAY,
                LayoutParams.FLAG_NOT_FOCUSABLE.value,
                PixelFormat.TRANSLUCENT.value
            );
            params.gravity.value = Gravity.TOP.value | Gravity.LEFT.value;
            params.x.value = 20;
            params.y.value = 100;

            var layout = LinearLayout.$new(ctx);
            layout.setOrientation(LinearLayout.VERTICAL.value);
            layout.setBackgroundColor(Color.argb(180, 0, 0, 0));

            function makeBtn(text, onClick) {
                var b = Button.$new(ctx);
                b.setText(text);
                b.setTextColor(Color.WHITE.value);
                b.setOnClickListener(Java.registerClass({
                    name: "com.ssmod.Click" + Math.floor(Math.random() * 100000),
                    implements: [Java.use("android.view.View$OnClickListener").class],
                    methods: { onClick: function (v) { onClick(); } }
                }).$new());
                return b;
            }

            layout.addView(makeBtn("COINS: ON", function () {
                State.unlimitedCoins = !State.unlimitedCoins;
                log("unlimitedCoins = " + State.unlimitedCoins);
            }));
            layout.addView(makeBtn("KEYS: ON", function () {
                State.unlimitedKeys = !State.unlimitedKeys;
                log("unlimitedKeys = " + State.unlimitedKeys);
            }));
            layout.addView(makeBtn("GIVE +999999", function () {
                State.giveBonus = true;
                log("Bonus requested");
            }));

            wm.addView(layout, params);
            log("Overlay menu added");
        } catch (e) {
            log("overlay build failed: " + e + "\n" + e.stack);
        }
    });
}

// ---------- Main ----------
function main() {
    log("=== Subway Surfers mod script attached, pid=" + Process.id + " ===");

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
                var ok = hookSpendBlock();
                hookCoinMethods();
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
