#!/usr/bin/env bash
# Discord App Theme unlock v2: TWO patches to the Hermes JS bundle.
#
# 1. isNitroGatedMobileTheme() (function 34508) -> always false (not gated)
#    Makes locked App Theme presets show as unlocked/selectable in the UI.
#    (This was the v1 patch, already proven to work for the UI lock icon.)
#
# 2. isStaffEnv() (function 26629, in modules/user/UserStoreUtils.tsx)
#    -> always true. This is the REAL root cause of the "reverts when you
#    leave the screen" bug: OverridePremiumTypeStore.hasPremiumTypeOverride()
#    and updatePremiumType() both gate behind isStaffEnv(user), and
#    updatePremiumType() re-runs on every user-merge event (login, resume,
#    websocket reconnect) overwriting the local override with the real
#    (non-Nitro) premiumType whenever isStaffEnv() is false. Patching this
#    one function makes the override survive refreshes.
#
# Both are local-client-only JS bytecode patches (no server interaction
# change) -- they do not touch anything server-verified (real purchases,
# boosts, billing).
set -euxo pipefail
ROOT="$PWD"
WORK="$ROOT/work"; rm -rf "$WORK"; mkdir -p "$WORK/out"

echo "### 1. Tools + the app, from a hardcoded pristine source tag"
curl -sSL -o "$WORK/signer.jar" https://github.com/patrickfav/uber-apk-signer/releases/download/v1.3.0/uber-apk-signer-1.3.0.jar
curl -sSL -o "$WORK/hd.tar.gz" https://github.com/SymbioticSec/hermes-decomp/releases/download/v0.2.4/hermes-decomp-v0.2.4-linux-x86_64.tar.gz
tar -xzf "$WORK/hd.tar.gz" -C "$WORK"
chmod +x "$WORK/hermes-decomp"
TAG="GAME7"
ASSET="$(gh api "repos/$GITHUB_REPOSITORY/releases/tags/$TAG" --jq '.assets[] | select(.name | test("\\.apks?$")) | .name')"
gh release download "$TAG" -p "$ASSET" -D "$WORK" -R "$GITHUB_REPOSITORY"
mv "$WORK/$ASSET" "$WORK/game.apks"
mkdir -p "$WORK/splits"
unzip -o "$WORK/game.apks" -d "$WORK/splits"

echo "### 2. Extract the Hermes bundle, apply BOTH patches, reassemble"
unzip -p "$WORK/splits/base.apk" assets/index.android.bundle > "$WORK/bundle.hbc"

cat > "$WORK/patch_theme_gate.hasm" <<'HASM'
LoadConstFalse r0
Ret r0
HASM
"$WORK/hermes-decomp" patch-function --function 34508 --hasm "$WORK/patch_theme_gate.hasm" \
  -o "$WORK/bundle_patched1.hbc" "$WORK/bundle.hbc"

cat > "$WORK/patch_isstaffenv.hasm" <<'HASM'
LoadConstTrue r1
Ret r1
HASM
"$WORK/hermes-decomp" patch-function --function 26629 --hasm "$WORK/patch_isstaffenv.hasm" \
  -o "$WORK/bundle_patched2.hbc" "$WORK/bundle_patched1.hbc"

echo "### verify both patches landed"
"$WORK/hermes-decomp" decompile "$WORK/bundle_patched2.hbc" --function 34508
"$WORK/hermes-decomp" decompile "$WORK/bundle_patched2.hbc" --function 26629

echo "### 3. Splice the patched bundle back into the ORIGINAL base.apk, STORED (uncompressed)"
cp "$WORK/splits/base.apk" "$WORK/rebuilt_base.apk"
mkdir -p "$WORK/stage_js/assets"
cp "$WORK/bundle_patched2.hbc" "$WORK/stage_js/assets/index.android.bundle"
( cd "$WORK/stage_js" && zip -q -0 -X "$WORK/rebuilt_base.apk" assets/index.android.bundle )

echo "### 4. Sign base + the native/density/language splits we're shipping"
java -jar "$WORK/signer.jar" -a \
  "$WORK/rebuilt_base.apk" \
  "$WORK/splits/split_config.armeabi_v7a.apk" \
  "$WORK/splits/split_config.en.apk" \
  "$WORK/splits/split_config.xhdpi.apk" \
  --out "$WORK/signed" --allowResign
ls -la "$WORK/signed"

echo "### 5. Bundle into one .apks"
mkdir -p "$WORK/final"
cp "$WORK/signed"/*rebuilt_base*.apk    "$WORK/final/base.apk"
cp "$WORK/signed"/*armeabi_v7a*.apk     "$WORK/final/split_config.armeabi_v7a.apk"
cp "$WORK/signed"/*split_config.en*.apk "$WORK/final/split_config.en.apk"
cp "$WORK/signed"/*xhdpi*.apk           "$WORK/final/split_config.xhdpi.apk"
( cd "$WORK/final" && zip -q -0 "$WORK/out/Discord-ThemeUnlock-v2.apks" base.apk split_config.armeabi_v7a.apk split_config.en.apk split_config.xhdpi.apk )
ls -la "$WORK/out"
