#!/usr/bin/env bash
# After Motion Z+ (com.alightcreative.motion) Pro unlock.
# Pure dex/smali patch -- no native code, no LGL template needed:
#   classes6.dex: xi.d.Hf9() forces isFreeUser() result to false (Pro).
#   classes8.dex: PairIP's LicenseClient.checkLicense() neutralized
#                 (needed because we resign with a different key).
# Both arm64-v8a and armeabi-v7a splits ship from the same base.apk, so
# one dex patch covers both architectures.
set -euxo pipefail
ROOT="$PWD"
WORK="$ROOT/work"; rm -rf "$WORK"; mkdir -p "$WORK/out"

echo "### 1. Tools"
curl -sSL -o "$WORK/signer.jar"   https://github.com/patrickfav/uber-apk-signer/releases/download/v1.3.0/uber-apk-signer-1.3.0.jar
curl -sSL -o "$WORK/baksmali.jar" https://github.com/baksmali/smali/releases/download/3.0.10/baksmali-3.0.10-fat-release.jar
curl -sSL -o "$WORK/smali.jar"    https://github.com/baksmali/smali/releases/download/3.0.10/smali-3.0.10-fat-release.jar

echo "### 2. The game, from a HARDCODED pristine source tag (see skill: never auto-detect)"
TAG="Game5"
ASSET="$(gh api "repos/$GITHUB_REPOSITORY/releases/tags/$TAG" --jq '.assets[] | select(.name | test("\\.apkm?$")) | .name')"
gh release download "$TAG" -p "$ASSET" -D "$WORK" -R "$GITHUB_REPOSITORY"
mv "$WORK/$ASSET" "$WORK/game.apkm"
mkdir -p "$WORK/splits"
unzip -o "$WORK/game.apkm" base.apk split_config.arm64_v8a.apk split_config.armeabi_v7a.apk -d "$WORK/splits"

echo "### 3. Extract + patch classes6.dex (Pro status) and classes8.dex (PairIP license)"
mkdir -p "$WORK/dex6" "$WORK/dex8"
python3 - "$WORK/splits/base.apk" "$WORK/orig6.dex" "$WORK/orig8.dex" <<'PY'
import sys, zipfile
src, out6, out8 = sys.argv[1:4]
z = zipfile.ZipFile(src)
open(out6, 'wb').write(z.read('classes6.dex'))
open(out8, 'wb').write(z.read('classes8.dex'))
PY
java -jar "$WORK/baksmali.jar" d "$WORK/orig6.dex" -o "$WORK/dex6"
java -jar "$WORK/baksmali.jar" d "$WORK/orig8.dex" -o "$WORK/dex8"
python3 "$ROOT/aftermotion-mod/patch_prostatus.py" "$WORK/dex6"
python3 "$ROOT/aftermotion-mod/patch_license.py"    "$WORK/dex8"
java -jar "$WORK/smali.jar" a "$WORK/dex6" -o "$WORK/new6.dex" --api 29
java -jar "$WORK/smali.jar" a "$WORK/dex8" -o "$WORK/new8.dex" --api 29

echo "### 4. Splice both patched dex files back into the ORIGINAL base.apk -- nothing else touched"
cp "$WORK/splits/base.apk" "$WORK/rebuilt_base.apk"
mkdir -p "$WORK/stage"
cp "$WORK/new6.dex" "$WORK/stage/classes6.dex"
cp "$WORK/new8.dex" "$WORK/stage/classes8.dex"
( cd "$WORK/stage" && zip -q "$WORK/rebuilt_base.apk" classes6.dex classes8.dex )

echo "### 5. Sign base + both native splits with the same key"
java -jar "$WORK/signer.jar" -a "$WORK/rebuilt_base.apk" \
  "$WORK/splits/split_config.arm64_v8a.apk" \
  "$WORK/splits/split_config.armeabi_v7a.apk" \
  --out "$WORK/signed" --allowResign
ls -la "$WORK/signed"

echo "### 6. Bundle into one .apks (install with a split-APK installer, e.g. SAI)"
mkdir -p "$WORK/final"
cp "$WORK/signed"/*rebuilt_base*.apk "$WORK/final/base.apk"
cp "$WORK/signed"/*arm64_v8a*.apk    "$WORK/final/split_config.arm64_v8a.apk"
cp "$WORK/signed"/*armeabi_v7a*.apk  "$WORK/final/split_config.armeabi_v7a.apk"
( cd "$WORK/final" && zip -q -0 "$WORK/out/AfterMotion-ProUnlock.apks" base.apk split_config.arm64_v8a.apk split_config.armeabi_v7a.apk )
ls -la "$WORK/out"
