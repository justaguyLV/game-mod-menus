#!/usr/bin/env python3
"""Inject Frida gadget loadLibrary into Subway Surfers Application.onCreate().
Usage: patch_subway.py <path_to_SubwayApplication.smali>
"""
import sys, re

app_path = sys.argv[1]
s = open(app_path).read()

LOAD_CALL = (
    '    const-string v0, "frida-gadget"\n\n'
    '    invoke-static {v0}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V\n\n'
)

pattern = re.compile(
    r'(\.method public onCreate\(\)V\n\s*\.locals \d+\n)'
)
m = pattern.search(s)
if not m:
    print("ERROR: onCreate() header not found")
    sys.exit(1)

# bump .locals to at least 1 (need v0)
header = m.group(1)
header2 = re.sub(r'\.locals (\d+)', lambda mm: '.locals ' + str(max(1, int(mm.group(1)))), header)

s2 = s[:m.start()] + header2 + "\n" + LOAD_CALL + s[m.end():]
open(app_path, "w").write(s2)
print("Injected loadLibrary into onCreate()")
