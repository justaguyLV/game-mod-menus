#!/usr/bin/env bash
# Discord Nitro bypass: patch the OverridePremiumTypeStore.premiumType getter
# (a tiny, 2-instruction function, function index 26406 in this build) inside
# the Hermes JS bundle (assets/index.android.bundle) to always return 2
# (Nitro), instead of the staff-only override value. This is a local-client
# display change only -- see the caveats this skill documents about Discord's
# server being authoritative for anything that actually spends/verifies Nitro
# server-side (purchases, boosts). This affects purely client-rendered,
# locally-gated things like locked App Theme presets.
#
# IMPORTANT: assets/index.android.bundle must be STORED (uncompressed) in the
# apk, exactly like resources.arsc -- Android/Hermes memory-maps it directly.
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

echo "### 2. Extract the Hermes bundle, patch the one function, reassemble"
unzip -p "$WORK/splits/base.apk" assets/index.android.bundle > "$WORK/bundle.hbc"
cat > "$WORK/patch_premium.hasm" <<'HASM'
LoadConstUInt8 r0, 2
Ret r0
HASM
"$WORK/hermes-decomp" patch-function --function 26406 --hasm "$WORK/patch_premium.hasm" \
  -o "$WORK/bundle_patched.hbc" "$WORK/bundle.hbc"

echo "### 3. Splice the patched bundle back into the ORIGINAL base.apk, STORED (uncompressed)"
cp "$WORK/splits/base.apk" "$WORK/rebuilt_base.apk"
mkdir -p "$WORK/stage_js/assets"
cp "$WORK/bundle_patched.hbc" "$WORK/stage_js/assets/index.android.bundle"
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
( cd "$WORK/final" && zip -q -0 "$WORK/out/Discord-ThemeUnlock.apks" base.apk split_config.armeabi_v7a.apk split_config.en.apk split_config.xhdpi.apk )
ls -la "$WORK/out"
