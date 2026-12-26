// Minimal validation probe: read two 32-bit ints at libUE4.so_base + 0x469e3f0
// and log them. If they look like a plausible (NumElements, MaxElements) pair
// for GUObjectArray.ObjObjects (NumElements roughly in the thousands to a few
// hundred thousand, MaxElements >= NumElements), this confirms the static
// analysis candidate address is correct.
#include <jni.h>
#include <android/log.h>
#include <dlfcn.h>
#include <link.h>
#include <unistd.h>
#include <thread>
#include <cstdint>
#include <cstdio>

#define LOG_TAG "SFG2Probe"
#define LOGI(...) __android_log_print(ANDROID_LOG_INFO, LOG_TAG, __VA_ARGS__)

static uintptr_t find_lib_base(const char *libname) {
    FILE *f = fopen("/proc/self/maps", "r");
    if (!f) return 0;
    char line[512];
    uintptr_t base = 0;
    while (fgets(line, sizeof(line), f)) {
        if (strstr(line, libname)) {
            sscanf(line, "%lx-", &base);
            break;
        }
    }
    fclose(f);
    return base;
}

static void probe_thread() {
    uintptr_t base = 0;
    for (int i = 0; i < 60 && base == 0; i++) {
        base = find_lib_base("libUE4.so");
        if (base == 0) sleep(1);
    }
    if (base == 0) {
        LOGI("libUE4.so never appeared in /proc/self/maps");
        return;
    }
    LOGI("libUE4.so base = 0x%lx", (unsigned long) base);
    sleep(5); // let the engine finish initializing GUObjectArray
    uintptr_t addr = base + 0x469e3f0UL;
    volatile int32_t *p = (volatile int32_t *) addr;
    // Read repeatedly for a few seconds; a real, live NumElements counter
    // should CHANGE over time as the game loads/spawns objects.
    for (int i = 0; i < 10; i++) {
        int32_t v0 = p[0];
        int32_t v1 = p[1];
        LOGI("probe[%d] *(base+0x469e3f0) = %d, +4 = %d", i, v0, v1);
        sleep(1);
    }
}

__attribute__((constructor))
static void lib_main() {
    std::thread(probe_thread).detach();
}
