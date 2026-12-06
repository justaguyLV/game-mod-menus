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
static volatile int  pendingCoins = 0;   // coins to add (applied on the game thread)
static volatile int  pendingKeys  = 0;   // keys to add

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
            OBFUSCATE("RichTextView_Open the main menu / shop after pressing the buttons "
                      "so the game refreshes your coins and keys.")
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
            pendingCoins = pendingCoins + 100000;
            Toast(env, obj, OBFUSCATE("+100000 coins queued"), ToastLength::LENGTH_SHORT);
            break;
        case 5:
            pendingKeys = pendingKeys + 10;
            Toast(env, obj, OBFUSCATE("+10 keys queued"), ToastLength::LENGTH_SHORT);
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

// GetData.AddCoins(int) / AddKeys(int) are called by us from inside GetCoins (game thread)
void (*GD_AddCoins)(void *self, int amount);   // RVA 0xA0B290
void (*GD_AddKeys)(void *self, int amount);    // RVA 0xA0B3EC

// GetData.GetCoins()                                RVA 0xA0B470  (the UI polls this)
int (*old_GetCoins)(void *self);
int new_GetCoins(void *self) {
    if (self != nullptr) {
        int c = pendingCoins;
        if (c > 0) { pendingCoins = 0; GD_AddCoins(self, c); }
        int k = pendingKeys;
        if (k > 0) { pendingKeys = 0; GD_AddKeys(self, k); }
    }
    return old_GetCoins(self);
}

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
    HOOK(targetLibName, "0xA0B470", new_GetCoins,       old_GetCoins);
#elif defined(__arm__)
    // 32-bit offsets (all ARM mode, not Thumb)
    GD_AddCoins = (void (*)(void *, int)) getAbsoluteAddress(targetLibName, OBFUSCATE("0x6348E0"));
    GD_AddKeys  = (void (*)(void *, int)) getAbsoluteAddress(targetLibName, OBFUSCATE("0x634A78"));

    HOOK(targetLibName, "0x637E48", new_TakeDamage,     old_TakeDamage);
    HOOK(targetLibName, "0x6387C0", new_ConsumKi,       old_ConsumKi);
    HOOK(targetLibName, "0x6387F0", new_ConsumKiNTKi,   old_ConsumKiNTKi);
    HOOK(targetLibName, "0x6348F0", new_WithDrawCoins,  old_WithDrawCoins);
    HOOK(targetLibName, "0x634B08", new_GetCoins,       old_GetCoins);
#endif

    LOGI(OBFUSCATE("Done"));
}

__attribute__((constructor))
void lib_main() {
    std::thread(hack_thread).detach();
}
