#!/usr/bin/env python3
"""Inject DT_NEEDED libfrida-gadget.so into libgifimage.so (Fresco GIF lib)
so the linker loads frida-gadget automatically — zero DEX changes.
Usage: patch_dt_needed.py in.so out.so"""
import sys, lief
b = lief.parse(sys.argv[1])
b.add(lief.ELF.DynamicEntryLibrary("libfrida-gadget.so"))
b.write(sys.argv[2])
needs = [e.name for e in lief.parse(sys.argv[2]).dynamic_entries
         if e.tag == lief.ELF.DynamicEntry.TAG.NEEDED]
print("patched DT_NEEDED:", needs)
