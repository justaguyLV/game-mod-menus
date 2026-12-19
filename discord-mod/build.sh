#!/usr/bin/env bash
# Discord (com.discord) Pro/Nitro color reskin: yellow/gold/royal-red instead
# of the stock blue/purple gradients. Pure resources.arsc binary patch --
# NO apktool decode/rebuild of resources at all, because a full apktool
# rebuild of this app's resources fails (private-resource-reference and
# missing-attribute errors unrelated to this change -- a known apktool/aapt2
# limitation on very large, modern, Material3-based apps). base.apk's dex
# files (only 4 of them) and everything else stay byte-for-byte original;
# only the resources.arsc entry inside it is replaced.
set -euxo pipefail
ROOT="$PWD"
WORK="$ROOT/work"; rm -rf "$WORK"; mkdir -p "$WORK/out"

echo "### 1. Tools + the app, from a hardcoded pristine source tag"
curl -sSL -o "$WORK/signer.jar" https://github.com/patrickfav/uber-apk-signer/releases/download/v1.3.0/uber-apk-signer-1.3.0.jar
pip install --break-system-packages -q androguard
TAG="GAME7"
ASSET="$(gh api "repos/$GITHUB_REPOSITORY/releases/tags/$TAG" --jq '.assets[] | select(.name | test("\\.apks?$")) | .name')"
gh release download "$TAG" -p "$ASSET" -D "$WORK" -R "$GITHUB_REPOSITORY"
mv "$WORK/$ASSET" "$WORK/game.apks"
mkdir -p "$WORK/splits"
unzip -o "$WORK/game.apks" -d "$WORK/splits"

echo "### 2. Extract resources.arsc, patch it directly, splice back into the ORIGINAL base.apk"
unzip -p "$WORK/splits/base.apk" resources.arsc > "$WORK/resources.arsc"
python3 "$ROOT/discord-mod/patch_colors_arsc.py" "$WORK/resources.arsc"
cp "$WORK/splits/base.apk" "$WORK/rebuilt_base.apk"
mkdir -p "$WORK/stage"
cp "$WORK/resources.arsc" "$WORK/stage/resources.arsc"
( cd "$WORK/stage" && zip -q -0 -X "$WORK/rebuilt_base.apk" resources.arsc )  # -0: STORE, Android requires resources.arsc uncompressed

echo "### 3. Sign base + the native/density/language splits we're shipping"
java -jar "$WORK/signer.jar" -a \
  "$WORK/rebuilt_base.apk" \
  "$WORK/splits/split_config.armeabi_v7a.apk" \
  "$WORK/splits/split_config.en.apk" \
  "$WORK/splits/split_config.xhdpi.apk" \
  --out "$WORK/signed" --allowResign
ls -la "$WORK/signed"

echo "### 4. Bundle into one .apks"
mkdir -p "$WORK/final"
cp "$WORK/signed"/*rebuilt_base*.apk    "$WORK/final/base.apk"
cp "$WORK/signed"/*armeabi_v7a*.apk     "$WORK/final/split_config.armeabi_v7a.apk"
cp "$WORK/signed"/*split_config.en*.apk "$WORK/final/split_config.en.apk"
cp "$WORK/signed"/*xhdpi*.apk           "$WORK/final/split_config.xhdpi.apk"
( cd "$WORK/final" && zip -q -0 "$WORK/out/Discord-GoldRed.apks" base.apk split_config.armeabi_v7a.apk split_config.en.apk split_config.xhdpi.apk )
ls -la "$WORK/out"
