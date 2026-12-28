#!/usr/bin/env python3
"""
Neutralize GameActivity.AndroidThunkJava_VerifyRuntime() in Special Forces
Group 2. It checks, in order: exact package name, the installed APK's
signing cert SHA-256 (against a hardcoded value), and a runtime-integrity
asset hash of the native library -- returning "E_PACKAGE"/"E_CERT"/etc. on
any mismatch, or empty string on success. Since we resign with a new key,
the cert check alone would already fail every build we make. Make the
whole method return "" (success) immediately, before any of the checks run.
Single-method, single-dex patch (lives in classes.dex, same file we already
touch for the dumper injection in GAME11).
"""
import re
import sys

path = sys.argv[1] + "/com/epicgames/ue4/GameActivity.smali"
s = open(path, encoding="utf-8").read()

m = re.search(
    r'(\.method public AndroidThunkJava_VerifyRuntime\(\)Ljava/lang/String;\n'
    r'    \.registers \d+\n)',
    s,
)
assert m, "AndroidThunkJava_VerifyRuntime header not found"

insert_point = m.end()
patch = (
    "\n"
    "    const-string v0, \"\"\n"
    "\n"
    "    return-object v0\n"
)
s2 = s[:insert_point] + patch + s[insert_point:]
assert s2 != s
open(path, "w", encoding="utf-8").write(s2)
print("PATCHED: AndroidThunkJava_VerifyRuntime() now returns \"\" (success) immediately")
