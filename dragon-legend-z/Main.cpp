// Dragon Legend Z (com.Highland.SuperSaiyanLegend) - mod menu logic. arm64 + armv7.
// Offsets come from Il2CppDumper (see game_classes.cs).
#include <list>
#include <vector>
#include <cstring>
#include <pthread.h>
#include <thread>
#include <string>
#include <jni.h>
#include <unistd.h>
#include <fstream>
#include <iostream>
#include <dlfcn.h>
#include <atomic>
#include "Includes/Logger.h"
#include "Includes/obfuscate.h"
#include "Includes/Utils.hpp"
#include "Menu/Menu.hpp"
#include "Menu/Jni.hpp"
#include "Includes/Macros.h"
#include "dobby.h"

#define targetLibName OBFUSCATE("libil2cpp.so")

// ---- feature switches (set from the menu, read by the hooks) ----
static volatile bool godMode   = false;  // player never loses HP
static volatile bool infKi     = false;  // player never spends Ki
static volatile bool oneHit    = false;  // enemies die in one hit
static volatile bool freeCoins = false;  // spending coins is free
static std::atomic<int> pendingCoins(0);  // coins to add (applied on the game thread, next frame)
static std::atomic<int> pendingKeys(0);   // keys to add

jobjectArray GetFeatureList(JNIEnv *env, jobject context) {
    const char *features[] = {
            OBFUSCATE("Category_Fight"),
            OBFUSCATE("Toggle_God mode (HP never drops)"),          // 0
            OBFUSCATE("Toggle_Infinite Ki"),                        // 1
            OBFUSCATE("Toggle_One-hit kill (enemies)"),             // 2
            OBFUSCATE("Category_Economy"),
            OBFUSCATE("Toggle_Free spending (coins)"),              // 3
            OBFUSCATE("Button_Add 100000 coins"),                   // 4
            OBFUSCATE("Button_Add 10 keys"),                        // 5
            OBFUSCATE("RichTextView_Coins and keys are added right away.")
    };

    int total = (sizeof features / sizeof features[0]);
    jobjectArray ret = (jobjectArray) env->NewObjectArray(total, env->FindClass(OBFUSCATE("java/lang/String")), env->NewStringUTF(""));
    for (int i = 0; i < total; i++)
        env->SetObjectArrayElement(ret, i, env->NewStringUTF(features[i]));
    return ret;
}

void Changes(JNIEnv *env, jclass clazz, jobject obj, jint featNum, jstring featName, jint value, jlong Lvalue, jboolean boolean, jstring text) {
    switch (featNum) {
        case 0: godMode = boolean; break;
        case 1: infKi = boolean; break;
        case 2: oneHit = boolean; break;
        case 3: freeCoins = boolean; break;
        case 4:
            pendingCoins.fetch_add(100000);
            Toast(env, obj, OBFUSCATE("+100000 coins"), ToastLength::LENGTH_SHORT);
            break;
        case 5:
            pendingKeys.fetch_add(10);
            Toast(env, obj, OBFUSCATE("+10 keys"), ToastLength::LENGTH_SHORT);
            break;
        default: break;
    }
}

// ---- helpers ----
// HealthManager.isPlayer is a bool: offset 0x18 on arm64, 0xC on armv7
#if defined(__aarch64__)
#define IS_PLAYER_OFFSET 0x18
#else
#define IS_PLAYER_OFFSET 0xC
#endif
static inline bool isPlayerHM(void *hm) {
    return hm != nullptr && *(bool *) ((uintptr_t) hm + IS_PLAYER_OFFSET);
}

// ---- hooks (all run on the game's own thread) ----
// HealthManager.TakeDamage(int dmgAmount)           RVA 0xA0D784
void (*old_TakeDamage)(void *self, int dmg);
void new_TakeDamage(void *self, int dmg) {
    bool player = isPlayerHM(self);
    if (godMode && player) return;
    if (oneHit && !player) dmg = 99999999;
    old_TakeDamage(self, dmg);
}

// HealthManager.ConsumKi(int kiAmount)              RVA 0xA0DDB0
void (*old_ConsumKi)(void *self, int ki);
void new_ConsumKi(void *self, int ki) {
    if (infKi && isPlayerHM(self)) return;
    old_ConsumKi(self, ki);
}

// HealthManager.ConsumKiNTKi(int kiAmount, float rate)   RVA 0xA0DDE4
void (*old_ConsumKiNTKi)(void *self, int ki, float rate);
void new_ConsumKiNTKi(void *self, int ki, float rate) {
    if (infKi && isPlayerHM(self)) return;
    old_ConsumKiNTKi(self, ki, rate);
}

// GetData.WithDrawCoins(int)                        RVA 0xA0B2A0
void (*old_WithDrawCoins)(void *self, int amount);
void new_WithDrawCoins(void *self, int amount) {
    if (freeCoins) return;
    old_WithDrawCoins(self, amount);
}

// GetData.AddCoins(int) / AddKeys(int): we call them ourselves, on the game thread
void (*GD_AddCoins)(void *self, int amount);   // arm64 RVA 0xA0B290
void (*GD_AddKeys)(void *self, int amount);    // arm64 RVA 0xA0B3EC

// ---- find the GetData singleton (GetData.instance, a static field) through the il2cpp API ----
#ifndef RTLD_NOLOAD
#define RTLD_NOLOAD 4
#endif
typedef void *(*t_domain_get)();
typedef void **(*t_domain_get_assemblies)(void *domain, size_t *size);
typedef void *(*t_assembly_get_image)(void *assembly);
typedef void *(*t_class_from_name)(void *image, const char *ns, const char *name);
typedef void *(*t_class_get_field_from_name)(void *klass, const char *name);
typedef void (*t_field_static_get_value)(void *field, void *value);

static t_domain_get p_domain_get = nullptr;
static t_domain_get_assemblies p_domain_get_assemblies = nullptr;
static t_assembly_get_image p_assembly_get_image = nullptr;
static t_class_from_name p_class_from_name = nullptr;
static t_class_get_field_from_name p_class_get_field_from_name = nullptr;
static t_field_static_get_value p_field_static_get_value = nullptr;
static void *gInstanceField = nullptr;

static bool resolveIl2cppApi() {
    if (p_field_static_get_value) return true;
    void *h = dlopen("libil2cpp.so", RTLD_NOW | RTLD_NOLOAD);
    if (!h) return false;
    p_domain_get = (t_domain_get) dlsym(h, "il2cpp_domain_get");
    p_domain_get_assemblies = (t_domain_get_assemblies) dlsym(h, "il2cpp_domain_get_assemblies");
    p_assembly_get_image = (t_assembly_get_image) dlsym(h, "il2cpp_assembly_get_image");
    p_class_from_name = (t_class_from_name) dlsym(h, "il2cpp_class_from_name");
    p_class_get_field_from_name = (t_class_get_field_from_name) dlsym(h, "il2cpp_class_get_field_from_name");
    p_field_static_get_value = (t_field_static_get_value) dlsym(h, "il2cpp_field_static_get_value");
    return p_domain_get && p_domain_get_assemblies && p_assembly_get_image && p_class_from_name &&
           p_class_get_field_from_name && p_field_static_get_value;
}

static void *getGetDataInstance() {
    if (!gInstanceField) {
        if (!resolveIl2cppApi()) return nullptr;
        void *domain = p_domain_get();
        if (!domain) return nullptr;
        size_t n = 0;
        void **assemblies = p_domain_get_assemblies(domain, &n);
        for (size_t i = 0; assemblies && i < n && !gInstanceField; i++) {
            void *image = p_assembly_get_image(assemblies[i]);
            if (!image) continue;
            void *klass = p_class_from_name(image, "", "GetData");
            if (!klass) continue;
            gInstanceField = p_class_get_field_from_name(klass, "instance");
        }
    }
    if (!gInstanceField) return nullptr;
    void *inst = nullptr;
    p_field_static_get_value(gInstanceField, &inst);
    return inst;
}

// Runs on the game thread (called from per-frame Update hooks below)
static void applyPending() {
    if (pendingCoins.load() <= 0 && pendingKeys.load() <= 0) return;
    void *inst = getGetDataInstance();
    if (!inst) return;                       // not ready yet: keep the request and retry next frame
    int c = pendingCoins.exchange(0);
    int k = pendingKeys.exchange(0);
    if (c > 0) GD_AddCoins(inst, c);
    if (k > 0) GD_AddKeys(inst, k);
}

// Per-frame hooks: one of these classes is alive in every scene
#define FRAME_HOOK(NAME) \
    void (*old_##NAME)(void *self); \
    void new_##NAME(void *self) { applyPending(); old_##NAME(self); }
FRAME_HOOK(MenuUpdate)
FRAME_HOOK(UIControllerUpdate)
FRAME_HOOK(HealthManagerUpdate)
FRAME_HOOK(PlayerMovementUpdate)
FRAME_HOOK(PauseSystemUpdate)

void hack_thread() {
    while (!isLibraryLoaded(targetLibName)) {
        sleep(1); // wait for the game library
    }
    sleep(3);     // let il2cpp finish initialising

#if defined(__aarch64__)
    GD_AddCoins = (void (*)(void *, int)) getAbsoluteAddress(targetLibName, OBFUSCATE("0xA0B290"));
    GD_AddKeys  = (void (*)(void *, int)) getAbsoluteAddress(targetLibName, OBFUSCATE("0xA0B3EC"));

    HOOK(targetLibName, "0xA0D784", new_TakeDamage,     old_TakeDamage);
    HOOK(targetLibName, "0xA0DDB0", new_ConsumKi,       old_ConsumKi);
    HOOK(targetLibName, "0xA0DDE4", new_ConsumKiNTKi,   old_ConsumKiNTKi);
    HOOK(targetLibName, "0xA0B2A0", new_WithDrawCoins,  old_WithDrawCoins);
    HOOK(targetLibName, "0xA132D4", new_MenuUpdate,          old_MenuUpdate);
    HOOK(targetLibName, "0xA27610", new_UIControllerUpdate,  old_UIControllerUpdate);
    HOOK(targetLibName, "0xA0DEF0", new_HealthManagerUpdate, old_HealthManagerUpdate);
    HOOK(targetLibName, "0xA1696C", new_PlayerMovementUpdate, old_PlayerMovementUpdate);
    HOOK(targetLibName, "0xA13BEC", new_PauseSystemUpdate,   old_PauseSystemUpdate);
#elif defined(__arm__)
    // 32-bit offsets (all ARM mode, not Thumb)
    GD_AddCoins = (void (*)(void *, int)) getAbsoluteAddress(targetLibName, OBFUSCATE("0x6348E0"));
    GD_AddKeys  = (void (*)(void *, int)) getAbsoluteAddress(targetLibName, OBFUSCATE("0x634A78"));

    HOOK(targetLibName, "0x637E48", new_TakeDamage,     old_TakeDamage);
    HOOK(targetLibName, "0x6387C0", new_ConsumKi,       old_ConsumKi);
    HOOK(targetLibName, "0x6387F0", new_ConsumKiNTKi,   old_ConsumKiNTKi);
    HOOK(targetLibName, "0x6348F0", new_WithDrawCoins,  old_WithDrawCoins);
    HOOK(targetLibName, "0x64033C", new_MenuUpdate,          old_MenuUpdate);
    HOOK(targetLibName, "0x65CA68", new_UIControllerUpdate,  old_UIControllerUpdate);
    HOOK(targetLibName, "0x638904", new_HealthManagerUpdate, old_HealthManagerUpdate);
    HOOK(targetLibName, "0x6450F0", new_PlayerMovementUpdate, old_PlayerMovementUpdate);
    HOOK(targetLibName, "0x640F60", new_PauseSystemUpdate,   old_PauseSystemUpdate);
#endif

    LOGI(OBFUSCATE("Done"));
}

__attribute__((constructor))
void lib_main() {
    std::thread(hack_thread).detach();
}
