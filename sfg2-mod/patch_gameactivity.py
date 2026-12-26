#!/usr/bin/env python3
"""Inject System.loadLibrary("frida-gadget") at the very start of
GameActivity.onCreate(), reusing v0 (always safe: Dalvik's verifier
requires every local register be WRITTEN before it's ever READ, so the
method's real code will overwrite v0 with its real value before reading
it -- no need to bump .locals or touch any invoke-static/range form).
Wrapped in try/catch so a load failure can't crash the game.

Usage: patch_gameactivity.py <path_to_GameActivity.smali>
"""
import sys, re

path = sys.argv[1]
s = open(path).read()

pattern = re.compile(
    r'(\.method public onCreate\(Landroid/os/Bundle;\)V\n\s*\.locals \d+\n)'
)
m = pattern.search(s)
if not m:
    print("ERROR: onCreate(Landroid/os/Bundle;)V header not found")
    sys.exit(1)

INJECT = (
    "\n    :try_start_frida\n"
    "    const-string v0, \"frida-gadget\"\n\n"
    "    invoke-static {v0}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V\n\n"
    "    goto :try_end_frida\n"
    "    :catch_frida\n"
    "    move-exception v0\n\n"
    "    :try_end_frida\n"
    "    .catch Ljava/lang/Throwable; {:try_start_frida .. :try_end_frida} :catch_frida\n\n"
)

s2 = s[:m.end()] + INJECT + s[m.end():]
open(path, "w").write(s2)
print("Injected loadLibrary into GameActivity.onCreate() using v0 (no .locals change needed)")
