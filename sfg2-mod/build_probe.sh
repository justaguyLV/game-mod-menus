#!/usr/bin/env bash
# Builds SFG2 (Special Forces Group 2) with a validation probe injected:
# reads two ints at libUE4.so_base + 0x469e3f0 repeatedly and logs them, to
# confirm this static-analysis candidate is really GUObjectArray.ObjObjects
# (NumElements/MaxElements) before building any real mod menu on top of it.
set -euxo pipefail
ROOT="$PWD"
WORK="$ROOT/work"; rm -rf "$WORK"; mkdir -p "$WORK/out"

echo "### 1. Build the probe .so"
NDK="${ANDROID_NDK_LATEST_HOME:-${ANDROID_NDK_HOME:-}}"
test -x "$NDK/ndk-build"
mkdir -p "$WORK/jni"
cp "$ROOT/sfg2-mod/probe.cpp" "$WORK/jni/"
cp "$ROOT/sfg2-mod/Android.mk" "$WORK/jni/"
cp "$ROOT/sfg2-mod/Application.mk" "$WORK/jni/"
"$NDK/ndk-build" NDK_PROJECT_PATH="$WORK" NDK_OUT="$WORK/obj" NDK_LIBS_OUT="$WORK/libs" \
  APP_BUILD_SCRIPT="$WORK/jni/Android.mk" NDK_APPLICATION_MK="$WORK/jni/Application.mk" -j4
ls -la "$WORK/libs/arm64-v8a/"

echo "### 2. Tools + the game, from a hardcoded pristine source tag"
curl -sSL -o "$WORK/apktool.jar" https://github.com/iBotPeaches/Apktool/releases/download/v2.10.0/apktool_2.10.0.jar
curl -sSL -o "$WORK/signer.jar"  https://github.com/patrickfav/uber-apk-signer/releases/download/v1.3.0/uber-apk-signer-1.3.0.jar
TAG="GAME11"
ASSET="$(gh api "repos/$GITHUB_REPOSITORY/releases/tags/$TAG" --jq '.assets[] | select(.name | test("\\.apks?$")) | .name')"
gh release download "$TAG" -p "$ASSET" -D "$WORK" -R "$GITHUB_REPOSITORY"
mv "$WORK/$ASSET" "$WORK/game.apk"

echo "### 3. Decode, inject loadLibrary call into the real launcher activity, rebuild (only 5 dex, safe)"
java -jar "$WORK/apktool.jar" d -f -o "$WORK/dec" "$WORK/game.apk"
APP_SMALI="$WORK/dec/smali/com/epicgames/ue4/SplashActivity.smali"
test -f "$APP_SMALI"
python3 - "$APP_SMALI" <<'PY'
import sys
p = sys.argv[1]; s = open(p).read()
key = 'invoke-super {p0, p1}, Landroid/app/Activity;->onCreate(Landroid/os/Bundle;)V'
assert s.count(key) == 1, "onCreate anchor not found"
inject = (key + '\n\n'
          '    const-string v0, "sfg2probe"\n\n'
          '    invoke-static {v0}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V\n')
s = s.replace(key, inject, 1)
open(p, 'w').write(s)
print("smali patched")
PY
java -jar "$WORK/apktool.jar" b -o "$WORK/rebuilt.apk" "$WORK/dec"

echo "### 4. Add the probe .so, sign"
mkdir -p "$WORK/stage/lib/arm64-v8a"
cp "$WORK/libs/arm64-v8a/libsfg2probe.so" "$WORK/stage/lib/arm64-v8a/"
( cd "$WORK/stage" && zip -q "$WORK/rebuilt.apk" lib/arm64-v8a/libsfg2probe.so )
java -jar "$WORK/signer.jar" -a "$WORK/rebuilt.apk" --out "$WORK/signed" --allowResign
cp "$WORK/signed"/*.apk "$WORK/out/SFG2-Probe.apk"
ls -la "$WORK/out"
