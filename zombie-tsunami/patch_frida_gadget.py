#!/usr/bin/env python3
"""Inject System.loadLibrary("frida-gadget") as the very first instruction of
com.pairip.application.Application's <clinit>, so the gadget's embedded script
(libfrida-gadget.script.so) attaches before any app code -- including PairIP's
own startup/integrity routines -- runs. Usage: patch_frida_gadget.py smali_dir
"""
import sys

f = sys.argv[1] + "/com/pairip/application/Application.smali"
s = open(f).read()

needle = (
    ".method static constructor <clinit>()V\n"
    "    .locals 1\n"
)
if needle not in s:
    sys.exit("clinit header not found, refusing to patch")

inject = (
    needle
    + '    const-string v0, "frida-gadget"\n\n'
    + "    invoke-static {v0}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V\n\n"
)
s2 = s.replace(needle, inject, 1)
if s2 == s:
    sys.exit("no change made")
open(f, "w").write(s2)
print("frida-gadget loadLibrary injected into Application.<clinit>")
