#!/usr/bin/env bash
# Builds the Node Video (v9.1.0) modded .apks. arm64-v8a only, now shipped
# as a split APK (base.apk + split_config.arm64_v8a.apk) instead of the old
# single universal apk. Single dex file in base.apk -- apktool decode+rebuild
# is still safe here (nothing for it to corrupt, same reasoning as before).
set -euxo pipefail
ROOT="$PWD"
WORK="$ROOT/work"; rm -rf "$WORK"; mkdir -p "$WORK/out"

echo "### 1. Template (pinned commit)"
git clone https://github.com/LGLTeam/Android-Mod-Menu.git "$WORK/lgl"
git -C "$WORK/lgl" checkout bdc5184
cp "$ROOT/nodevideo-mod/Main.cpp" "$WORK/lgl/app/src/main/jni/Main.cpp"
python3 "$ROOT/nodevideo-mod/patch_menu.py" "$WORK/lgl/app/src/main/jni/Menu/Menu.cpp"

echo "### 2. Native lib (arm64-v8a only) with ndk-build"
NDK="${ANDROID_NDK_LATEST_HOME:-${ANDROID_NDK_HOME:-}}"
test -x "$NDK/ndk-build"
cd "$WORK/lgl/app/src/main"
"$NDK/ndk-build" NDK_PROJECT_PATH="$PWD" NDK_OUT="$WORK/obj" NDK_LIBS_OUT="$WORK/libs" \
  APP_BUILD_SCRIPT=jni/Android.mk NDK_APPLICATION_MK=jni/Application.mk "APP_ABI=arm64-v8a" -j4
ls -la "$WORK"/libs/*/
cd "$ROOT"

echo "### 3. Java menu -> dex"
ANDROID_JAR="$(ls -d "$ANDROID_HOME"/platforms/android-* | sort -V | tail -1)/android.jar"
BT="$(ls -d "$ANDROID_HOME"/build-tools/* | sort -V | tail -1)"
mkdir -p "$WORK/classes" "$WORK/dexout"
javac --release 8 -nowarn -cp "$ANDROID_JAR" -d "$WORK/classes" $(find "$WORK/lgl/app/src/main/java" -name '*.java')
"$BT/d8" --release --min-api 21 --lib "$ANDROID_JAR" --output "$WORK/dexout" $(find "$WORK/classes" -name '*.class')
ls -la "$WORK/dexout"

echo "### 4. Tools + the app, from a HARDCODED pristine source tag (split .apks now, not a single .apk)"
curl -sSL -o "$WORK/apktool.jar" https://github.com/iBotPeaches/Apktool/releases/download/v3.0.3/apktool_3.0.3.jar
curl -sSL -o "$WORK/signer.jar"  https://github.com/patrickfav/uber-apk-signer/releases/download/v1.3.0/uber-apk-signer-1.3.0.jar
TAG="GAME10"
ASSET="$(gh api "repos/$GITHUB_REPOSITORY/releases/tags/$TAG" --jq '.assets[] | select(.name | test("\\.apkm?s?$")) | .name')"
echo "source release: $TAG, asset: $ASSET"
gh release download "$TAG" -p "$ASSET" -D "$WORK" -R "$GITHUB_REPOSITORY"
mv "$WORK/$ASSET" "$WORK/app.apks"
mkdir -p "$WORK/splits"
unzip -o "$WORK/app.apks" -d "$WORK/splits"
ls -la "$WORK/splits"

echo "### 5. Decode base.apk, patch launcher activity + neutralize PairIP checkLicense (paywall screen), rebuild"
java -jar "$WORK/apktool.jar" d -f -o "$WORK/dec" "$WORK/splits/base.apk"
APP_SMALI="$WORK/dec/smali/com/unity3d/player/UnityPlayerActivity.smali"
test -f "$APP_SMALI"
python3 - "$APP_SMALI" <<'PY'
import sys
p = sys.argv[1]; s = open(p).read()
key = 'invoke-super {p0, p1}, Landroid/app/Activity;->onCreate(Landroid/os/Bundle;)V'
assert s.count(key) == 1, "onCreate anchor not found"
s = s.replace(key, key + '\n\n    invoke-static {p0}, Lcom/android/support/Main;->StartWithoutPermission(Landroid/content/Context;)V')
open(p, 'w').write(s); print("smali patched")
PY
python3 "$ROOT/nodevideo-mod/patch_pairip.py" "$WORK/dec/smali"
java -jar "$WORK/apktool.jar" b -o "$WORK/signme_base.apk" "$WORK/dec"

echo "### 6. Add menu dex to base.apk (only one existing classes.dex, classes2 is free)"
mkdir -p "$WORK/stage"
cp "$WORK/dexout/classes.dex" "$WORK/stage/classes2.dex"
( cd "$WORK/stage" && zip -q "$WORK/signme_base.apk" classes2.dex )

echo "### 7. Add the menu's native lib to the arm64 split (untouched otherwise)"
cp "$WORK/splits/split_config.arm64_v8a.apk" "$WORK/signme_split.apk"
mkdir -p "$WORK/libstage/lib/arm64-v8a"
cp "$WORK/libs/arm64-v8a/libMyLibName.so" "$WORK/libstage/lib/arm64-v8a/"
( cd "$WORK/libstage" && zip -q "$WORK/signme_split.apk" lib/arm64-v8a/libMyLibName.so )

echo "### 8. Sign both together (same key, one invocation)"
mkdir -p "$WORK/signme"
cp "$WORK/signme_base.apk" "$WORK/signme/base.apk"
cp "$WORK/signme_split.apk" "$WORK/signme/split_config.arm64_v8a.apk"
java -jar "$WORK/signer.jar" -a "$WORK/signme" --out "$WORK/signed" --allowResign
ls -la "$WORK/signed"

echo "### 9. Pack into a single .apks for one-file download"
cd "$WORK/signed"
BASE=$(ls -- *.apk | grep -i '^base')
SPLIT=$(ls -- *.apk | grep -v -i '^base')
zip -q -j "$WORK/out/NodeVideo-Mod.apks" "$BASE" "$SPLIT"
cd "$ROOT"
unzip -l "$WORK/out/NodeVideo-Mod.apks"
ls -la "$WORK/out"
