// Subway Surfers (com.kiloo.subwaysurf) - mod menu logic. armeabi-v7a only.
// Offsets come from Il2CppDumper (see dump.cs / WalletModel class).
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

// CurrencyType enum (from dump.cs)
#define CUR_COINS 1
#define CUR_KEYS  2

// ---- feature switches ----
static volatile bool freeSpending = false; // RemoveCurrency becomes a no-op
static std::atomic<int> pendingCoins(0);
static std::atomic<int> pendingKeys(0);

jobjectArray GetFeatureList(JNIEnv *env, jobject context) {
    const char *features[] = {
            OBFUSCATE("Category_Economy"),
            OBFUSCATE("Toggle_Free spending (coins/keys)"),         // 0
            OBFUSCATE("Button_Add 1000000 coins"),                  // 1
            OBFUSCATE("Button_Add 50 keys"),                        // 2
            OBFUSCATE("RichTextView_Open a run or the shop once so the wallet is detected, then use the buttons.")
    };
    int total = (sizeof features / sizeof features[0]);
    jobjectArray ret = (jobjectArray) env->NewObjectArray(total, env->FindClass(OBFUSCATE("java/lang/String")), env->NewStringUTF(""));
    for (int i = 0; i < total; i++)
        env->SetObjectArrayElement(ret, i, env->NewStringUTF(features[i]));
    return ret;
}

void Changes(JNIEnv *env, jclass clazz, jobject obj, jint featNum, jstring featName, jint value, jlong Lvalue, jboolean boolean, jstring text) {
    switch (featNum) {
        case 0: freeSpending = boolean; break;
        case 1:
            pendingCoins.fetch_add(1000000);
            Toast(env, obj, OBFUSCATE("+1,000,000 coins (applied on the next wallet read)"), ToastLength::LENGTH_SHORT);
            break;
        case 2:
            pendingKeys.fetch_add(50);
            Toast(env, obj, OBFUSCATE("+50 keys (applied on the next wallet read)"), ToastLength::LENGTH_SHORT);
            break;
        default: break;
    }
}

// int WalletModel.GetCurrency(CurrencyType type)
int (*old_GetCurrency)(void *self, int type);
// void WalletModel.RemoveCurrency(CurrencyType type, int amount)
void (*old_RemoveCurrency)(void *self, int type, int amount);
// void WalletModel.SetCurrency(CurrencyType type, int value, long expirationValue)
void (*WM_SetCurrency)(void *self, int type, int value, int64_t expirationValue);

// GetCurrency is called constantly by the game's own HUD/shop code, always on
// the correct (il2cpp-attached) thread. We piggyback our pending add-coin/
// add-key requests onto that same call instead of spawning our own thread,
// so every WalletModel call below runs exactly where the game itself runs it.
int new_GetCurrency(void *self, int type) {
    int pc = pendingCoins.exchange(0);
    int pk = pendingKeys.exchange(0);
    if (pc > 0) WM_SetCurrency(self, CUR_COINS, old_GetCurrency(self, CUR_COINS) + pc, 0);
    if (pk > 0) WM_SetCurrency(self, CUR_KEYS,  old_GetCurrency(self, CUR_KEYS)  + pk, 0);
    return old_GetCurrency(self, type);
}

void new_RemoveCurrency(void *self, int type, int amount) {
    if (freeSpending) return;
    old_RemoveCurrency(self, type, amount);
}

void hack_thread() {
    while (!isLibraryLoaded(targetLibName)) {
        sleep(1); // wait for the game library
    }
    sleep(3);     // let il2cpp finish initialising

    WM_SetCurrency = (void (*)(void *, int, int, int64_t)) getAbsoluteAddress(targetLibName, OBFUSCATE("0x3407964"));

    HOOK(targetLibName, "0x3407138", new_GetCurrency,    old_GetCurrency);
    HOOK(targetLibName, "0x3407238", new_RemoveCurrency, old_RemoveCurrency);

    LOGI(OBFUSCATE("Done"));
}

__attribute__((constructor))
void lib_main() {
    std::thread(hack_thread).detach();
}
