#!/usr/bin/env bash
# Motion Ninja (com.accarunit.motionvideoeditor) Pro unlock.
# Single-dex touch only: all 13 isPro() gates live in classes3.dex.
# No apktool, no full rebuild, no new dex slot -- baksmali/smali on
# classes3.dex alone, splice back into the pristine base.apk, splits
# untouched, all three signed together with the same key.
set -euxo pipefail
ROOT="$PWD"
WORK="$ROOT/work"; rm -rf "$WORK"; mkdir -p "$WORK/signme" "$WORK/out"

echo "### 1. Tools"
curl -sSL -o "$WORK/signer.jar"   https://github.com/patrickfav/uber-apk-signer/releases/download/v1.3.0/uber-apk-signer-1.3.0.jar
curl -sSL -o "$WORK/baksmali.jar" https://github.com/baksmali/smali/releases/download/3.0.10/baksmali-3.0.10-fat-release.jar
curl -sSL -o "$WORK/smali.jar"    https://github.com/baksmali/smali/releases/download/3.0.10/smali-3.0.10-fat-release.jar

echo "### 2. The app, from a HARDCODED pristine source tag"
TAG="GAME9"
ASSET="$(gh api "repos/$GITHUB_REPOSITORY/releases/tags/$TAG" --jq '.assets[] | select(.name | test("\\.apkm?s?$")) | .name')"
gh release download "$TAG" -p "$ASSET" -D "$WORK" -R "$GITHUB_REPOSITORY"
mv "$WORK/$ASSET" "$WORK/app.apks"
mkdir -p "$WORK/splits"
unzip -o "$WORK/app.apks" -d "$WORK/splits"
ls -la "$WORK/splits"

echo "### 3. Extract classes3.dex, patch the 13 isPro() gates with baksmali/smali only"
mkdir -p "$WORK/dex3"
python3 - "$WORK/splits/base.apk" "$WORK/orig3.dex" <<'PYEOF_EXTRACT'
import sys, zipfile
src, out3 = sys.argv[1:3]
z = zipfile.ZipFile(src)
open(out3, 'wb').write(z.read('classes3.dex'))
PYEOF_EXTRACT
java -jar "$WORK/baksmali.jar" d "$WORK/orig3.dex" -o "$WORK/dex3"
python3 "$ROOT/motionninja-mod/patch_pro.py" "$WORK/dex3"
java -jar "$WORK/smali.jar" a "$WORK/dex3" -o "$WORK/new3.dex" --api 29

echo "### 4. Splice ONLY classes3.dex back into the pristine base.apk -- nothing else touched"
cp "$WORK/splits/base.apk" "$WORK/signme/base.apk"
mkdir -p "$WORK/stage"
cp "$WORK/new3.dex" "$WORK/stage/classes3.dex"
( cd "$WORK/stage" && zip -q "$WORK/signme/base.apk" classes3.dex )

echo "### 5. Every split goes in UNTOUCHED, byte for byte"
for f in "$WORK/splits"/split_config.*.apk; do
  [ -f "$f" ] && cp "$f" "$WORK/signme/$(basename "$f")"
done
ls -la "$WORK/signme"

echo "### 6. Sign everything together (same key, one invocation)"
java -jar "$WORK/signer.jar" -a "$WORK/signme" --out "$WORK/signed" --allowResign
ls -la "$WORK/signed"

echo "### 7. Pack into a single .apks for one-file download"
cd "$WORK/signed"
BASE=$(ls -- *.apk | grep -i '^base')
echo "BASE=$BASE"
OTHERS=$(ls -- *.apk | grep -v -i '^base')
zip -q -j "$WORK/out/MotionNinja-ProUnlock.apks" "$BASE" $OTHERS
cd "$ROOT"
unzip -l "$WORK/out/MotionNinja-ProUnlock.apks"
ls -la "$WORK/out"
