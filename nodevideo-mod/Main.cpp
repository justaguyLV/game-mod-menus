// Node Video (com.shallwaystudio.nodevideo) - mod menu logic. arm64-v8a only.
// Offset from Il2CppDumper: IAPManager.IsPro() @ RVA 0x26CF9F4.
// Hooking this one function unconditionally unlocks Pro features app-wide
// (watermark removal, premium filters/effects), since every per-feature
// IsPro() check elsewhere just tags metadata -- the actual paywall gate is
// this single IAPManager.IsPro() call.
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

static volatile bool proUnlocked = true; // on by default: the point of this mod

jobjectArray GetFeatureList(JNIEnv *env, jobject context) {
    const char *features[] = {
            OBFUSCATE("Category_Pro unlock"),
            OBFUSCATE("Toggle_Unlock all Pro features (watermark, filters)"), // 0
            OBFUSCATE("RichTextView_Starts enabled. Re-open any editor screen if a filter still looks locked.")
    };
    int total = (sizeof features / sizeof features[0]);
    jobjectArray ret = (jobjectArray) env->NewObjectArray(total, env->FindClass(OBFUSCATE("java/lang/String")), env->NewStringUTF(""));
    for (int i = 0; i < total; i++)
        env->SetObjectArrayElement(ret, i, env->NewStringUTF(features[i]));
    return ret;
}

void Changes(JNIEnv *env, jclass clazz, jobject obj, jint featNum, jstring featName, jint value, jlong Lvalue, jboolean boolean, jstring text) {
    switch (featNum) {
        case 0:
            proUnlocked = boolean;
            Toast(env, obj, proUnlocked ? OBFUSCATE("Pro unlocked") : OBFUSCATE("Pro unlock off"), ToastLength::LENGTH_SHORT);
            break;
        default: break;
    }
}

// bool IAPManager.IsPro()
bool (*old_IsPro)(void *self);
bool new_IsPro(void *self) {
    if (proUnlocked) return true;
    return old_IsPro(self);
}

void hack_thread() {
    while (!isLibraryLoaded(targetLibName)) {
        sleep(1);
    }
    sleep(3);

    HOOK(targetLibName, "0x26CF9F4", new_IsPro, old_IsPro);

    LOGI(OBFUSCATE("Done"));
}

__attribute__((constructor))
void lib_main() {
    std::thread(hack_thread).detach();
}
