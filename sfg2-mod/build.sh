#!/usr/bin/env bash
# SFG2 (com.ForgeGames.SpecialForcesGroup2) -- neutralize the native-side
# runtime verification call (AndroidThunkJava_VerifyRuntime), which checks
# package name + signing cert SHA-256 + a runtime-integrity asset hash and
# would fail against any resigned build. Single-method, single-dex patch:
# classes.dex only, baksmali/smali, splice back into the pristine APK,
# nothing else touched.
set -euxo pipefail
ROOT="$PWD"
WORK="$ROOT/work"; rm -rf "$WORK"; mkdir -p "$WORK/out"

echo "### 1. Tools"
curl -sSL -o "$WORK/signer.jar"   https://github.com/patrickfav/uber-apk-signer/releases/download/v1.3.0/uber-apk-signer-1.3.0.jar
curl -sSL -o "$WORK/baksmali.jar" https://github.com/baksmali/smali/releases/download/3.0.10/baksmali-3.0.10-fat-release.jar
curl -sSL -o "$WORK/smali.jar"    https://github.com/baksmali/smali/releases/download/3.0.10/smali-3.0.10-fat-release.jar

echo "### 2. The game, from a HARDCODED pristine source tag (single universal apk, no splits)"
TAG="GAME11"
ASSET="$(gh api "repos/$GITHUB_REPOSITORY/releases/tags/$TAG" --jq '.assets[] | select(.name | test("\\.apk$")) | .name')"
gh release download "$TAG" -p "$ASSET" -D "$WORK" -R "$GITHUB_REPOSITORY"
mv "$WORK/$ASSET" "$WORK/app.apk"

echo "### 3. Extract + patch classes.dex only (VerifyRuntime lives here alone)"
mkdir -p "$WORK/dex0"
python3 - "$WORK/app.apk" "$WORK/orig0.dex" <<'PYEOF_EXTRACT'
import sys, zipfile
src, out0 = sys.argv[1:3]
z = zipfile.ZipFile(src)
open(out0, 'wb').write(z.read('classes.dex'))
PYEOF_EXTRACT
java -jar "$WORK/baksmali.jar" d "$WORK/orig0.dex" -o "$WORK/dex0"
python3 "$ROOT/sfg2-mod/patch_verifyruntime.py" "$WORK/dex0"
java -jar "$WORK/smali.jar" a "$WORK/dex0" -o "$WORK/new0.dex" --api 29

echo "### 4. Splice classes.dex back into the pristine app.apk -- nothing else touched"
cp "$WORK/app.apk" "$WORK/signme.apk"
mkdir -p "$WORK/stage"
cp "$WORK/new0.dex" "$WORK/stage/classes.dex"
( cd "$WORK/stage" && zip -q "$WORK/signme.apk" classes.dex )

echo "### 5. Sign"
java -jar "$WORK/signer.jar" -a "$WORK/signme.apk" --out "$WORK/signed" --allowResign
cp "$WORK/signed"/*.apk "$WORK/out/SFG2-mod.apk"
ls -la "$WORK/out"
