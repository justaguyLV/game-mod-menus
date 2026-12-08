#!/usr/bin/env python3
"""Inject System.loadLibrary("frida-gadget") into com.pairip.application.Application.

Strategy: inject ONLY into <clinit> (static constructor), right after the
StartupLauncher.launch() call. This fires earlier than <init> and avoids
any timing race with AlightMotionApplication initialisation.
Also cleans up any previous <init> injection to avoid double-load.

Falls back to <init> injection if <clinit> pattern not found.

Usage: patch_frida_gadget.py smali_dir
"""
import sys, re

f = sys.argv[1] + "/com/pairip/application/Application.smali"
s = open(f).read()

LOAD_GADGET_CLINIT = (
    '\n    const-string v0, "frida-gadget"\n\n'
    '    :try_start_fg\n'
    '    invoke-static {v0}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V\n'
    '    :try_end_fg\n'
    '    .catch Ljava/lang/Throwable; {:try_start_fg .. :try_end_fg} :catch_fg\n'
    '    goto :goto_fg\n\n'
    '    :catch_fg\n'
    '    move-exception v0\n\n'
    '    :goto_fg\n'
)

LOAD_GADGET_INIT = (
    '\n    const-string v0, "frida-gadget"\n\n'
    '    :try_start_0\n'
    '    invoke-static {v0}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V\n'
    '    :try_end_0\n'
    '    .catch Ljava/lang/Throwable; {:try_start_0 .. :try_end_0} :catch_0\n'
    '    goto :goto_0\n\n'
    '    :catch_0\n'
    '    move-exception v0\n\n'
    '    :goto_0\n'
)

patched = False

# Step 0: clean up any previous <init> injection (old runs)
super_match = re.search(r'\.super\s+(L[\w/]+;)', s)
if super_match:
    super_cls = super_match.group(1)
    # Remove old <init> injection if present, restore .locals 0
    old_init_injected = (
        '.method public constructor <init>()V\n'
        '    .locals 1\n'
        '\n'
        f'    invoke-direct {{p0}}, {super_cls}-><init>()V\n'
        + LOAD_GADGET_INIT
        + '    return-void\n'
        '.end method\n'
    )
    clean_init = (
        '.method public constructor <init>()V\n'
        '    .locals 0\n'
        '\n'
        f'    invoke-direct {{p0}}, {super_cls}-><init>()V\n'
        '\n'
        '    return-void\n'
        '.end method\n'
    )
    if old_init_injected in s:
        s = s.replace(old_init_injected, clean_init, 1)
        print("Removed previous <init> injection (cleanup)")

# Step 1: inject in <clinit> after StartupLauncher.launch()
clinit_needle = (
    '    invoke-static {}, Lcom/pairip/StartupLauncher;->launch()V\n'
    '\n'
    '    return-void\n'
    '.end method\n'
)
clinit_inject = (
    '    invoke-static {}, Lcom/pairip/StartupLauncher;->launch()V\n'
    + LOAD_GADGET_CLINIT
    + '    return-void\n'
    '.end method\n'
)

# Check not already patched
if 'frida-gadget' not in s and clinit_needle in s:
    s2 = s.replace(clinit_needle, clinit_inject, 1)
    open(f, "w").write(s2)
    print("frida-gadget loadLibrary injected into Application.<clinit> after StartupLauncher.launch()")
    patched = True
elif 'frida-gadget' in s and ':try_start_fg' in s:
    open(f, "w").write(s)
    print("Application.<clinit> already has frida-gadget injection (no change needed)")
    patched = True

# Step 2: fallback — <init>
if not patched:
    if super_match:
        super_cls = super_match.group(1)
        init_block = re.search(
            r'(\.method public constructor <init>\(\)V\n'
            r'    \.locals )(\d+)(\n\n'
            r'    invoke-direct \{p0\}, ' + re.escape(super_cls) + r'-><init>\(\)V\n)',
            s
        )
        if init_block:
            old = init_block.group(0)
            new = init_block.group(1) + '1' + init_block.group(3) + LOAD_GADGET_INIT
            s2 = s.replace(old, new, 1)
            open(f, "w").write(s2)
            print(f"frida-gadget injected into Application.<init> (fallback, super={super_cls})")
            patched = True

if not patched:
    sys.exit("Could not find injection point in Application.smali — refusing to patch")
