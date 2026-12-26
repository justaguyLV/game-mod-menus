#!/usr/bin/env python3
"""Surgically replace dex files + add frida-gadget .so files into the
PRISTINE original SFG2 apk, keeping manifest/resources/existing native
libs byte-for-byte identical. New .so files are added STORED (uncompressed)
since the manifest declares extractNativeLibs="false" -- adding them
DEFLATED would break native lib loading (same bug we hit with After
Motion/Subway earlier).

Usage: splice_dex_sfg2.py <original.apk> <rebuilt_by_apktool.apk> <output.apk> <extra_files_dir>
"""
import sys, zipfile, os

orig_path, rebuilt_path, out_path, extra_dir = sys.argv[1:5]

orig = zipfile.ZipFile(orig_path, 'r')
rebuilt = zipfile.ZipFile(rebuilt_path, 'r')

dex_names = set(n for n in orig.namelist() if n.startswith('classes') and n.endswith('.dex'))
print(f"Dex entries to replace: {sorted(dex_names)}")

extra_files = {}
for root, _, files in os.walk(extra_dir):
    for f in files:
        full = os.path.join(root, f)
        rel = os.path.relpath(full, extra_dir).replace(os.sep, '/')
        extra_files[rel] = full
print(f"Extra files to add (STORED): {list(extra_files.keys())}")

out = zipfile.ZipFile(out_path, 'w', zipfile.ZIP_DEFLATED)

written = set()
for item in orig.infolist():
    name = item.filename
    if name in dex_names:
        data = rebuilt.read(name)
        print(f"  replacing {name}: {len(orig.read(name))} -> {len(data)} bytes")
    else:
        data = orig.read(name)
    zi = zipfile.ZipInfo(name, date_time=item.date_time)
    zi.compress_type = item.compress_type
    zi.external_attr = item.external_attr
    out.writestr(zi, data)
    written.add(name)

for rel, full in extra_files.items():
    if rel in written:
        continue
    with open(full, 'rb') as f:
        data = f.read()
    zi = zipfile.ZipInfo(rel)
    zi.compress_type = zipfile.ZIP_STORED  # must match extractNativeLibs="false"
    zi.external_attr = (0o644 & 0xFFFF) << 16
    out.writestr(zi, data)
    print(f"  added new file (STORED): {rel} ({len(data)} bytes)")

out.close()
orig.close()
rebuilt.close()
print(f"Done -> {out_path}")
