#!/usr/bin/env bash
# After Motion Z+ (com.alightcreative.motion) Pro unlock -- SAFE .apks build.
#
# No apktool anywhere in this pipeline. No resource rebuild. No manual
# merging of native libs. The three original split APKs (base,
# arm64-v8a, armeabi-v7a) are kept byte-for-byte untouched except for
# two patched dex files inside base.apk, done purely with baksmali/smali
# (disassemble -> edit smali text -> reassemble), which is the same
# technique PairIP's own tooling uses and does not corrupt resources.arsc,
# the manifest, zipalign, or any native library.
#
#   classes6.dex: xi.d.Hf9() forces isFreeUser() result to false (Pro).
#   classes8.dex: PairIP's LicenseClient.checkLicense() neutralized
#                 (needed because we resign with a different key).
#
# All three APKs are signed together in ONE uber-apk-signer invocation so
# they share the identical certificate (required for Android to accept
# base+split installs together), then zipped into a single .apks file
# for convenient one-file download. Install with a split installer
# (SAI / "Split APKs Installer") or `adb install-multiple`.
set -euxo pipefail
ROOT="$PWD"
WORK="$ROOT/work"; rm -rf "$WORK"; mkdir -p "$WORK/signme" "$WORK/out"

echo "### 1. Tools (baksmali/smali only -- NOT apktool)"
curl -sSL -o "$WORK/signer.jar"   https://github.com/patrickfav/uber-apk-signer/releases/download/v1.3.0/uber-apk-signer-1.3.0.jar
curl -sSL -o "$WORK/baksmali.jar" https://github.com/baksmali/smali/releases/download/3.0.10/baksmali-3.0.10-fat-release.jar
curl -sSL -o "$WORK/smali.jar"    https://github.com/baksmali/smali/releases/download/3.0.10/smali-3.0.10-fat-release.jar

echo "### 2. The game, from a HARDCODED pristine source tag"
TAG="Game5"
ASSET="$(gh api "repos/$GITHUB_REPOSITORY/releases/tags/$TAG" --jq '.assets[] | select(.name | test("\\.apkm?$")) | .name')"
gh release download "$TAG" -p "$ASSET" -D "$WORK" -R "$GITHUB_REPOSITORY"
mv "$WORK/$ASSET" "$WORK/game.apkm"
mkdir -p "$WORK/splits"
unzip -o "$WORK/game.apkm" base.apk split_config.arm64_v8a.apk split_config.armeabi_v7a.apk -d "$WORK/splits"
md5sum "$WORK/splits"/*.apk

echo "### 3. Extract + patch classes6.dex (Pro status) and classes8.dex (PairIP license) -- smali only, nothing else in base.apk is touched"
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

echo "### 4. Splice ONLY the two patched dex files back into the pristine base.apk -- same technique as step 3, pure zip entry replace, no resource/manifest/lib touching at all"
cp "$WORK/splits/base.apk" "$WORK/signme/base.apk"
mkdir -p "$WORK/stage"
cp "$WORK/new6.dex" "$WORK/stage/classes6.dex"
cp "$WORK/new8.dex" "$WORK/stage/classes8.dex"
( cd "$WORK/stage" && zip -q "$WORK/signme/base.apk" classes6.dex classes8.dex )

echo "### 5. The two split APKs go in UNTOUCHED, byte for byte -- no merging, no apktool, no edits of any kind"
cp "$WORK/splits/split_config.arm64_v8a.apk"   "$WORK/signme/split_config.arm64_v8a.apk"
cp "$WORK/splits/split_config.armeabi_v7a.apk" "$WORK/signme/split_config.armeabi_v7a.apk"

echo "### 6. Sign all three together (same key, one invocation) so Android accepts them as one install set"
java -jar "$WORK/signer.jar" -a "$WORK/signme" --out "$WORK/signed" --allowResign
ls -la "$WORK/signed"

echo "### 7. Pack into a single .apks for one-file download (install with SAI / adb install-multiple)"
cd "$WORK/signed"
BASE=$(ls -- *.apk | grep -i '^base')
ARM64=$(ls -- *.apk | grep -i 'arm64')
ARMV7=$(ls -- *.apk | grep -i 'armeabi_v7a')
echo "BASE=$BASE ARM64=$ARM64 ARMV7=$ARMV7"
zip -q -j "$WORK/out/AfterMotion-ProUnlock.apks" "$BASE" "$ARM64" "$ARMV7"
cd "$ROOT"
unzip -l "$WORK/out/AfterMotion-ProUnlock.apks"
ls -la "$WORK/out"
