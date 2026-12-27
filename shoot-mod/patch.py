#!/usr/bin/env python3
"""Shoot the Box 13.1.5 (armeabi-v7a): infinite ammo + no leaderboard score upload.
Usage: patch.py libil2cpp.so  (patched in place; aborts if the bytes don't match)."""
import struct, sys

RET = bytes.fromhex("1eff2fe1")            # bx lr
RET_TRUE = bytes.fromhex("0100a0e3") + RET  # mov r0,#1 ; bx lr
PATCHES = [  # (name, virtual address, expected original bytes, new bytes)
    ("Ammunition.HasAmmo",      0x1087EFC, "1420d0e50010a0e1", RET_TRUE),
    ("Ammunition.RemoveBullet", 0x1087DA4, "30482de90040a0e1", RET),
    ("ReportScore(string)",     0x3CE1138, "30482de910d04de2", RET),
    ("ReportScore(board)",      0x3CE116C, "f04f2de90cd04de2", RET),
    ("ReportScore(instance)",   0x3D2037C, "f04b2de910d04de2", RET),
    ("Reporter.ReportScore",    0x3CE2A78, "f04b2de910d04de2", RET),
]

path = sys.argv[1]
d = bytearray(open(path, "rb").read())
phoff, = struct.unpack_from("<I", d, 28)
phentsize, phnum = struct.unpack_from("<HH", d, 42)
loads = []
for i in range(phnum):
    t, off, va, _, fsz = struct.unpack_from("<5I", d, phoff + i * phentsize)
    if t == 1:
        loads.append((va, off, fsz))
for name, va, expect, new in PATCHES:
    o = next(va - v + off for v, off, sz in loads if v <= va < v + sz)
    assert d[o:o + 8].hex() == expect, f"{name}: unexpected bytes {d[o:o+8].hex()}"
    d[o:o + len(new)] = new
    print("patched", name, hex(o))
open(path, "wb").write(d)
