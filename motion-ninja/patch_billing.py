#!/usr/bin/env python3
"""Patch Motion Ninja's central purchase-check Lhc/l;->s(Ljava/lang/String;)Z
to always return true. This single function gates ~113 call sites across
the whole app (global VIP status + every per-feature pack check), so
patching it unlocks everything: watermark removal, all filters, fonts,
transitions, stickers, music, etc.

Usage: patch_billing.py <path_to_hc/l.smali>
"""
import sys, re

path = sys.argv[1]
s = open(path).read()

pattern = re.compile(
    r'\.method public static s\(Ljava/lang/String;\)Z\n'
    r'(?:.*?\n)*?'
    r'\.end method',
    re.DOTALL
)

new_body = (
    ".method public static s(Ljava/lang/String;)Z\n"
    "    .locals 1\n\n"
    "    const/4 v0, 0x1\n\n"
    "    return v0\n"
    ".end method"
)

m = pattern.search(s)
if not m:
    print("ERROR: method s(Ljava/lang/String;)Z not found")
    sys.exit(1)

s2 = s[:m.start()] + new_body + s[m.end():]
open(path, "w").write(s2)
print("Patched hc/l;->s(Ljava/lang/String;)Z to always return true")
