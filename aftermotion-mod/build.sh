#!/usr/bin/env bash
# After Motion Z+ (com.alightcreative.motion) Pro unlock.
# Pure dex/smali patch -- no native code, no LGL template needed:
#   classes6.dex: xi.d.Hf9() forces isFreeUser() result to false (Pro).
#   classes8.dex: PairIP's LicenseClient.checkLicense() neutralized
#                 (needed because we resign with a different key).
# Both arm64-v8a and armeabi-v7a native libs are merged into ONE universal
# APK (no .apks bundle, no split installer needed -- installs like any
# normal APK and works on both 32-bit and 64-bit devices).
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

echo "### 5. Merge both splits' native libs (lib/arm64-v8a + lib/armeabi-v7a) into the base APK -- one universal APK, no split installer needed"
mkdir -p "$WORK/libstage/lib"
( cd "$WORK/libstage" && unzip -o "$WORK/splits/split_config.arm64_v8a.apk"   "lib/*" -d . )
( cd "$WORK/libstage" && unzip -o "$WORK/splits/split_config.armeabi_v7a.apk" "lib/*" -d . )
ls -la "$WORK/libstage/lib"
( cd "$WORK/libstage" && zip -qr0 "$WORK/rebuilt_base.apk" lib )  # -0 = STORE, uncompressed: originals are STORED for extractNativeLibs=false mmap loading; re-deflating breaks install (res=-2)

echo "### 6. Sign the single merged APK"
java -jar "$WORK/signer.jar" -a "$WORK/rebuilt_base.apk" --out "$WORK/signed" --allowResign
ls -la "$WORK/signed"

echo "### 7. Final universal APK"
cp "$WORK/signed"/*rebuilt_base*.apk "$WORK/out/AfterMotion-ProUnlock.apk"
ls -la "$WORK/out"
