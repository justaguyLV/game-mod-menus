#!/usr/bin/env python3
"""Patch Sonic Dash's libil2cpp.so (ARM32 native code, armeabi-v7a) so the
currency HUD and economy checks always show/use 999999999.

Two layers, both needed:
  1. The storage getters (used by shop/purchase-affordability logic):
       GemStorage.get_TotalCount()        RVA 0xA16E58
       RingStorage.get_TotalStarRings()   RVA 0xA20588
       RingStorage.get_TotalBankedRings() RVA 0xA205D8
  2. The HUD display counters (PermanentInventoryItemX.ProvideCount()),
     which read the backing field via a direct cached-instance pointer
     dereference rather than calling the property getters above -- so
     patching layer 1 alone does NOT change what's shown on screen:
       PermanentInventoryItemGems.ProvideCount()       RVA 0x8ADE24
       PermanentInventoryItemGoldRings.ProvideCount()  RVA 0x8ADE88
       PermanentInventoryItemRSR.ProvideCount()        RVA 0x8AE118

Each target's prologue is overwritten with:
    movw r0, #0xc9ff
    movt r0, #0x3b9a
    bx lr
(3 ARM32 instructions, 12 bytes -- loads 999999999 into r0 and returns
immediately; the rest of the original function body is left as dead code.)

Safety check: every target function is expected to open with an ARM
"push {..., lr}" (STMFD sp!, {...}) instruction -- encoding's last two
bytes are always 0x2d 0xe9 regardless of which registers are pushed.
If that doesn't match, the game version shifted the addresses and we
refuse to patch rather than corrupt the wrong code.

Usage: patch_il2cpp_rings.py <libil2cpp.so path> <output path>
"""
import sys
from elftools.elf.elffile import ELFFile

SRC, DST = sys.argv[1], sys.argv[2]

TARGETS = {
    'GemStorage.get_TotalCount': 0xA16E58,
    'RingStorage.get_TotalStarRings': 0xA20588,
    'RingStorage.get_TotalBankedRings': 0xA205D8,
    'PermanentInventoryItemGems.ProvideCount': 0x8ADE24,
    'PermanentInventoryItemGoldRings.ProvideCount': 0x8ADE88,
    'PermanentInventoryItemRSR.ProvideCount': 0x8AE118,
}

PATCH = bytes.fromhex('ff090ce39a0b43e31eff2fe1')  # movw r0,#0xc9ff; movt r0,#0x3b9a; bx lr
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
    if orig[2:4] != bytes.fromhex('2de9'):
        sys.exit(f"{name}: unexpected prologue {orig.hex()} (expected ARM 'push {{..,lr}}' / STMFD sp!, ending 2de9) -- version mismatch, refusing to patch")
    data[off:off+len(PATCH)] = PATCH
    print(f"patched {name} @ RVA {hex(rva)} (file offset {hex(off)}, original prologue {orig.hex()})")

open(DST, 'wb').write(data)
print("done, size:", len(data))
