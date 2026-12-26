// SFG2 data finder: runs inside the game and reports where it stores data.
// First pass lists every file in the app's own folders; after that, every 10s
// it reports only NEW or CHANGED files (buy/change something, see which file moved).
// Output: logcat tag SFG2Probe, and files/sfg2_datafind.txt in the external app dir.
#include <android/log.h>
#include <dirent.h>
#include <sys/stat.h>
#include <unistd.h>
#include <string.h>
#include <cstdio>
#include <cstdarg>
#include <map>
#include <string>
#include <thread>

#define PKG "com.ForgeGames.SpecialForcesGroup2"
#define OUT "/sdcard/Android/data/" PKG "/files/sfg2_datafind.txt"

static void report(const char *fmt, ...) {
    char buf[1024];
    va_list ap;
    va_start(ap, fmt);
    vsnprintf(buf, sizeof(buf), fmt, ap);
    va_end(ap);
    __android_log_print(ANDROID_LOG_INFO, "SFG2Probe", "%s", buf);
    FILE *f = fopen(OUT, "a");
    if (f) { fprintf(f, "%s\n", buf); fclose(f); }
}

typedef std::map<std::string, std::pair<long long, long long>> Snap;

static void walk(const std::string &dir, Snap &snap, int depth) {
    if (depth > 10 || snap.size() > 600) return;
    DIR *d = opendir(dir.c_str());
    if (!d) return;
    while (dirent *e = readdir(d)) {
        if (!strcmp(e->d_name, ".") || !strcmp(e->d_name, "..")) continue;
        if (!strcmp(e->d_name, "sfg2_datafind.txt")) continue;
        std::string p = dir + "/" + e->d_name;
        struct stat st;
        if (lstat(p.c_str(), &st)) continue;
        if (S_ISDIR(st.st_mode)) walk(p, snap, depth + 1);
        else if (S_ISREG(st.st_mode))
            snap[p] = {(long long) st.st_size,
                       (long long) st.st_mtim.tv_sec * 1000000000LL + st.st_mtim.tv_nsec};
    }
    closedir(d);
}

static void describe(const char *what, const std::string &p, long long size) {
    unsigned char h[4] = {0};
    FILE *f = fopen(p.c_str(), "rb");
    if (f) { fread(h, 1, 4, f); fclose(f); }
    report("%s %lld bytes magic=%02x%02x%02x%02x%s %s", what, size, h[0], h[1], h[2], h[3],
           memcmp(h, "GVAS", 4) ? "" : " [UE4-SAVE]", p.c_str());
}

static void finder_thread() {
    Snap prev;
    bool first = true;
    sleep(20);
    for (;;) {
        Snap now;
        walk("/data/data/" PKG, now, 0);
        walk("/sdcard/Android/data/" PKG, now, 0);
        for (auto &kv : now) {
            auto it = prev.find(kv.first);
            if (first) describe("FILE", kv.first, kv.second.first);
            else if (it == prev.end()) describe("NEW", kv.first, kv.second.first);
            else if (it->second != kv.second) describe("CHANGED", kv.first, kv.second.first);
        }
        if (first) report("first pass done: %zu files", now.size());
        first = false;
        prev.swap(now);
        sleep(10);
    }
}

__attribute__((constructor))
static void lib_main() {
    std::thread(finder_thread).detach();
}
