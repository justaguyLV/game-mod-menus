#!/usr/bin/env python3
"""Neutralize PairIP protection in decompiled smali.
Handles:
  1. com.pairip.licensecheck.LicenseClient.checkLicense (Zombie Tsunami)
  2. com.pairip.StartupLauncher (After Motion) — nullifies launch() and restoreString()
  3. com.pairip.VMRunner.invoke — already stubbed to return null by PairIP itself

Usage: patch_license.py smali_dir
"""
import sys, re, os

smali_dir = sys.argv[1]

# --- Variant 1: LicenseClient.checkLicense (ZT) ---
f1 = smali_dir + "/com/pairip/licensecheck/LicenseClient.smali"
if os.path.exists(f1):
    s = open(f1).read()
    patched = re.sub(
        r"(\.method public static checkLicense\(Landroid/content/Context;\)V\n(?:.*?\n)*?\.registers \d+\n)",
        lambda m: m.group(0) + "\n    return-void\n",
        s, count=1
    )
    if patched != s:
        open(f1, "w").write(patched)
        print("checkLicense neutralized (LicenseClient)")
    else:
        print("checkLicense: pattern not matched, trying simple inject")
        # Fallback: inject return-void after .locals line
        patched2 = re.sub(
            r"(\.method public static checkLicense\(Landroid/content/Context;\)V\n\s*\.locals \d+\n)",
            lambda m: m.group(0) + "\n    return-void\n",
            s, count=1
        )
        if patched2 != s:
            open(f1, "w").write(patched2)
            print("checkLicense neutralized (fallback)")
        else:
            print("checkLicense: could not patch")
else:
    print("LicenseClient.smali not found, skipping")

# --- Variant 2: StartupLauncher (After Motion) ---
f2 = smali_dir + "/com/pairip/StartupLauncher.smali"
if os.path.exists(f2):
    # Replace entire .smali with a minimal stub that does nothing
    stub = """.class public final Lcom/pairip/StartupLauncher;
.super Ljava/lang/Object;

.field private static launchCalled:Z

.method private constructor <init>()V
    .locals 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V
    return-void
.end method

.method public static declared-synchronized launch()V
    .locals 1
    const-class v0, Lcom/pairip/StartupLauncher;
    monitor-enter v0
    monitor-exit v0
    return-void
.end method

.method private static restoreString()V
    .locals 0
    return-void
.end method
"""
    open(f2, "w").write(stub)
    print("StartupLauncher fully stubbed (launch + restoreString)")
else:
    print("StartupLauncher.smali not found, skipping")

# --- VMRunner already stubbed (returns null), nothing to do ---
f3 = smali_dir + "/com/pairip/VMRunner.smali"
if os.path.exists(f3):
    print("VMRunner.smali exists - already returns null, no patch needed")

