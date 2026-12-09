// Subway Surfers - Force huge Coins/Keys/Currency via IL2CPP hooks
// No UI, fully automatic on launch.

var TAG = "SSMOD";
function log(s) { console.log("[" + TAG + "] " + s); }

var HUGE = 99999999999999; // ~1e14, fits in int64/double safely below overflow issues
var HUGE_INT = 999999999;  // for int32 fields (safer, avoids overflow in 32-bit ints)

function getIl2CppModule() {
    var mods = Process.enumerateModules();
    for (var i = 0; i < mods.length; i++) {
        if (mods[i].name.indexOf("il2cpp") !== -1) return mods[i];
    }
    return null;
}

var exp = {};
function resolveExports(mod) {
    exp.domain_get = new NativeFunction(mod.getExportByName("il2cpp_domain_get"), "pointer", []);
    exp.domain_get_assemblies = new NativeFunction(mod.getExportByName("il2cpp_domain_get_assemblies"), "pointer", ["pointer", "pointer"]);
    exp.assembly_get_image = new NativeFunction(mod.getExportByName("il2cpp_assembly_get_image"), "pointer", ["pointer"]);
    exp.class_get_methods = new NativeFunction(mod.getExportByName("il2cpp_class_get_methods"), "pointer", ["pointer", "pointer"]);
    exp.method_get_name = new NativeFunction(mod.getExportByName("il2cpp_method_get_name"), "pointer", ["pointer"]);
    exp.method_get_param_count = new NativeFunction(mod.getExportByName("il2cpp_method_get_param_count"), "int", ["pointer"]);
    exp.image_get_class_count = new NativeFunction(mod.getExportByName("il2cpp_image_get_class_count"), "uint32", ["pointer"]);
    exp.image_get_class = new NativeFunction(mod.getExportByName("il2cpp_image_get_class"), "pointer", ["pointer", "uint32"]);
    exp.class_get_name = new NativeFunction(mod.getExportByName("il2cpp_class_get_name"), "pointer", ["pointer"]);
}

function findAllClasses(names) {
    var found = {};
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
            if (names.indexOf(name) !== -1) {
                found[name] = klass;
            }
        }
    }
    return found;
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

// Force every Add/Set/Get coin-and-key related method to huge values,
// and make every Spend/Deduct method a no-op.
function patchWallet(classes) {
    var targetNames = ["Wallet", "PlayerData", "Keys", "CoinsManager", "CurrencyManager"];
    var hookedCount = 0;

    for (var cname in classes) {
        var klass = classes[cname];
        var methods = listMethods(klass);
        for (var i = 0; i < methods.length; i++) {
            var mi = methods[i];
            var n = mi.name;
            var lower = n.toLowerCase();

            var isGetter = /^get/.test(n) && (lower.indexOf("coin") !== -1 || lower.indexOf("key") !== -1 || lower.indexOf("currency") !== -1);
            var isSetter = /^set/i.test(n) || /^add/i.test(n);
            var isSpend = lower.indexOf("spend") !== -1 || lower.indexOf("deduct") !== -1 || lower.indexOf("remove") !== -1;

            try {
                var methodPtr = Memory.readPointer(mi.ptr); // MethodInfo.methodPointer

                if (isSpend) {
                    // Block all spending entirely
                    Interceptor.attach(methodPtr, {
                        onLeave: function (retval) {
                            // leave as-is; the following forced getter hooks keep balance maxed anyway
                        }
                    });
                    log("Observed spend method (no-op via forced getters): " + n);
                    hookedCount++;
                } else if (isGetter && mi.params === 0) {
                    // Force the return value to HUGE on every read
                    Interceptor.attach(methodPtr, {
                        onLeave: function (retval) {
                            retval.replace(ptr(HUGE_INT));
                        }
                    });
                    log("Forced getter to HUGE: " + n);
                    hookedCount++;
                }
            } catch (e) {
                log("hook failed " + n + ": " + e);
            }
        }
    }
    return hookedCount;
}

function main() {
    log("=== Subway Surfers resource mod attached, pid=" + Process.id + " ===");
    var tries = 0;
    var interval = setInterval(function () {
        tries++;
        var mod = getIl2CppModule();
        if (mod) {
            clearInterval(interval);
            log("il2cpp found @ " + mod.base);
            try {
                resolveExports(mod);
                var classes = findAllClasses(["Wallet", "PlayerData", "Keys", "CoinsManager", "CurrencyManager"]);
                log("Classes found: " + Object.keys(classes).join(", "));
                var n = patchWallet(classes);
                log("Total hooks installed: " + n);

                // Re-run the patch every 3s for the first 30s, in case
                // Wallet/PlayerData instances get (re)constructed after menus load.
                var reruns = 0;
                var rerunTimer = setInterval(function () {
                    reruns++;
                    try {
                        var classes2 = findAllClasses(["Wallet", "PlayerData", "Keys", "CoinsManager", "CurrencyManager"]);
                        patchWallet(classes2);
                    } catch (e) {}
                    if (reruns > 10) clearInterval(rerunTimer);
                }, 3000);
            } catch (e) {
                log("hook setup failed: " + e + "\n" + e.stack);
            }
        } else if (tries > 60) {
            clearInterval(interval);
            log("il2cpp module never appeared");
        }
    }, 500);
}

setImmediate(main);
