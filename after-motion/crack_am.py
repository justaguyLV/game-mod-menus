import os, re, glob

def rm(s, pattern):
    return re.sub(r'[ \t]*' + pattern + r'[^\n]*\n', '', s)

# 1. شيل StartupLauncher.launch() من كل ملف
for path in glob.glob("work/src/smali_classes*/**/*.smali", recursive=True):
    s = open(path).read()
    if 'StartupLauncher;->launch()V' in s:
        s2 = rm(s, r'invoke-static \{[^}]*\}, Lcom/pairip/StartupLauncher;->launch\(\)V')
        if s2 != s:
            open(path, "w").write(s2)
            print(f"StartupLauncher removed: {os.path.basename(path)}")

# 2. شيل killPM و killOpen من com/strxid.smali
p = "work/src/smali_classes7/com/strxid.smali"
s = open(p).read()
# احذف كل الـ <clinit> body واستبدلها بـ return-void فقط
s2 = re.sub(
    r'(\.method static constructor <clinit>\(\)V\n)(.*?)(\.end method)',
    lambda m: m.group(1) + '    .locals 0\n\n    return-void\n\n' + m.group(3),
    s, count=1, flags=re.DOTALL
)
open(p, "w").write(s2)
print("strxid <clinit> cleared")

# 3. شيل loadLibrary من satriyaid loaders
for path in glob.glob("work/src/smali_classes*/**/*.smali", recursive=True):
    s = open(path).read()
    if 'loadLibrary' in s and ('satriyaid' in s.lower() or 'strxid' in s.lower() or 'stub' in s.lower()):
        s2 = rm(s, r'invoke-static \{[^}]*\}, Ljava/lang/System;->loadLibrary')
        if s2 != s:
            open(path, "w").write(s2)
            print(f"loadLibrary removed: {os.path.basename(path)}")

# 4. شيل registerNativesForClass و special_clinit
for path in glob.glob("work/src/smali_classes*/**/*.smali", recursive=True):
    s = open(path).read()
    s2 = rm(s, r'invoke-static \{[^}]*\}, Lstrxid0/[^;]+;->registerNativesForClass')
    s2 = rm(s2, r'invoke-static \{[^}]*\}, Lstrxid0/[^;]+;->special_clinit')
    if s2 != s:
        open(path, "w").write(s2)
        print(f"strxid0 calls removed: {os.path.basename(path)}")

# 5. شيل VMRunner.invoke
for path in glob.glob("work/src/smali_classes*/**/*.smali", recursive=True):
    s = open(path).read()
    if 'VMRunner' in s:
        s2 = rm(s, r'invoke-static \{[^}]*\}, Lcom/pairip/VMRunner;->invoke')
        if s2 != s:
            open(path, "w").write(s2)
            print(f"VMRunner removed: {os.path.basename(path)}")

# ملاحظة: نحتفظ بـ .so الأصلية - لا نستبدلها هالمرة
print("\nDone - kept original SO files")
