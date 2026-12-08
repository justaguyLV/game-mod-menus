import os, re, glob, struct

def make_minimal_elf(bits=32):
    if bits == 32:
        e_ident = b"\x7fELF\x01\x01\x01\x00" + b"\x00"*8
        header = struct.pack("<HHIIIIIhhhhhh",
            3, 40, 1, 0, 0x34, 0, 0x05000200, 52, 32, 1, 64, 0, 0)
        phdr = struct.pack("<IIIIIIII",
            1, 0, 0, 0, 0x34, 0x34, 5, 0x1000)
    else:
        e_ident = b"\x7fELF\x02\x01\x01\x00" + b"\x00"*8
        header = struct.pack("<HHIQQQIhhhhhh",
            3, 183, 1, 0, 0x40, 0, 0, 64, 56, 1, 64, 0, 0)
        phdr = struct.pack("<IIQQQQQQ",
            1, 5, 0, 0, 0, 0x40, 0x40, 0x10000)
    return e_ident + header + phdr

# Layer 2: strxid killPM/killOpen
p = "work/src/smali_classes7/com/strxid.smali"
if os.path.exists(p):
    s = open(p).read()
    s2 = re.sub(r"[ \t]*invoke-static[^\n]*killPM[^\n]*\n", "", s)
    s2 = re.sub(r"[ \t]*invoke-static[^\n]*killOpen[^\n]*\n", "", s2)
    open(p, "w").write(s2)
    print("strxid killPM/killOpen removed")

# Layer 3: loadLibrary from satriyaid loaders
for path in (
    glob.glob("work/src/smali_classes*/**/YouFool*.smali", recursive=True) +
    glob.glob("work/src/smali_classes*/**/GetCrying.smali", recursive=True) +
    glob.glob("work/src/smali_classes*/**/YouFoolHahah.smali", recursive=True)
):
    s = open(path).read()
    s2 = re.sub(r"[ \t]*invoke-static \{v\d+\}, Ljava/lang/System;->loadLibrary[^\n]*\n", "", s)
    if s2 != s:
        open(path, "w").write(s2)
        print(f"loadLibrary removed: {os.path.basename(path)}")

# Layer 4: XSt native clinit calls
p = "work/src/smali_classes10/com/alightcreative/app/motion/activities/main/XSt.smali"
if os.path.exists(p):
    s = open(p).read()
    s2 = s.replace("    invoke-static {v0, v1}, Lstrxid0/GetCrying;->registerNativesForClass(ILjava/lang/Class;)V\n", "")
    s2 = s2.replace("    invoke-static {v1}, Lstrxid0/hidden/Hidden0;->special_clinit_1_00(Ljava/lang/Class;)V\n", "")
    open(p, "w").write(s2)
    print("XSt clinit cleaned")

# Layer 5: DCC stub
p = "work/src/smali_classes8/np/dcc/protect/EntryPoint.smali"
if os.path.exists(p):
    s = open(p).read()
    s2 = re.sub(r"[ \t]*invoke-static \{v\d+\}, Ljava/lang/System;->loadLibrary[^\n]*\n", "", s)
    open(p, "w").write(s2)
    print("DCC EntryPoint loadLibrary removed")

# Layer 6: Replace dangerous .so with empty ELF stubs
DANGEROUS = ["libsatriyaid.so", "libsatriyaid2.so", "libstrxid.so", "libstub.so"]
for arch, bits in [("armeabi-v7a", 32), ("arm64-v8a", 64)]:
    for lib in DANGEROUS:
        path = f"work/src/lib/{arch}/{lib}"
        if os.path.exists(path):
            orig = os.path.getsize(path)
            open(path, "wb").write(make_minimal_elf(bits))
            print(f"Stubbed {arch}/{lib}: {orig//1024}KB -> empty ELF")

print("Done - all layers patched")
