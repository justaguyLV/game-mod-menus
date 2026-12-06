#!/usr/bin/env python3
"""Patch libcgame.so (Zombie Tsunami 4.7.5, armeabi-v7a): getStat(id) returns 9,999,999
for id 3 (coins) and id 0x1b (diamonds). Offline single-player cheat, no purchase faking.
Usage: patch_zt.py in.so out.so"""
import sys, hashlib

SITE = 0xB5D36    # getStat vtable slot 0x20 of the stats manager
CAVE = 0x389870   # dead libpng write function (png_write_iTXt), used as code cave
SITE_ORIG = bytes.fromhex("00eb8100")
SITE_NEW = bytes.fromhex("d3f29bbd")                       # b.w CAVE
CAVE_ORIG = bytes.fromhex("00482de904b08de212dd4de278040be57c140be580240be58434")
CAVE_NEW = bytes.fromhex("032905d01b2903d000eb81002cf55dba49f27f60c4f618307047")

def main():
    src, dst = sys.argv[1], sys.argv[2]
    d = bytearray(open(src, "rb").read())
    if len(d) != 3861604:
        sys.exit("unexpected libcgame.so size %d (wrong game version?)" % len(d))
    if bytes(d[SITE:SITE + 4]) != SITE_ORIG:
        sys.exit("bytes at getStat do not match, refusing to patch")
    if bytes(d[CAVE:CAVE + len(CAVE_ORIG)]) != CAVE_ORIG:
        sys.exit("bytes at cave do not match, refusing to patch")
    d[SITE:SITE + 4] = SITE_NEW
    d[CAVE:CAVE + len(CAVE_NEW)] = CAVE_NEW
    open(dst, "wb").write(d)
    print("patched ok, sha256", hashlib.sha256(d).hexdigest())

main()
