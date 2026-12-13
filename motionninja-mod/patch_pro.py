#!/usr/bin/env python3
"""
Motion Ninja Pro unlock patch.
Forces every Config class's isPro() to unconditionally return false, so
the app's own gating code (item.isPro() && !userIsVip -> show paywall)
never triggers. All target classes live in classes3.dex only.
"""
import re
import sys

TARGETS = [
    "com/lightcone/ae/config/hypetext/HTConfigWrapper.smali",
    "com/lightcone/ae/config/shape/ShapeConfig.smali",
    "com/lightcone/ae/config/_3dmodel/_3DModelConfig.smali",
    "com/lightcone/ae/config/fx/FxPresetConfig.smali",
    "com/lightcone/ae/config/fx/FxConfig.smali",
    "com/lightcone/ae/config/transition/TransitionConfig.smali",
    "com/lightcone/ae/config/sticker/NormalStickerConfig.smali",
    "com/lightcone/ae/config/sticker/FxStickerConfig.smali",
    "com/lightcone/ae/config/blend/BlendConfig.smali",
    "com/lightcone/ae/config/typeface/TypefaceConfig.smali",
    "com/lightcone/ae/config/animation/AnimationConfig.smali",
    "com/lightcone/ae/config/filter/FilterConfig.smali",
    "mn/cutout/effect/config/AIEffectBean.smali",
]

METHOD_RE = re.compile(
    r'(\.method public isPro\(\)Z\n\s*\.registers )(\d+)\n(?:.*?\n)*?\.end method',
    re.DOTALL,
)


def patch_file(path):
    s = open(path, encoding="utf-8").read()
    m = METHOD_RE.search(s)
    if not m:
        print(f"SKIP (no match): {path}")
        return False
    regs = m.group(2)
    new_method = (
        f".method public isPro()Z\n"
        f"    .registers {regs}\n"
        f"    const/4 v0, 0x0\n"
        f"    return v0\n"
        f".end method"
    )
    s2 = s[: m.start()] + new_method + s[m.end():]
    open(path, "w", encoding="utf-8").write(s2)
    print(f"PATCHED: {path}")
    return True


def main():
    smali_dir = sys.argv[1]
    ok = 0
    for rel in TARGETS:
        full = f"{smali_dir}/{rel}"
        if patch_file(full):
            ok += 1
    print(f"\n{ok}/{len(TARGETS)} files patched")
    if ok != len(TARGETS):
        sys.exit(1)


if __name__ == "__main__":
    main()
