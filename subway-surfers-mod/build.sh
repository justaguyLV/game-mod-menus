#!/usr/bin/env bash
# Builds the Subway Surfers modded .apks. Runs inside GitHub Actions (ubuntu runner).
# Single arch (armeabi-v7a only), split base+armeabi_v7a bundle.
#
# IMPORTANT: this app is heavy multidex (8 dex files) and a full apktool
# decode+rebuild of base.apk silently corrupts/truncates one of its secondary
# dex files (apktool's dex-recombination has known issues on large multidex
# apps). So we do SURGICAL single-dex patching instead:
#   - baksmali/smali only the ONE dex file that holds the injection point
#   - splice that single dex back into the ORIGINAL base.apk unchanged
#   - add our own menu code as a brand-new classesN.dex (no apktool rebuild)
# Every other dex file, every resource, the manifest: byte-for-byte original.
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

echo "### 4. Tools (apktool for the smali anchor; baksmali/smali for surgical single-dex patch) + the game .apks"
curl -sSL -o "$WORK/apktool.jar"  https://github.com/iBotPeaches/Apktool/releases/download/v3.0.3/apktool_3.0.3.jar
curl -sSL -o "$WORK/signer.jar"   https://github.com/patrickfav/uber-apk-signer/releases/download/v1.3.0/uber-apk-signer-1.3.0.jar
curl -sSL -o "$WORK/baksmali.jar" https://github.com/baksmali/smali/releases/download/3.0.10/baksmali-3.0.10-fat-release.jar
curl -sSL -o "$WORK/smali.jar"    https://github.com/baksmali/smali/releases/download/3.0.10/smali-3.0.10-fat-release.jar
# IMPORTANT: hardcoded to the known-pristine source release. Do NOT
# auto-detect by a tag/name pattern: this script's own OUTPUT releases
# (ss-native-mod, etc.) also match loose patterns like "ss-*" and would
# get fed back in as if they were the original game, compounding damage
# on every rebuild.
TAG="subway-original"
ASSET="$(gh api "repos/$GITHUB_REPOSITORY/releases/tags/$TAG" --jq '.assets[] | select(.name | endswith(".apks")) | .name')"
echo "game release tag: $TAG, asset: $ASSET"
gh release download "$TAG" -p "$ASSET" -D "$WORK" -R "$GITHUB_REPOSITORY"
mv "$WORK/$ASSET" "$WORK/game.apks"
mkdir -p "$WORK/splits"
unzip -o "$WORK/game.apks" -d "$WORK/splits"
ls -la "$WORK/splits"

echo "### 5. Find the one dex that defines UnityPlayerActivity (raw byte search, not apktool's folder numbering)"
mkdir -p "$WORK/origdex"
python3 - "$WORK/splits/base.apk" "$WORK/origdex" <<'PY'
import sys, zipfile
src, outdir = sys.argv[1], sys.argv[2]
z = zipfile.ZipFile(src)
for n in z.namelist():
    if n.startswith('classes') and n.endswith('.dex'):
        open(f"{outdir}/{n}", 'wb').write(z.read(n))
PY
TARGET_DEX=""
for f in "$WORK"/origdex/classes*.dex; do
  n=$(basename "$f")
  mkdir -p "$WORK/baksmali_try/$n"
  if java -jar "$WORK/baksmali.jar" d "$f" -o "$WORK/baksmali_try/$n" >/dev/null 2>&1; then
    hit=$(find "$WORK/baksmali_try/$n" -iname 'UnityPlayerActivity.smali' | head -1)
    if [ -n "$hit" ] && grep -q 'invoke-super {p0, p1}, Landroid/app/Activity;->onCreate(Landroid/os/Bundle;)V' "$hit"; then
      TARGET_DEX="$n"
      TARGET_SMALI_DIR="$WORK/baksmali_try/$n"
      TARGET_SMALI_FILE="$hit"
      break
    fi
  fi
  rm -rf "$WORK/baksmali_try/$n"
done
test -n "$TARGET_DEX"
echo "injection target: $TARGET_DEX ($TARGET_SMALI_FILE)"

echo "### 6. Patch just that one smali file, reassemble just that one dex"
python3 - "$TARGET_SMALI_FILE" <<'PY'
import sys
p = sys.argv[1]; s = open(p).read()
key = 'invoke-super {p0, p1}, Landroid/app/Activity;->onCreate(Landroid/os/Bundle;)V'
assert s.count(key) == 1, "onCreate anchor not found or not unique"
s = s.replace(key, key + '\n\n    invoke-static {p0}, Lcom/android/support/Main;->StartWithoutPermission(Landroid/content/Context;)V')
open(p, 'w').write(s); print("smali patched")
PY
java -jar "$WORK/smali.jar" a "$TARGET_SMALI_DIR" -o "$WORK/origdex/$TARGET_DEX" --api 29

echo "### 7. Assemble base.apk: original untouched zip, only $TARGET_DEX replaced, plus our new classesN.dex for the menu"
mkdir -p "$WORK/stage"
HIGHEST=$(ls "$WORK"/origdex/classes*.dex | grep -oE 'classes[0-9]*\.dex' | grep -oE '[0-9]+' | sort -n | tail -1)
HIGHEST=${HIGHEST:-1}
NEXT=$((HIGHEST + 1))
echo "original dex files go up to classes${HIGHEST}.dex -> menu becomes classes${NEXT}.dex"
cp "$WORK/dexout/classes.dex" "$WORK/stage/classes${NEXT}.dex"

cp "$WORK/splits/base.apk" "$WORK/rebuilt_base.apk"
# zip -j would drop paths; we want these at the apk root, which they already are
( cd "$WORK/origdex" && zip -q "$WORK/rebuilt_base.apk" "$TARGET_DEX" )     # replaces the existing entry
( cd "$WORK/stage"   && zip -q "$WORK/rebuilt_base.apk" "classes${NEXT}.dex" )  # brand new entry

echo "### 8. Native lib into the armeabi-v7a split (original split, untouched otherwise)"
mkdir -p "$WORK/split_stage/lib/armeabi-v7a"
cp "$WORK/libs/armeabi-v7a/libMyLibName.so" "$WORK/split_stage/lib/armeabi-v7a/"
cp "$WORK/splits/split_config.armeabi_v7a.apk" "$WORK/rebuilt_split.apk"
( cd "$WORK/split_stage" && zip -q "$WORK/rebuilt_split.apk" lib/armeabi-v7a/libMyLibName.so )

echo "### 9. Sign both with the same key"
java -jar "$WORK/signer.jar" -a "$WORK/rebuilt_base.apk" "$WORK/rebuilt_split.apk" --out "$WORK/signed" --allowResign
ls -la "$WORK/signed"

echo "### 10. Bundle into one .apks"
mkdir -p "$WORK/final"
cp "$WORK/signed"/*rebuilt_base*.apk "$WORK/final/base.apk"
cp "$WORK/signed"/*rebuilt_split*.apk "$WORK/final/split_config.armeabi_v7a.apk"
( cd "$WORK/final" && zip -q -0 "$WORK/out/SubwaySurfers-Mod.apks" base.apk split_config.armeabi_v7a.apk )
ls -la "$WORK/out"
