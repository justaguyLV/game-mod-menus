#!/usr/bin/env python3
"""
Patch After Motion signature/tamper check.

What this does:
  1. Stubs out bt.hP() — the method that casts to DeviceMismatchNoticeActivity
     and calls Db.Hm() which triggers the tamper screen. Replaced with return-void.
  2. Stubs out DeviceMismatchNoticeActivity.onCreate() logic by making the
     signature comparison always return "matched" (injects const/4 v1, 0x1
     before the areEqual check that compares against "E773DE16").

Usage: patch_signature_check.py smali_dir
"""
import sys, re, os

smali_dir = sys.argv[1]

patched = []

# ── Patch 1: bt.hP() ─────────────────────────────────────────────────────────
# This method checks q flag then casts activity to DeviceMismatchNoticeActivity
# and calls Db.Hm() — triggering the tamper screen. Replace body with return-void.
bt_path = os.path.join(smali_dir, "com/alightcreative/app/motion/activities/bt.smali")
if os.path.exists(bt_path):
    s = open(bt_path).read()
    needle = (
        ".method protected hP()V\n"
        "    .locals 2\n"
        "\n"
        "    iget-boolean v0, p0, Lcom/alightcreative/app/motion/activities/bt;->q:Z\n"
        "\n"
        "    if-nez v0, :cond_0\n"
    )
    stub = (
        ".method protected hP()V\n"
        "    .locals 0\n"
        "\n"
        "    return-void\n"
        "\n"
        "    # original code removed: tamper-check stub\n"
        "    # was: if-nez v0, :cond_0\n"
    )
    if needle in s:
        # Find the full method end
        method_start = s.index(".method protected hP()V")
        method_end = s.index(".end method\n", method_start) + len(".end method\n")
        original_method = s[method_start:method_end]
        new_method = (
            ".method protected hP()V\n"
            "    .locals 0\n"
            "\n"
            "    return-void\n"
            ".end method\n"
        )
        s2 = s.replace(original_method, new_method, 1)
        open(bt_path, "w").write(s2)
        patched.append("bt.hP() stubbed → return-void (tamper screen never shown)")
    else:
        patched.append("bt.hP(): pattern not matched, skipping")
else:
    patched.append("bt.smali not found, skipping")

# ── Patch 2: DeviceMismatchNoticeActivity signature compare ──────────────────
# The activity compares reversed SHA1 hex against "E773DE16".
# We inject `const/4 v1, 0x1` right before the areEqual call so the
# comparison always returns true (= signatures match = no tamper warning).
dma_path = os.path.join(smali_dir,
    "com/alightcreative/app/motion/activities/DeviceMismatchNoticeActivity.smali")
if os.path.exists(dma_path):
    s = open(dma_path).read()
    # The comparison block:
    # const-string v4, "E773DE16"
    # invoke-static {v1, v4}, Lkotlin/jvm/internal/Intrinsics;->areEqual(...)Z
    # move-result v1
    # if-eqz v1, :cond_4
    needle2 = (
        '    const-string v4, "E773DE16"\n'
        "\n"
        "    invoke-static {v1, v4}, Lkotlin/jvm/internal/Intrinsics;"
        "->areEqual(Ljava/lang/Object;Ljava/lang/Object;)Z\n"
        "\n"
        "    move-result v1\n"
        "\n"
        "    if-eqz v1, :cond_4\n"
    )
    inject2 = (
        '    const-string v4, "E773DE16"\n'
        "\n"
        "    # patched: force signature match → skip tamper warning\n"
        "    const/4 v1, 0x1\n"
        "\n"
        "    invoke-static {v1, v4}, Lkotlin/jvm/internal/Intrinsics;"
        "->areEqual(Ljava/lang/Object;Ljava/lang/Object;)Z\n"
        "\n"
        "    move-result v1\n"
        "\n"
        "    if-eqz v1, :cond_4\n"
    )
    if needle2 in s:
        s2 = s.replace(needle2, inject2, 1)
        open(dma_path, "w").write(s2)
        patched.append('DeviceMismatchNoticeActivity: signature compare always returns matched')
    else:
        # Fallback: find and nop the entire method body of the check
        # by looking for "TAMPERING DETECTED" string usage and bypassing
        needle3 = '    const-string v2, "TAMPERING DETECTED"\n'
        if needle3 in s:
            # Find the if-eqz that guards "TAMPERING DETECTED" and flip it
            s2 = s.replace(
                "    if-eqz v1, :cond_9\n",
                "    # patched: skip tamper block\n    goto :cond_9\n",
                1
            )
            if s2 != s:
                open(dma_path, "w").write(s2)
                patched.append('DeviceMismatchNoticeActivity: tamper block bypassed (goto)')
            else:
                patched.append('DeviceMismatchNoticeActivity: could not patch (fallback also failed)')
        else:
            patched.append('DeviceMismatchNoticeActivity: patterns not found, skipping')
else:
    patched.append("DeviceMismatchNoticeActivity.smali not found, skipping")

for msg in patched:
    print(msg)
