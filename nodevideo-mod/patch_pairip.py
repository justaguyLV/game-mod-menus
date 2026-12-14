#!/usr/bin/env python3
"""
Neutralize PairIP's LicenseClient.checkLicense() in Node Video so it never
contacts com.android.vending's licensing service, so it never shows the
"Get this app from Play" paywall screen (PAYLOAD_PAYWALL / PAYWALL_INTENT).
Same technique used for After Motion / Zombie Tsunami: make the method
void-return immediately, right after any required annotation block.
Handles both baksmali's raw ".registers N" and apktool's ".locals N" output.
"""
import re
import sys

path = sys.argv[1] + "/com/pairip/licensecheck/LicenseClient.smali"
s = open(path, encoding="utf-8").read()

m = re.search(
    r'(\.method public static checkLicense\(Landroid/content/Context;\)V\n'
    r'    \.(?:registers|locals) \d+\n'
    r'(?:.*?\.end annotation\n)?)',
    s,
    re.DOTALL,
)
assert m, "checkLicense header/annotation block not found"

insert_point = m.end()
s2 = s[:insert_point] + "\n    return-void\n" + s[insert_point:]

assert s2 != s
open(path, "w", encoding="utf-8").write(s2)
print("PATCHED: checkLicense() now void-returns immediately")
