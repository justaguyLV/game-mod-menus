#!/usr/bin/env python3
"""Patch Discord's Nitro/Boost gradient colors directly inside the compiled
resources.arsc binary -- no apktool decode/rebuild at all, because apktool's
full resource rebuild fails on this app (private-resource-reference and
missing-attribute errors unrelated to this change; a known class of
apktool/aapt2 issue on very large, modern, Material3-based apps).

Each target color's exact byte offset is located via androguard's
ARSCParser (entry.start + 12 == the 4-byte little-endian ARGB32 "data"
field of its Res_value structure), so only that one 4-byte value is
touched -- safe even though one of these ARGB values (Discord's own
"blurple" brand purple, #5865F2) appears many other times in the file
for unrelated UI elements that must stay untouched.

Usage: patch_colors_arsc.py <path to resources.arsc, edited in place>
"""
import struct
import sys
import logging

logging.disable(logging.CRITICAL)
from androguard.core.axml import ARSCParser  # noqa: E402

PACKAGE = "com.discord"
NEW_VALUES = {
    "guild_boosting_pink": 0xFFFFD700,
    "premium_tier_0_blue_for_gradients": 0xFFFFD700,
    "premium_tier_0_purple_for_gradients": 0xFF9B111E,
    "premium_tier_2_pink_for_gradients": 0xFFFFEB3B,
    "premium_tier_2_purple_for_gradients": 0xFFFFC000,
    "premium_tier_2_purple_for_gradients_2": 0xFFB0121E,
}

path = sys.argv[1]
raw = open(path, "rb").read()
a = ARSCParser(raw)
data = bytearray(raw)

count = 0
for name, newval in NEW_VALUES.items():
    rid = a.get_res_id_by_key(PACKAGE, "color", name)
    if rid is None:
        print(f"WARNING: resource not found, skipping: {name}")
        continue
    configs = a.get_res_configs(rid)
    if len(configs) != 1:
        print(f"WARNING: expected exactly 1 config for {name}, got {len(configs)} -- skipping")
        continue
    _, entry = configs[0]
    val_off = entry.start + 12  # 8-byte entry header + 4-byte Res_value prefix
    data[val_off:val_off + 4] = struct.pack("<I", newval)
    count += 1
    print(f"{name}: offset {hex(val_off)} -> {hex(newval)}")

open(path, "wb").write(bytes(data))
print(f"{count}/{len(NEW_VALUES)} colors patched in {path}")
if count != len(NEW_VALUES):
    sys.exit("not all colors were patched -- refusing to ship a partial result")
