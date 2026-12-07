#!/usr/bin/env python3
"""Inject System.loadLibrary("frida-gadget") into com.pairip.application.
Application's <init>, right after the super() call -- i.e. once the
Application object actually exists, instead of the fragile static <clinit>
moment where no instance, classloader context, or JNI env is fully ready yet.
Usage: patch_frida_gadget.py smali_dir"""
import sys

f = sys.argv[1] + "/com/pairip/application/Application.smali"
s = open(f).read()

needle = (
    ".method public constructor <init>()V\n"
    "    .locals 0\n"
    "\n"
    "    invoke-direct {p0}, Lcom/alightcreative/app/motion/AlightMotionApplication;-><init>()V\n"
    "\n"
)
if needle not in s:
    sys.exit("<init> body not found, refusing to patch")

inject = (
    needle
    + '    const-string v0, "frida-gadget"\n\n'
    + "    :try_start_0\n"
    + "    invoke-static {v0}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V\n"
    + "    :try_end_0\n"
    + "    .catch Ljava/lang/Throwable; {:try_start_0 .. :try_end_0} :catch_0\n"
    + "    goto :goto_0\n\n"
    + "    :catch_0\n"
    + "    move-exception v0\n\n"
    + "    :goto_0\n"
)
s2 = s.replace(needle, inject, 1)
s2 = s2.replace(
    ".method public constructor <init>()V\n    .locals 0\n",
    ".method public constructor <init>()V\n    .locals 1\n",
)
if s2 == s:
    sys.exit("no change made")
open(f, "w").write(s2)
print("frida-gadget loadLibrary injected into Application.<init>, wrapped in try/catch")
