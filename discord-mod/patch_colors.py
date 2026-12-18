#!/usr/bin/env python3
"""Replace Discord's Nitro/Boost gradient colors (blue/purple/pink) with
yellow/gold/royal-red. Resource-only change, no code touched.
Usage: patch_colors.py <path to res/values/colors.xml>
"""
import sys

p = sys.argv[1]
s = open(p).read()

replacements = {
    '<color name="guild_boosting_pink">#ffff73fa</color>':
        '<color name="guild_boosting_pink">#ffFFD700</color>',
    '<color name="premium_tier_0_blue_for_gradients">#ff007cc2</color>':
        '<color name="premium_tier_0_blue_for_gradients">#ffFFD700</color>',
    '<color name="premium_tier_0_purple_for_gradients">#ff5865f2</color>':
        '<color name="premium_tier_0_purple_for_gradients">#ff9B111E</color>',
    '<color name="premium_tier_2_pink_for_gradients">#ffab5d8a</color>':
        '<color name="premium_tier_2_pink_for_gradients">#ffFFEB3B</color>',
    '<color name="premium_tier_2_purple_for_gradients">#ff8547c6</color>':
        '<color name="premium_tier_2_purple_for_gradients">#ffFFC000</color>',
    '<color name="premium_tier_2_purple_for_gradients_2">#ffb845c1</color>':
        '<color name="premium_tier_2_purple_for_gradients_2">#ffB0121E</color>',
}

count = 0
for old, new in replacements.items():
    if old not in s:
        print(f"WARNING: not found, skipping: {old}")
        continue
    if s.count(old) != 1:
        print(f"WARNING: not unique, skipping: {old}")
        continue
    s = s.replace(old, new)
    count += 1

open(p, 'w').write(s)
print(f"{count}/{len(replacements)} colors replaced")
