import sys, zipfile, hashlib
src, dst, entry, newfile = sys.argv[1], sys.argv[2], sys.argv[3], sys.argv[4]
zi = zipfile.ZipFile(src)
with zipfile.ZipFile(dst, 'w', compression=zipfile.ZIP_DEFLATED, compresslevel=6) as zo:
    for it in zi.infolist():
        if it.filename == entry:
            zo.write(newfile, entry)
        else:
            zo.writestr(it, zi.read(it.filename))
z1 = zipfile.ZipFile(src)
z2 = zipfile.ZipFile(dst)
assert len(z1.namelist()) == len(z2.namelist()), "entry count mismatch"
bad = 0
for n in z1.namelist():
    if n != entry:
        if hashlib.md5(z1.read(n)).hexdigest() != hashlib.md5(z2.read(n)).hexdigest():
            bad += 1
            print("UNEXPECTED DIFF:", n)
print("entries match:", len(z1.namelist()) == len(z2.namelist()), "unexpected diffs:", bad)
assert bad == 0, "collateral changes detected -- aborting"
changed = hashlib.md5(z1.read(entry)).hexdigest() != hashlib.md5(z2.read(entry)).hexdigest()
print(entry, "changed:", changed)
assert changed, "patched entry is byte-identical to original -- patch did not apply"
