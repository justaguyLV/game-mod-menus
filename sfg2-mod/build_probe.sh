#!/usr/bin/env bash
# Builds SFG2 (Special Forces Group 2) with a validation probe injected:
# reads two ints at libUE4.so_base + 0x469e3f0 repeatedly and logs them, to
# confirm whether this static-analysis candidate is really
# GUObjectArray.ObjObjects (NumElements/MaxElements).
#
# v2: same packaging method as build_dumper.sh (baksmali/smali on classes.dex
# only, native libs copied byte-for-byte, new .so added STORED). The old
# apktool decode/rebuild recompressed lib/*.so, which the installer rejects
# when the manifest has extractNativeLibs=false.
set -euxo pipefail
ROOT="$PWD"
WORK="$ROOT/work"; rm -rf "$WORK"; mkdir -p "$WORK/out"

echo "### 1. Build the probe .so (static STL, so no libc++_shared.so is needed)"
NDK="${ANDROID_NDK_LATEST_HOME:-${ANDROID_NDK_HOME:-}}"
test -x "$NDK/ndk-build"
mkdir -p "$WORK/jni"
cp "$ROOT/sfg2-mod/probe.cpp" "$WORK/jni/"
cp "$ROOT/sfg2-mod/Android.mk" "$WORK/jni/"
cp "$ROOT/sfg2-mod/Application.mk" "$WORK/jni/"
"$NDK/ndk-build" NDK_PROJECT_PATH="$WORK" NDK_OUT="$WORK/obj" NDK_LIBS_OUT="$WORK/libs" \
  APP_BUILD_SCRIPT="$WORK/jni/Android.mk" NDK_APPLICATION_MK="$WORK/jni/Application.mk" -j4
ls -la "$WORK/libs/arm64-v8a/"
test -f "$WORK/libs/arm64-v8a/libsfg2probe.so"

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

echo "### 4. Extract + patch classes.dex only (GameActivity lives here alone)"
mkdir -p "$WORK/dex0"
python3 - "$WORK/app.apk" "$WORK/orig0.dex" <<'PYEOF_EXTRACT'
import sys, zipfile
src, out0 = sys.argv[1:3]
z = zipfile.ZipFile(src)
open(out0, 'wb').write(z.read('classes.dex'))
PYEOF_EXTRACT
java -jar "$WORK/baksmali.jar" d "$WORK/orig0.dex" -o "$WORK/dex0"
python3 "$ROOT/sfg2-mod/patch_inject_probe.py" "$WORK/dex0"
java -jar "$WORK/smali.jar" a "$WORK/dex0" -o "$WORK/new0.dex" --api 29

echo "### 5. Splice classes.dex + add the probe lib STORED -- nothing else touched"
cp "$WORK/app.apk" "$WORK/signme.apk"
mkdir -p "$WORK/stage"
cp "$WORK/new0.dex" "$WORK/stage/classes.dex"
( cd "$WORK/stage" && zip -q "$WORK/signme.apk" classes.dex )
mkdir -p "$WORK/libstage/lib/arm64-v8a"
cp "$WORK/libs/arm64-v8a/libsfg2probe.so" "$WORK/libstage/lib/arm64-v8a/"
( cd "$WORK/libstage" && zip -q -0 "$WORK/signme.apk" lib/arm64-v8a/libsfg2probe.so )

echo "### 6. Sign"
java -jar "$WORK/signer.jar" -a "$WORK/signme.apk" --out "$WORK/signed" --allowResign
cp "$WORK/signed"/*.apk "$WORK/out/SFG2-Probe.apk"
ls -la "$WORK/out"
