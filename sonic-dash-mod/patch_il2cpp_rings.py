#!/usr/bin/env python3
"""Patch GemStorage.get_TotalCount(), RingStorage.get_TotalStarRings() and
RingStorage.get_TotalBankedRings() in Sonic Dash's libil2cpp.so (ARM32 native
code, armeabi-v7a) to unconditionally return 999999999, bypassing il2cpp
entirely (no dex/smali involved -- these are IL2CPP getters compiled to
native ARM machine code).

Verified via Il2CppDumper against global-metadata.dat + libil2cpp.so:
  GemStorage.get_TotalCount        RVA 0xA16E58
  RingStorage.get_TotalStarRings   RVA 0xA20588
  RingStorage.get_TotalBankedRings RVA 0xA205D8

Each getter's prologue (push {r4, lr}; ldr r4, [pc, #N]; ...) is overwritten
with: movw r0, #0xc9ff; movt r0, #0x3b9a; bx lr  (3 ARM32 instructions, 12
bytes -- loads 999999999 into r0 and returns immediately). The rest of the
original function body is left in place as unreachable dead code.

Usage: patch_il2cpp_rings.py <libil2cpp.so path> <output path>
"""
import sys
from elftools.elf.elffile import ELFFile

SRC, DST = sys.argv[1], sys.argv[2]

TARGETS = {
    'GemStorage.get_TotalCount': 0xA16E58,
    'RingStorage.get_TotalStarRings': 0xA20588,
    'RingStorage.get_TotalBankedRings': 0xA205D8,
}

PATCH = bytes.fromhex('ff090ce39a0b43e31eff2fe1')[:-1]  # movw r0,#0xc9ff; movt r0,#0x3b9a; bx lr
assert len(PATCH) == 12

f = open(SRC, 'rb')
elf = ELFFile(f)

def va_to_offset(va):
    for seg in elf.iter_segments():
        if seg['p_type'] == 'PT_LOAD':
            if seg['p_vaddr'] <= va < seg['p_vaddr'] + seg['p_filesz']:
                return va - seg['p_vaddr'] + seg['p_offset']
    return None

data = bytearray(open(SRC, 'rb').read())
for name, rva in TARGETS.items():
    off = va_to_offset(rva)
    if off is None:
        sys.exit(f"could not map RVA for {name} -- refusing to patch")
    orig = bytes(data[off:off+4])
    if orig != bytes.fromhex('10402de9'):
        sys.exit(f"{name}: unexpected original bytes {orig.hex()} (expected 10402de9 'push {{r4,lr}}') -- version mismatch, refusing to patch")
    data[off:off+len(PATCH)] = PATCH
    print(f"patched {name} @ RVA {hex(rva)} (file offset {hex(off)})")

open(DST, 'wb').write(data)
print("done, size:", len(data))
