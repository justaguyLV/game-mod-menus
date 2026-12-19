import sys, zipfile
apk, entry, out = sys.argv[1], sys.argv[2], sys.argv[3]
z = zipfile.ZipFile(apk)
open(out, 'wb').write(z.read(entry))
