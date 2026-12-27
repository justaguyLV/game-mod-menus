#!/usr/bin/env bash
set -euo pipefail
ROOT="$PWD"; W="$ROOT/work"; rm -rf "$W"; mkdir -p "$W/splits" "$W/signed"
gh release download GAMe19 -p '*.apks' -D "$W" -R "$GITHUB_REPOSITORY"
unzip -q "$W"/*.apks -d "$W/splits"
cd "$W"
unzip -q splits/split_config.armeabi_v7a.apk lib/armeabi-v7a/libil2cpp.so
python3 "$ROOT/shoot-mod/patch.py" lib/armeabi-v7a/libil2cpp.so
# keep the same compression mode the original entry used
M=$(python3 -c "import zipfile;print('-0' if zipfile.ZipFile('splits/split_config.armeabi_v7a.apk').getinfo('lib/armeabi-v7a/libil2cpp.so').compress_type==0 else '-9')")
zip -q $M splits/split_config.armeabi_v7a.apk lib/armeabi-v7a/libil2cpp.so
curl -sSL -o signer.jar https://github.com/patrickfav/uber-apk-signer/releases/download/v1.3.0/uber-apk-signer-1.3.0.jar
java -jar signer.jar -a splits --out signed --allowResign
( cd signed && zip -q -0 ../ShootTheBox-mod-v1.apks *.apk )
ls -lh ShootTheBox-mod-v1.apks
gh release delete GAME19-mod --yes --cleanup-tag -R "$GITHUB_REPOSITORY" || true
gh release create GAME19-mod ShootTheBox-mod-v1.apks -R "$GITHUB_REPOSITORY" --title "Shoot the Box mod v1 (32-bit)" --notes "Infinite ammo, leaderboard upload disabled. Untested on a device."
