#!/usr/bin/env python3
"""Make com.pairip.licensecheck.LicenseClient.checkLicense a no-op in the
decompiled smali, so the offline-mod APK doesn't try to contact Play
license check at startup. Usage: patch_license.py smali_dir"""
import sys, re

f = sys.argv[1] + "/com/pairip/licensecheck/LicenseClient.smali"
s = open(f).read()
m = re.search(
    r'\.method public static checkLicense\(Landroid/content/Context;\)V\n'
    r'(?:.*?\n)*?\s*\.end annotation\n',
    s)
if not m:
    sys.exit("checkLicense method header not found, refusing to patch")
insert_at = m.end()
s2 = s[:insert_at] + "\n    return-void\n" + s[insert_at:]
if s2 == s:
    sys.exit("no change made")
open(f, "w").write(s2)
print("checkLicense neutralized")
