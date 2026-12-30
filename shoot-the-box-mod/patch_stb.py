#!/usr/bin/env python3
"""Patch Shoot the Box's libil2cpp.so (ARM32, armeabi-v7a):

  1. Ammunition.HasAmmo() -> always true (infinite ammo, never blocked
     from firing / no reload needed). RVA 0x1087EFC. No function prologue
     (starts directly with ldrb), so its own distinct opening bytes are
     checked instead of the generic push-prologue check.

  2. get_IsUnlocked() on all 3 unlock-gated categories (weapons,
     backgrounds, target boxes), both the "Customization" (equipped
     instance) and "Data" (persisted record) side of each -> always true:
       BackgroundCustomization  0x116E4A4
       BackgroundData           0x116F44C
       BoxCustomization         0x1171014
       BoxData                  0x1171FA4
       WeaponCustomization      0x11779C4
       WeaponData               0x1178E04
     All 6 open with ARM "push {..., lr}" -> safety-checked generically.

Usage: patch_stb.py <libil2cpp.so path> <output path>
"""
import sys
from elftools.elf.elffile import ELFFile

SRC, DST = sys.argv[1], sys.argv[2]

TRUE_PATCH = bytes.fromhex('0100a0e31eff2fe1')  # mov r0,#1; bx lr

PUSH_TARGETS = {
    'BackgroundCustomization.get_IsUnlocked': 0x116E4A4,
    'BackgroundData.get_IsUnlocked': 0x116F44C,
    'BoxCustomization.get_IsUnlocked': 0x1171014,
    'BoxData.get_IsUnlocked': 0x1171FA4,
    'WeaponCustomization.get_IsUnlocked': 0x11779C4,
    'WeaponData.get_IsUnlocked': 0x1178E04,
}
HASAMMO_RVA = 0x1087EFC
HASAMMO_EXPECTED = bytes.fromhex('1420d0e5')  # ldrb r2, [r0, #0x14]

f = open(SRC, 'rb')
elf = ELFFile(f)

def va_to_offset(va):
    for seg in elf.iter_segments():
        if seg['p_type'] == 'PT_LOAD':
            if seg['p_vaddr'] <= va < seg['p_vaddr'] + seg['p_filesz']:
                return va - seg['p_vaddr'] + seg['p_offset']
    return None

data = bytearray(open(SRC, 'rb').read())

off = va_to_offset(HASAMMO_RVA)
orig = bytes(data[off:off+4])
if orig != HASAMMO_EXPECTED:
    sys.exit(f"Ammunition.HasAmmo: unexpected bytes {orig.hex()} (expected {HASAMMO_EXPECTED.hex()}) -- version mismatch, refusing to patch")
data[off:off+len(TRUE_PATCH)] = TRUE_PATCH
print(f"patched Ammunition.HasAmmo @ RVA {hex(HASAMMO_RVA)} (file offset {hex(off)})")

for name, rva in PUSH_TARGETS.items():
    off = va_to_offset(rva)
    orig = bytes(data[off:off+4])
    if orig[2:4] != bytes.fromhex('2de9'):
        sys.exit(f"{name}: unexpected prologue {orig.hex()} (expected ARM push, ending 2de9) -- version mismatch, refusing to patch")
    data[off:off+len(TRUE_PATCH)] = TRUE_PATCH
    print(f"patched {name} @ RVA {hex(rva)} (file offset {hex(off)}, original prologue {orig.hex()})")

open(DST, 'wb').write(data)
print("done, size:", len(data))
