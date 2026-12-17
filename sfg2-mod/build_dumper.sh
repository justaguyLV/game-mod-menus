#!/usr/bin/env bash
# Build MobileDumper-7.so (arm64) and inject it into SpecialForcesGroup2
# (single universal APK, no splits). Only classes.dex is touched
# (baksmali/smali on that one dex only -- GameActivity lives there alone,
# confirmed by grep). Everything else, including all native libs, is
# copied through byte-for-byte except for the one new .so we add.
set -euxo pipefail
ROOT="$PWD"
WORK="$ROOT/work"; rm -rf "$WORK"; mkdir -p "$WORK/out"

echo "### 1. Build MobileDumper-7.so for arm64"
git clone --depth 1 --recurse-submodules --shallow-submodules https://github.com/MJx0/MobileDumper-7.git "$WORK/dumper"
cd "$WORK/dumper"
# getprogname() always returns "app_process64" for a zygote-forked app process
# (bionic caches __progname at exec time, before Android renames the process),
# so the auto-dump path writes to the wrong external-files dir. Hardcode the real package.
sed -i 's/getprogname()/"com.ForgeGames.SpecialForcesGroup2"/g' Dumper/main_android.cpp
grep -n "RunDump(getpid" Dumper/main_android.cpp

# UEAnalyzerKitty's generic anchor strings don't exist in this 2019-era UE 4.22.3
# build, so it can't auto-find GUObjectArray. Register a custom profile with the
# address found via static XREF-frequency analysis (see SFG2Profile.h for how).
cp "$ROOT/sfg2-mod/SFG2Profile.h" Dumper/Profile/CustomProfiles/Shared/SFG2.h
sed -i 's|#include "Profile/CustomProfiles/Shared/PUBG.h"|#include "Profile/CustomProfiles/Shared/PUBG.h"\n#include "Profile/CustomProfiles/Shared/SFG2.h"|' Dumper/main_android.cpp
sed -i 's|UECustomProfiles.push_back(std::make_shared<PUBGProfile>());|UECustomProfiles.push_back(std::make_shared<PUBGProfile>());\n\t\tUECustomProfiles.push_back(std::make_shared<SFG2Profile>());|' Dumper/main_android.cpp
grep -n "SFG2Profile" Dumper/main_android.cpp
NDK="${ANDROID_NDK_LATEST_HOME:-${ANDROID_NDK_HOME:-}}"
test -n "$NDK"
cmake -B builds/android/lib/release/arm64 -S . \
  -DCMAKE_TOOLCHAIN_FILE="$NDK/build/cmake/android.toolchain.cmake" \
  -DANDROID_ABI=arm64-v8a -DANDROID_PLATFORM=android-26 \
  -DCMAKE_BUILD_TYPE=Release -DDUMPER_TARGET=lib -G Ninja
cmake --build builds/android/lib/release/arm64 -j4
DUMPER_SO="$(find builds/android/lib/release/arm64 -name 'libMobileDumper-7.so' | head -1)"
test -f "$DUMPER_SO"
cp "$DUMPER_SO" "$WORK/libMobileDumper-7.so"
cd "$ROOT"
ls -la "$WORK/libMobileDumper-7.so"

echo "### 2. Tools"
curl -sSL -o "$WORK/signer.jar"   https://github.com/patrickfav/uber-apk-signer/releases/download/v1.3.0/uber-apk-signer-1.3.0.jar
curl -sSL -o "$WORK/baksmali.jar" https://github.com/baksmali/smali/releases/download/3.0.10/baksmali-3.0.10-fat-release.jar
curl -sSL -o "$WORK/smali.jar"    https://github.com/baksmali/smali/releases/download/3.0.10/smali-3.0.10-fat-release.jar

echo "### 3. The app, from a HARDCODED pristine source tag"
TAG="GAME11"
ASSET="$(gh api "repos/$GITHUB_REPOSITORY/releases/tags/$TAG" --jq '.assets[] | select(.name | test("\\.apkm?s?$")) | .name')"
gh release download "$TAG" -p "$ASSET" -D "$WORK" -R "$GITHUB_REPOSITORY"
mv "$WORK/$ASSET" "$WORK/app.apk"
file "$WORK/app.apk"

echo "### 4. Extract + patch classes.dex only (GameActivity lives here alone, confirmed)"
mkdir -p "$WORK/dex0"
python3 - "$WORK/app.apk" "$WORK/orig0.dex" <<'PYEOF_EXTRACT'
import sys, zipfile
src, out0 = sys.argv[1:3]
z = zipfile.ZipFile(src)
open(out0, 'wb').write(z.read('classes.dex'))
PYEOF_EXTRACT
java -jar "$WORK/baksmali.jar" d "$WORK/orig0.dex" -o "$WORK/dex0"
python3 "$ROOT/sfg2-mod/patch_inject_dumper.py" "$WORK/dex0"
java -jar "$WORK/smali.jar" a "$WORK/dex0" -o "$WORK/new0.dex" --api 29

echo "### 5. Splice classes.dex + add the new native lib -- nothing else touched"
cp "$WORK/app.apk" "$WORK/signme.apk"
mkdir -p "$WORK/stage"
cp "$WORK/new0.dex" "$WORK/stage/classes.dex"
( cd "$WORK/stage" && zip -q "$WORK/signme.apk" classes.dex )
mkdir -p "$WORK/libstage/lib/arm64-v8a"
cp "$WORK/libMobileDumper-7.so" "$WORK/libstage/lib/arm64-v8a/"
( cd "$WORK/libstage" && zip -q -0 "$WORK/signme.apk" lib/arm64-v8a/libMobileDumper-7.so )

echo "### 6. Sign"
java -jar "$WORK/signer.jar" -a "$WORK/signme.apk" --out "$WORK/signed" --allowResign
cp "$WORK/signed"/*.apk "$WORK/out/SFG2-dumper.apk"
ls -la "$WORK/out"
