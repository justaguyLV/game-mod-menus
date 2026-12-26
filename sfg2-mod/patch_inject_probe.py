#!/usr/bin/env python3
"""
Inject System.loadLibrary("sfg2probe") into com/epicgames/ue4/GameActivity.smali
right after invoke-super/range {p0 .. p1}, NativeActivity;->onCreate -- the same
proven anchor patch_inject_dumper.py uses (libUE4.so is already loaded by
NativeActivity at that point). Only this one smali file is touched.
"""
import sys

path = sys.argv[1] + "/com/epicgames/ue4/GameActivity.smali"
s = open(path, encoding="utf-8").read()

anchor = "invoke-super/range {p0 .. p1}, Landroid/app/NativeActivity;->onCreate(Landroid/os/Bundle;)V\n"
assert s.count(anchor) == 1, f"anchor not found exactly once (found {s.count(anchor)})"

injected = (
    anchor
    + "\n"
    + "    const-string v0, \"sfg2probe\"\n"
    + "\n"
    + "    invoke-static {v0}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V\n"
)
s2 = s.replace(anchor, injected)
assert s2 != s
open(path, "w", encoding="utf-8").write(s2)
print("PATCHED: sfg2probe loadLibrary injected after NativeActivity.onCreate")
