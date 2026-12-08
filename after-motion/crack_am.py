import os, re, glob, struct

def make_elf(bits=32):
    if bits == 32:
        return (b"\x7fELF\x01\x01\x01\x00" + b"\x00"*8 +
                struct.pack("<HHIIIIIhhhhhh", 3,40,1,0,0x34,0,0x05000200,52,32,1,64,0,0) +
                struct.pack("<IIIIIIII", 1,0,0,0,0x34,0x34,5,0x1000))
    return (b"\x7fELF\x02\x01\x01\x00" + b"\x00"*8 +
            struct.pack("<HHIQQQIhhhhhh", 3,183,1,0,0x40,0,0,64,56,1,64,0,0) +
            struct.pack("<IIQQQQQQ", 1,5,0,0,0,0x40,0x40,0x10000))

def remove_invoke(s, pattern):
    return re.sub(r'[ \t]*' + pattern + r'[^\n]*\n', '', s)

# 1. PairIP: ZiE/AWD <clinit> - هذا الـ Application class الحقيقي
for path in glob.glob("work/src/smali_classes*/**/*.smali", recursive=True):
    s = open(path).read()
    if 'StartupLauncher;->launch()V' in s:
        s2 = remove_invoke(s, r'invoke-static \{[^}]*\}, Lcom/pairip/StartupLauncher;->launch\(\)V')
        if s2 != s:
            open(path, "w").write(s2)
            print(f"Removed StartupLauncher.launch: {path}")

# 2. PairIP VMRunner: كل استدعاء invoke
for path in glob.glob("work/src/smali_classes*/**/*.smali", recursive=True):
    s = open(path).read()
    if 'VMRunner' in s:
        s2 = remove_invoke(s, r'invoke-static \{[^}]*\}, Lcom/pairip/VMRunner;->invoke')
        if s2 != s:
            open(path, "w").write(s2)
            print(f"Removed VMRunner.invoke: {path}")

# 3. strxid: killPM + killOpen + كل loadLibrary
for path in glob.glob("work/src/smali_classes*/**/*.smali", recursive=True):
    s = open(path).read()
    changed = False
    for pat in [r'invoke-static[^\n]*killPM', r'invoke-static[^\n]*killOpen',
                r'invoke-static \{[^}]*\}, Ljava/lang/System;->loadLibrary']:
        s2 = remove_invoke(s, pat)
        if s2 != s:
            s = s2
            changed = True
    if changed:
        open(path, "w").write(s)
        print(f"Removed security calls: {os.path.basename(path)}")

# 4. XSt: native clinit calls
p = "work/src/smali_classes10/com/alightcreative/app/motion/activities/main/XSt.smali"
if os.path.exists(p):
    s = open(p).read()
    s2 = s.replace("    invoke-static {v0, v1}, Lstrxid0/GetCrying;->registerNativesForClass(ILjava/lang/Class;)V\n", "")
    s2 = s2.replace("    invoke-static {v1}, Lstrxid0/hidden/Hidden0;->special_clinit_1_00(Ljava/lang/Class;)V\n", "")
    open(p, "w").write(s2)
    print("XSt cleaned")

# 5. كل استدعاءات registerNativesForClass و special_clinit في أي ملف
for path in glob.glob("work/src/smali_classes*/**/*.smali", recursive=True):
    s = open(path).read()
    s2 = remove_invoke(s, r'invoke-static \{[^}]*\}, Lstrxid0/[^;]+;->registerNativesForClass')
    s2 = remove_invoke(s2, r'invoke-static \{[^}]*\}, Lstrxid0/[^;]+;->special_clinit')
    if s2 != s:
        open(path, "w").write(s2)
        print(f"Removed strxid0 calls: {os.path.basename(path)}")

# 6. استبدال .so الخطرة بـ ELF فارغ
DANGEROUS = ["libsatriyaid.so", "libsatriyaid2.so", "libstrxid.so", "libstub.so"]
for arch, bits in [("armeabi-v7a", 32), ("arm64-v8a", 64)]:
    for lib in DANGEROUS:
        path = f"work/src/lib/{arch}/{lib}"
        if os.path.exists(path):
            orig = os.path.getsize(path)
            open(path, "wb").write(make_elf(bits))
            print(f"ELF stub: {arch}/{lib} ({orig//1024}KB -> empty)")

print("\nDone")
