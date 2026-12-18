#!/usr/bin/env bash
# Discord (com.discord) Pro/Nitro color reskin: yellow/gold/royal-red instead
# of the stock blue/purple gradients. Resource-only change (colors.xml),
# base.apk has only 4 dex files so a full apktool decode+rebuild is safe
# here (no multidex corruption risk -- see skill's lesson on that).
set -euxo pipefail
ROOT="$PWD"
WORK="$ROOT/work"; rm -rf "$WORK"; mkdir -p "$WORK/out"

echo "### 1. Tools + the app, from a hardcoded pristine source tag"
curl -sSL -o "$WORK/apktool.jar" https://github.com/iBotPeaches/Apktool/releases/download/v3.0.3/apktool_3.0.3.jar
curl -sSL -o "$WORK/signer.jar"  https://github.com/patrickfav/uber-apk-signer/releases/download/v1.3.0/uber-apk-signer-1.3.0.jar
TAG="GAME7"
ASSET="$(gh api "repos/$GITHUB_REPOSITORY/releases/tags/$TAG" --jq '.assets[] | select(.name | test("\\.apks?$")) | .name')"
gh release download "$TAG" -p "$ASSET" -D "$WORK" -R "$GITHUB_REPOSITORY"
mv "$WORK/$ASSET" "$WORK/game.apks"
mkdir -p "$WORK/splits"
unzip -o "$WORK/game.apks" -d "$WORK/splits"

echo "### 2. Decode base.apk, patch colors.xml, rebuild (safe: only 4 dex files)"
java -jar "$WORK/apktool.jar" d -f -o "$WORK/dec" "$WORK/splits/base.apk"
python3 "$ROOT/discord-mod/patch_colors.py" "$WORK/dec/res/values/colors.xml"
java -jar "$WORK/apktool.jar" b -o "$WORK/rebuilt_base.apk" "$WORK/dec"

echo "### 3. Sign base + both native splits with the same key"
java -jar "$WORK/signer.jar" -a \
  "$WORK/rebuilt_base.apk" \
  "$WORK/splits/split_config.armeabi_v7a.apk" \
  "$WORK/splits/split_config.en.apk" \
  "$WORK/splits/split_config.xhdpi.apk" \
  --out "$WORK/signed" --allowResign
ls -la "$WORK/signed"

echo "### 4. Bundle into one .apks"
mkdir -p "$WORK/final"
cp "$WORK/signed"/*rebuilt_base*.apk   "$WORK/final/base.apk"
cp "$WORK/signed"/*armeabi_v7a*.apk    "$WORK/final/split_config.armeabi_v7a.apk"
cp "$WORK/signed"/*split_config.en*.apk "$WORK/final/split_config.en.apk"
cp "$WORK/signed"/*xhdpi*.apk          "$WORK/final/split_config.xhdpi.apk"
( cd "$WORK/final" && zip -q -0 "$WORK/out/Discord-GoldRed.apks" base.apk split_config.armeabi_v7a.apk split_config.en.apk split_config.xhdpi.apk )
ls -la "$WORK/out"
