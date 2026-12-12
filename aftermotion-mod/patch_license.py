#!/usr/bin/env python3
"""Make com.pairip.licensecheck.LicenseClient.checkLicense a no-op, so a
resigned (different-signature) APK doesn't try to contact the Play Store
license check at startup and fail/crash because of it.

This does NOT defeat native-level anti-tamper/integrity checks that some
apps additionally ship (see SKILL.md section 5's "hard wall" note) -- it
only stops this one Java-level callback from firing.

Usage: patch_license.py <path to baksmali'd smali_classes dir>
The dir must contain com/pairip/licensecheck/LicenseClient.smali.
"""
import sys
import re

f = sys.argv[1] + "/com/pairip/licensecheck/LicenseClient.smali"
s = open(f).read()

m = re.search(
    r"\.method public static checkLicense\(Landroid/content/Context;\)V\n"
    r"(?:.*?\n)*?\s*\.end annotation\n",
    s,
)
if not m:
    sys.exit("checkLicense method header (with its parameter annotation) not found")

# Insert AFTER .end annotation, never right after .locals -- the method's
# parameter-name annotation block has to come first or smali won't verify.
insert_at = m.end()
s2 = s[:insert_at] + "\n    return-void\n" + s[insert_at:]
if s2 == s:
    sys.exit("no change made")

open(f, "w").write(s2)
print("checkLicense neutralized")
