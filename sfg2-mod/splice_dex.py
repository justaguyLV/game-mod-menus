#!/usr/bin/env python3
"""
Surgically replace ONLY the dex files (and optionally add new files like
frida-gadget libs) into a pristine original APK zip, keeping EVERY other
entry (AndroidManifest.xml, resources.arsc, etc.) byte-for-byte identical
to avoid apktool's manifest re-encoding corrupting modern (API36+) APKs.

Usage:
  splice_dex.py <original.apk> <rebuilt_by_apktool.apk> <output.apk> [extra_files_dir]

extra_files_dir (optional): a directory whose contents get ADDED into the
output zip under the same relative path (e.g. lib/armeabi-v7a/libfrida-gadget.so).
Files that already exist in original.apk get overwritten; new ones get appended.
"""
import sys, zipfile, shutil

orig_path = sys.argv[1]
rebuilt_path = sys.argv[2]
out_path = sys.argv[3]
extra_dir = sys.argv[4] if len(sys.argv) > 4 else None

orig = zipfile.ZipFile(orig_path, 'r')
rebuilt = zipfile.ZipFile(rebuilt_path, 'r')

dex_names = set(n for n in orig.namelist() if n.startswith('classes') and n.endswith('.dex'))
print(f"Dex entries to replace: {sorted(dex_names)}")

extra_files = {}
if extra_dir:
    import os
    for root, _, files in os.walk(extra_dir):
        for f in files:
            full = os.path.join(root, f)
            rel = os.path.relpath(full, extra_dir)
            extra_files[rel.replace(os.sep, '/')] = full
    print(f"Extra files to add: {list(extra_files.keys())}")

out = zipfile.ZipFile(out_path, 'w', zipfile.ZIP_DEFLATED)

written = set()
for item in orig.infolist():
    name = item.filename
    if name in dex_names:
        data = rebuilt.read(name)
        print(f"  replacing {name}: {len(orig.read(name))} -> {len(data)} bytes")
    else:
        data = orig.read(name)
    # preserve original compression type where possible
    zi = zipfile.ZipInfo(name, date_time=item.date_time)
    zi.compress_type = item.compress_type
    zi.external_attr = item.external_attr
    out.writestr(zi, data)
    written.add(name)

# add any new extra files not already present (e.g. frida-gadget .so)
for rel, full in extra_files.items():
    if rel in written:
        # overwrite existing (shouldn't normally happen)
        continue
    with open(full, 'rb') as f:
        data = f.read()
    out.writestr(rel, data)
    print(f"  added new file: {rel} ({len(data)} bytes)")

out.close()
orig.close()
rebuilt.close()
print(f"Done -> {out_path}")
