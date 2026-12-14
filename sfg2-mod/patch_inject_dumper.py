#!/usr/bin/env python3
"""
Inject a System.loadLibrary("MobileDumper-7") call into
com/epicgames/ue4/GameActivity.smali right after
invoke-super {...}, Landroid/app/NativeActivity;->onCreate(...)V
-- i.e. right after libUE4.so is already loaded by NativeActivity itself
(android.app.lib_name="UE4" in the manifest loads it before any Java runs).
Only this one smali file (which lives in classes.dex alone) is touched.
"""
import re
import sys

path = sys.argv[1] + "/com/epicgames/ue4/GameActivity.smali"
s = open(path, encoding="utf-8").read()

anchor = "invoke-super/range {p0 .. p1}, Landroid/app/NativeActivity;->onCreate(Landroid/os/Bundle;)V\n"
assert s.count(anchor) == 1, f"anchor not found exactly once (found {s.count(anchor)})"

injected = (
    anchor
    + "\n"
    + "    const-string v0, \"MobileDumper-7\"\n"
    + "\n"
    + "    invoke-static {v0}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V\n"
)

s2 = s.replace(anchor, injected)
assert s2 != s
open(path, "w", encoding="utf-8").write(s2)
print("PATCHED: MobileDumper-7 loadLibrary injected after NativeActivity.onCreate")
