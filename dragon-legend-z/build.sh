#!/usr/bin/env bash
# Builds the Dragon Legend Z modded APK. Runs inside GitHub Actions (ubuntu runner).
set -euxo pipefail
ROOT="$PWD"
WORK="$ROOT/work"; rm -rf "$WORK"; mkdir -p "$WORK/out"

echo "### 1. Template (pinned commit)"
git clone https://github.com/LGLTeam/Android-Mod-Menu.git "$WORK/lgl"
git -C "$WORK/lgl" checkout bdc5184
cp "$ROOT/dragon-legend-z/Main.cpp" "$WORK/lgl/app/src/main/jni/Main.cpp"
python3 "$ROOT/dragon-legend-z/patch_menu.py" "$WORK/lgl/app/src/main/jni/Menu/Menu.cpp"

echo "### 2. Native lib (arm64 + armv7) with ndk-build"
NDK="${ANDROID_NDK_LATEST_HOME:-${ANDROID_NDK_HOME:-}}"
test -x "$NDK/ndk-build"
cd "$WORK/lgl/app/src/main"
"$NDK/ndk-build" NDK_PROJECT_PATH="$PWD" NDK_OUT="$WORK/obj" NDK_LIBS_OUT="$WORK/libs" \
  APP_BUILD_SCRIPT=jni/Android.mk NDK_APPLICATION_MK=jni/Application.mk "APP_ABI=armeabi-v7a arm64-v8a" -j4
ls -la "$WORK"/libs/*/
cd "$ROOT"

echo "### 3. Java menu -> dex"
ANDROID_JAR="$(ls -d "$ANDROID_HOME"/platforms/android-* | sort -V | tail -1)/android.jar"
BT="$(ls -d "$ANDROID_HOME"/build-tools/* | sort -V | tail -1)"
mkdir -p "$WORK/classes" "$WORK/dexout"
javac --release 8 -nowarn -cp "$ANDROID_JAR" -d "$WORK/classes" $(find "$WORK/lgl/app/src/main/java" -name '*.java')
"$BT/d8" --release --min-api 21 --lib "$ANDROID_JAR" --output "$WORK/dexout" $(find "$WORK/classes" -name '*.class')
ls -la "$WORK/dexout"

echo "### 4. Tools + game APK"
curl -sSL -o "$WORK/apktool.jar" https://github.com/iBotPeaches/Apktool/releases/download/v3.0.3/apktool_3.0.3.jar
curl -sSL -o "$WORK/signer.jar"  https://github.com/patrickfav/uber-apk-signer/releases/download/v1.3.0/uber-apk-signer-1.3.0.jar
TAG="$(gh api "repos/$GITHUB_REPOSITORY/releases" --jq '[.[] | select(any(.assets[]; .name=="Dragon_Legend_Z.apk"))][0].tag_name')"
echo "game release tag: $TAG"
gh release download "$TAG" -p 'Dragon_Legend_Z.apk' -D "$WORK" -R "$GITHUB_REPOSITORY"
ls -la "$WORK"/*.apk

echo "### 5. Decode, patch launcher activity, rebuild"
java -jar "$WORK/apktool.jar" d -f -o "$WORK/dec" "$WORK/Dragon_Legend_Z.apk"
python3 - "$WORK/dec/smali/com/unity3d/player/UnityPlayerActivity.smali" <<'PY'
import sys
p = sys.argv[1]; s = open(p).read()
key = 'invoke-super {p0, p1}, Landroid/app/Activity;->onCreate(Landroid/os/Bundle;)V'
assert s.count(key) == 1, "onCreate anchor not found"
s = s.replace(key, key + '\n\n    invoke-static {p0}, Lcom/android/support/Main;->StartWithoutPermission(Landroid/content/Context;)V')
open(p, 'w').write(s); print("smali patched")
PY
java -jar "$WORK/apktool.jar" b -o "$WORK/rebuilt.apk" "$WORK/dec"

echo "### 6. Add menu dex + native lib"
STAGE="$WORK/stage"; mkdir -p "$STAGE/lib/arm64-v8a" "$STAGE/lib/armeabi-v7a"
cp "$WORK/dexout/classes.dex" "$STAGE/classes2.dex"
cp "$WORK/libs/arm64-v8a/libMyLibName.so" "$STAGE/lib/arm64-v8a/"
cp "$WORK/libs/armeabi-v7a/libMyLibName.so" "$STAGE/lib/armeabi-v7a/"
( cd "$STAGE" && zip -q -r "$WORK/rebuilt.apk" classes2.dex lib )

echo "### 7. Sign"
java -jar "$WORK/signer.jar" -a "$WORK/rebuilt.apk" --out "$WORK/signed" --allowResign
cp "$WORK"/signed/*.apk "$WORK/out/DragonLegendZ-Mod.apk"
ls -la "$WORK/out"
