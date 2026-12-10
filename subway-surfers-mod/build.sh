#!/usr/bin/env bash
# Builds the Subway Surfers modded .apks. Runs inside GitHub Actions (ubuntu runner).
# Single arch (armeabi-v7a only) and a split base+armeabi_v7a bundle, unlike Dragon Legend Z.
set -euxo pipefail
ROOT="$PWD"
WORK="$ROOT/work"; rm -rf "$WORK"; mkdir -p "$WORK/out"

echo "### 1. Template (pinned commit)"
git clone https://github.com/LGLTeam/Android-Mod-Menu.git "$WORK/lgl"
git -C "$WORK/lgl" checkout bdc5184
cp "$ROOT/subway-surfers-mod/Main.cpp" "$WORK/lgl/app/src/main/jni/Main.cpp"
python3 "$ROOT/subway-surfers-mod/patch_menu.py" "$WORK/lgl/app/src/main/jni/Menu/Menu.cpp"

echo "### 2. Native lib (armeabi-v7a only) with ndk-build"
NDK="${ANDROID_NDK_LATEST_HOME:-${ANDROID_NDK_HOME:-}}"
test -x "$NDK/ndk-build"
cd "$WORK/lgl/app/src/main"
"$NDK/ndk-build" NDK_PROJECT_PATH="$PWD" NDK_OUT="$WORK/obj" NDK_LIBS_OUT="$WORK/libs" \
  APP_BUILD_SCRIPT=jni/Android.mk NDK_APPLICATION_MK=jni/Application.mk "APP_ABI=armeabi-v7a" -j4
ls -la "$WORK"/libs/*/
cd "$ROOT"

echo "### 3. Java menu -> dex"
ANDROID_JAR="$(ls -d "$ANDROID_HOME"/platforms/android-* | sort -V | tail -1)/android.jar"
BT="$(ls -d "$ANDROID_HOME"/build-tools/* | sort -V | tail -1)"
mkdir -p "$WORK/classes" "$WORK/dexout"
javac --release 8 -nowarn -cp "$ANDROID_JAR" -d "$WORK/classes" $(find "$WORK/lgl/app/src/main/java" -name '*.java')
"$BT/d8" --release --min-api 21 --lib "$ANDROID_JAR" --output "$WORK/dexout" $(find "$WORK/classes" -name '*.class')
ls -la "$WORK/dexout"

echo "### 4. Tools + game .apks"
curl -sSL -o "$WORK/apktool.jar" https://github.com/iBotPeaches/Apktool/releases/download/v3.0.3/apktool_3.0.3.jar
curl -sSL -o "$WORK/signer.jar"  https://github.com/patrickfav/uber-apk-signer/releases/download/v1.3.0/uber-apk-signer-1.3.0.jar
TAG="$(gh api "repos/$GITHUB_REPOSITORY/releases" --jq '[.[] | select(any(.assets[]; .name | endswith(".apks")) and (.tag_name | startswith("ss-")))][0].tag_name')"
echo "game release tag: $TAG"
ASSET="$(gh api "repos/$GITHUB_REPOSITORY/releases/tags/$TAG" --jq '.assets[] | select(.name | endswith(".apks")) | .name')"
gh release download "$TAG" -p "$ASSET" -D "$WORK" -R "$GITHUB_REPOSITORY"
mv "$WORK/$ASSET" "$WORK/game.apks"
mkdir -p "$WORK/splits"
unzip -o "$WORK/game.apks" -d "$WORK/splits"
ls -la "$WORK/splits"

echo "### 5. Decode base.apk, patch launcher activity, rebuild"
java -jar "$WORK/apktool.jar" d -f -o "$WORK/dec" "$WORK/splits/base.apk"
APP_SMALI="$(find "$WORK/dec" -path '*com/unity3d/player/UnityPlayerActivity.smali' | head -1)"
test -n "$APP_SMALI"
python3 - "$APP_SMALI" <<'PY'
import sys
p = sys.argv[1]; s = open(p).read()
key = 'invoke-super {p0, p1}, Landroid/app/Activity;->onCreate(Landroid/os/Bundle;)V'
assert s.count(key) == 1, "onCreate anchor not found"
s = s.replace(key, key + '\n\n    invoke-static {p0}, Lcom/android/support/Main;->StartWithoutPermission(Landroid/content/Context;)V')
open(p, 'w').write(s); print("smali patched")
PY
java -jar "$WORK/apktool.jar" b -o "$WORK/rebuilt_base.apk" "$WORK/dec"

echo "### 6. Add menu dex to base.apk (as the NEXT free classesN.dex slot -- this app is already multidex), native lib to the armeabi-v7a split"
STAGE="$WORK/stage"; mkdir -p "$STAGE"
HIGHEST=$(unzip -l "$WORK/rebuilt_base.apk" | grep -oE 'classes[0-9]*\.dex' | grep -oE '[0-9]+' | sort -n | tail -1)
HIGHEST=${HIGHEST:-1}
NEXT=$((HIGHEST + 1))
echo "existing dex files go up to classes${HIGHEST}.dex -> using classes${NEXT}.dex for the menu"
cp "$WORK/dexout/classes.dex" "$STAGE/classes${NEXT}.dex"
( cd "$STAGE" && zip -q "$WORK/rebuilt_base.apk" "classes${NEXT}.dex" )

mkdir -p "$WORK/split_stage/lib/armeabi-v7a"
cp "$WORK/libs/armeabi-v7a/libMyLibName.so" "$WORK/split_stage/lib/armeabi-v7a/"
cp "$WORK/splits/split_config.armeabi_v7a.apk" "$WORK/rebuilt_split.apk"
( cd "$WORK/split_stage" && zip -q "$WORK/rebuilt_split.apk" lib/armeabi-v7a/libMyLibName.so )

echo "### 7. Sign both with the same key"
java -jar "$WORK/signer.jar" -a "$WORK/rebuilt_base.apk" "$WORK/rebuilt_split.apk" --out "$WORK/signed" --allowResign
ls -la "$WORK/signed"

echo "### 8. Bundle into one .apks"
mkdir -p "$WORK/final"
cp "$WORK/signed"/*rebuilt_base*.apk "$WORK/final/base.apk"
cp "$WORK/signed"/*rebuilt_split*.apk "$WORK/final/split_config.armeabi_v7a.apk"
( cd "$WORK/final" && zip -q -0 "$WORK/out/SubwaySurfers-Mod.apks" base.apk split_config.armeabi_v7a.apk )
ls -la "$WORK/out"
