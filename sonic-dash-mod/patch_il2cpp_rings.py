#!/usr/bin/env python3
"""Patch Sonic Dash's libil2cpp.so (ARM32 native code, armeabi-v7a).

Three layers, all needed for a complete, consistent unlock:

  1. Storage getters (read by some screens, e.g. the Upgrade Sonic screen,
     which DOES show the patched value):
       GemStorage.get_TotalCount()        RVA 0xA16E58
       RingStorage.get_TotalStarRings()   RVA 0xA20588
       RingStorage.get_TotalBankedRings() RVA 0xA205D8
     Patch: movw r0,#0xc9ff; movt r0,#0x3b9a; bx lr (-> 999999999)

  2. HUD display counters (top-bar numbers) -- these read the backing
     field via a direct cached-instance pointer dereference, NOT via the
     getters above, so they need their own patch:
       PermanentInventoryItemGems.ProvideCount()       RVA 0x8ADE24
       PermanentInventoryItemGoldRings.ProvideCount()  RVA 0x8ADE88
       PermanentInventoryItemRSR.ProvideCount()        RVA 0x8AE118
     Patch: same movw/movt/bx (-> 999999999)

  3. The actual purchase/affordability GATE -- confirmed to be the real
     reason spending was still capped at the real small balance even
     with layers 1+2 patched (ContentCost.CanAffordCost() is the generic
     check every shop/upgrade purchase routes through for its currency):
       ContentCostGems.CanAffordCost()          RVA 0xB3D6EC
       ContentCostGoldRings.CanAffordCost()      RVA 0xB3DBB4
       ContentCostRedStarRings.CanAffordCost()   RVA 0xB434B4
     Patch: mov r0,#1; bx lr (-> always true, "can afford")

Safety check: every target is expected to open with an ARM "push {...,
lr}" (STMFD sp!, {...}) -- encoding's last two bytes are always 0x2d 0xe9
regardless of which registers are pushed. If that doesn't match, the
game version shifted the addresses and we refuse to patch.

Usage: patch_il2cpp_rings.py <libil2cpp.so path> <output path>
"""
import sys
from elftools.elf.elffile import ELFFile

SRC, DST = sys.argv[1], sys.argv[2]

BIG_PATCH = bytes.fromhex('ff090ce39a0b43e31eff2fe1')  # movw r0,#0xc9ff; movt r0,#0x3b9a; bx lr -> 999999999
TRUE_PATCH = bytes.fromhex('0100a0e31eff2fe1')          # mov r0,#1; bx lr -> true
assert len(BIG_PATCH) == 12
assert len(TRUE_PATCH) == 8

TARGETS = {
    'GemStorage.get_TotalCount': (0xA16E58, BIG_PATCH),
    'RingStorage.get_TotalStarRings': (0xA20588, BIG_PATCH),
    'RingStorage.get_TotalBankedRings': (0xA205D8, BIG_PATCH),
    'PermanentInventoryItemGems.ProvideCount': (0x8ADE24, BIG_PATCH),
    'PermanentInventoryItemGoldRings.ProvideCount': (0x8ADE88, BIG_PATCH),
    'PermanentInventoryItemRSR.ProvideCount': (0x8AE118, BIG_PATCH),
    'ContentCostGems.CanAffordCost': (0xB3D6EC, TRUE_PATCH),
    'ContentCostGoldRings.CanAffordCost': (0xB3DBB4, TRUE_PATCH),
    'ContentCostRedStarRings.CanAffordCost': (0xB434B4, TRUE_PATCH),
}

f = open(SRC, 'rb')
elf = ELFFile(f)

def va_to_offset(va):
    for seg in elf.iter_segments():
        if seg['p_type'] == 'PT_LOAD':
            if seg['p_vaddr'] <= va < seg['p_vaddr'] + seg['p_filesz']:
                return va - seg['p_vaddr'] + seg['p_offset']
    return None

data = bytearray(open(SRC, 'rb').read())
for name, (rva, patch) in TARGETS.items():
    off = va_to_offset(rva)
    if off is None:
        sys.exit(f"could not map RVA for {name} -- refusing to patch")
    orig = bytes(data[off:off+4])
    if orig[2:4] != bytes.fromhex('2de9'):
        sys.exit(f"{name}: unexpected prologue {orig.hex()} (expected ARM push, ending 2de9) -- version mismatch, refusing to patch")
    data[off:off+len(patch)] = patch
    print(f"patched {name} @ RVA {hex(rva)} (file offset {hex(off)}, original prologue {orig.hex()})")

open(DST, 'wb').write(data)
print("done, size:", len(data))
