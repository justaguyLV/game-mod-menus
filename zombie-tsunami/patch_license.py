#!/usr/bin/env python3
"""Neutralize PairIP license/startup checks in decompiled smali.
Handles two variants:
  1. com.pairip.licensecheck.LicenseClient.checkLicense (Zombie Tsunami)
  2. com.pairip.StartupLauncher.launch (After Motion)
Usage: patch_license.py smali_dir
"""
import sys, re, os

smali_dir = sys.argv[1]

# --- Variant 1: LicenseClient.checkLicense ---
f1 = smali_dir + "/com/pairip/licensecheck/LicenseClient.smali"
if os.path.exists(f1):
    s = open(f1).read()
    m = re.search(
        r"\.method public static checkLicense\(Landroid/content/Context;\)V\n"
        r"(?:.*?\n)*?\s*\.end annotation\n",
        s)
    if m:
        insert_at = m.end()
        s2 = s[:insert_at] + "\n    return-void\n" + s[insert_at:]
        if s2 != s:
            open(f1, "w").write(s2)
            print("checkLicense neutralized (LicenseClient)")
        else:
            print("checkLicense: no change made")
    else:
        print("checkLicense method header not found, skipping")
else:
    print("LicenseClient.smali not found, skipping")

# --- Variant 2: StartupLauncher.launch (After Motion) ---
f2 = smali_dir + "/com/pairip/StartupLauncher.smali"
if os.path.exists(f2):
    s = open(f2).read()
    # Replace the body of launch() with just monitor-enter + return-void + monitor-exit
    # Easiest: replace after the first monitor-enter with immediate return
    old = (
        ".method public static declared-synchronized launch()V\n"
        "    .locals 3\n"
        "\n"
        "    const-class v0, Lcom/pairip/StartupLauncher;\n"
        "\n"
        "    monitor-enter v0\n"
    )
    new = (
        ".method public static declared-synchronized launch()V\n"
        "    .locals 1\n"
        "\n"
        "    const-class v0, Lcom/pairip/StartupLauncher;\n"
        "\n"
        "    monitor-enter v0\n"
        "    monitor-exit v0\n"
        "\n"
        "    return-void\n"
        "\n"
        "    # original body removed by patch_license.py\n"
    )
    # Find end of method and replace everything between monitor-enter and .end method
    pattern = re.compile(
        r"(\.method public static declared-synchronized launch\(\)V.*?monitor-enter v0\n)"
        r".*?"
        r"(\.end method)",
        re.DOTALL
    )
    s2 = pattern.sub(
        ".method public static declared-synchronized launch()V\n"
        "    .locals 1\n\n"
        "    const-class v0, Lcom/pairip/StartupLauncher;\n\n"
        "    monitor-enter v0\n"
        "    monitor-exit v0\n\n"
        "    return-void\n"
        ".end method",
        s, count=1
    )
    if s2 != s:
        open(f2, "w").write(s2)
        print("StartupLauncher.launch() neutralized (After Motion)")
    else:
        print("StartupLauncher.launch: no change made, pattern not matched")
else:
    print("StartupLauncher.smali not found, skipping")

