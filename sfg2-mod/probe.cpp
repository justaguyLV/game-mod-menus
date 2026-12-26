// Validation probe: read two 32-bit ints at libUE4.so_base + 0x469e3f0 and log
// them. If they look like a plausible (NumElements, MaxElements) pair for
// GUObjectArray.ObjObjects (NumElements roughly in the thousands to a few
// hundred thousand, MaxElements >= NumElements) AND change over time, the
// static analysis candidate is correct.
//
// v2: libUE4.so is mapped straight out of base.apk, so /proc/self/maps lines
// show ".../base.apk" and never the string "libUE4.so". The base is therefore
// taken from dl_iterate_phdr (dlpi_name contains the full "base.apk!lib/..."
// path). Also logs the protection of the mapping that contains the candidate:
// a live, written-to counter cannot sit in a read-only (R--) mapping.
#include <jni.h>
#include <android/log.h>
#include <dlfcn.h>
#include <link.h>
#include <unistd.h>
#include <string.h>
#include <thread>
#include <cstdint>
#include <cstdio>

#define LOG_TAG "SFG2Probe"
#define LOGI(...) __android_log_print(ANDROID_LOG_INFO, LOG_TAG, __VA_ARGS__)

struct FindCtx { const char *name; uintptr_t base; char path[512]; };

static int phdr_cb(struct dl_phdr_info *info, size_t, void *data) {
    FindCtx *c = (FindCtx *) data;
    if (info->dlpi_name && strstr(info->dlpi_name, c->name)) {
        c->base = (uintptr_t) info->dlpi_addr;
        snprintf(c->path, sizeof(c->path), "%s", info->dlpi_name);
        return 1;
    }
    return 0;
}

static uintptr_t find_lib_base(const char *libname, char *path_out, size_t n) {
    FindCtx ctx{libname, 0, {0}};
    dl_iterate_phdr(phdr_cb, &ctx);
    if (path_out && n) snprintf(path_out, n, "%s", ctx.path);
    return ctx.base;
}

static void log_mapping_for(uintptr_t addr) {
    FILE *f = fopen("/proc/self/maps", "r");
    if (!f) { LOGI("cannot open /proc/self/maps"); return; }
    char line[1024];
    bool hit = false;
    while (fgets(line, sizeof(line), f)) {
        unsigned long lo = 0, hi = 0;
        char perms[8] = {0};
        if (sscanf(line, "%lx-%lx %7s", &lo, &hi, perms) == 3 && addr >= lo && addr < hi) {
            size_t L = strlen(line);
            if (L && line[L - 1] == '\n') line[L - 1] = 0;
            LOGI("candidate %#lx is inside mapping: %s", (unsigned long) addr, line);
            hit = true;
            break;
        }
    }
    if (!hit) LOGI("candidate %#lx is NOT inside any mapping", (unsigned long) addr);
    fclose(f);
}

static void probe_thread() {
    char path[512] = {0};
    uintptr_t base = 0;
    for (int i = 0; i < 60 && base == 0; i++) {
        base = find_lib_base("libUE4.so", path, sizeof(path));
        if (base == 0) sleep(1);
    }
    if (base == 0) {
        LOGI("libUE4.so never appeared in dl_iterate_phdr");
        return;
    }
    LOGI("libUE4.so base = 0x%lx (%s)", (unsigned long) base, path);
    sleep(5); // let the engine finish initializing GUObjectArray
    uintptr_t addr = base + 0x469e3f0UL;
    log_mapping_for(addr);
    volatile int32_t *p = (volatile int32_t *) addr;
    // A real, live NumElements counter should CHANGE as the game loads/spawns objects.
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
