#!/usr/bin/env python3
"""Force xi.d.Hf9(OracleResponse) -> UserStatus to always treat the user as
NOT free (i.e. Pro), regardless of what Bending Spoons' own backend
("Oracle") returns in Settings.isFreeUser(). This is a pure dex/smali
patch -- no native code involved, since this app (unlike the Unity/IL2CPP
games this pipeline usually targets) is a plain Kotlin/Java app.

Usage: patch_prostatus.py <smali_dir_containing_xi/d.smali>
"""
import sys

f = sys.argv[1] + "/xi/d.smali"
s = open(f).read()

old = (
    "    invoke-virtual {v0}, Lcom/bendingspoons/oracle/models/Settings;->isFreeUser()Z\n"
    "\n"
    "    .line 13\n"
    "    move-result v2\n"
)
new = old + "\n    .line 13\n    const/4 v2, 0x0\n"

if old not in s:
    sys.exit("isFreeUser call pattern not found -- app code may have changed")
if s.count(old) != 1:
    sys.exit("pattern not unique -- refusing to patch blindly")

open(f, "w").write(s.replace(old, new, 1))
print("xi.d.Hf9: isFreeUser forced to false (Pro unlocked)")
