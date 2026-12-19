#!/usr/bin/env python3
"""Force VipStatusExtKt.isPay(LVVEVipStatus)Z (the central ext-fun that marks a
VipStatus as 'requires payment') to always return false across all of CapCut's
pay-gated materials/filters/exports/resolutions/watermark checks.

This single predicate is referenced from 6 separate dex files throughout the
37-dex codebase (classes13/15/19/20/25/26), and classes26.dex is the one that
DEFINES the class (com/vega/subscriptionapi/ext/VipStatusExtKt). Patching the
single definition flips every call site app-wide -- no other dex needs touching.

Usage: patch_vipstatus.py <smali_dir_of_classes26>
"""
import sys, re

f = sys.argv[1] + "/com/vega/subscriptionapi/ext/VipStatusExtKt.smali"
s = open(f).read()

pattern = re.compile(
    r'\.method public static final c\(Lcom/vega/middlebridge/swig/LVVEVipStatus;\)Z\n'
    r'.*?'
    r'\n\.end method',
    re.DOTALL
)
m = pattern.search(s)
if not m:
    sys.exit("isPay() method c() not found -- refusing to patch")

already = (
    '.method public static final c(Lcom/vega/middlebridge/swig/LVVEVipStatus;)Z\n'
    '    .registers 1\n\n'
    '    const/4 v0, 0x0\n\n'
    '    return v0\n'
    '.end method'
)
if m.group(0) == already:
    print("already patched")
    sys.exit(0)

new_method = already
s2 = s[:m.start()] + new_method + s[m.end():]
open(f, 'w').write(s2)
print("VipStatusExtKt.isPay() patched -> always false (global pro/pay-gate disabled)")
