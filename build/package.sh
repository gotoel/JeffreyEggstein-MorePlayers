#!/usr/bin/env bash
# Packages a built mod into the two release zips. Used by the GitHub workflow; also works locally.
#
#   bash build/package.sh <version>
#
# Output (in dist/):
#   JeffreyEggstein-MorePlayers-v<version>.zip              everything, including BepInEx (for most people)
#   JeffreyEggstein-MorePlayers-v<version>-plugin-only.zip  just the mod (if you already have BepInEx)
#   release-notes.md                                        this version's section of CHANGELOG.md
set -euo pipefail

VERSION="${1:?usage: package.sh <version>}"
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
DLL="$ROOT/src/MorePlayers/bin/Release/EggsteinMorePlayers.dll"
DIST="$ROOT/dist"
WORK="$(mktemp -d)"

# Pinned BepInEx release, checked against a known hash.
BEPINEX_VERSION="5.4.23.3"
BEPINEX_URL="https://github.com/BepInEx/BepInEx/releases/download/v${BEPINEX_VERSION}/BepInEx_win_x64_${BEPINEX_VERSION}.zip"
BEPINEX_SHA256="41a089e5b1b1f0713b331346baf6677b1184c69eabebf51101097954e854c749"

[ -f "$DLL" ] || { echo "Build the mod first: dotnet build src/MorePlayers -c Release"; exit 1; }
rm -rf "$DIST"; mkdir -p "$DIST"

# --- Full package -------------------------------------------------------------------------------
FULL="$WORK/full"
mkdir -p "$FULL"
curl -fsSL -o "$WORK/bepinex.zip" "$BEPINEX_URL"
echo "$BEPINEX_SHA256  $WORK/bepinex.zip" | sha256sum -c -
unzip -q "$WORK/bepinex.zip" -d "$FULL"
rm -f "$FULL/changelog.txt"
find "$FULL" -name '*.xml' -delete                    # API docs, not needed to play

mkdir -p "$FULL/BepInEx/plugins/EggsteinMorePlayers" "$FULL/BepInEx/config"
cp "$DLL" "$FULL/BepInEx/plugins/EggsteinMorePlayers/"
cp "$ROOT/package/BepInEx/config/BepInEx.cfg" "$FULL/BepInEx/config/"
REPO_URL="https://github.com/${GITHUB_REPOSITORY:-OWNER/REPO}"
sed -e "s/{{VERSION}}/$VERSION/g" -e "s|{{REPO_URL}}|$REPO_URL|g" "$ROOT/package/MorePlayers-README.txt" > "$FULL/MorePlayers-README.txt"
mkdir -p "$FULL/BepInEx/plugins/EggsteinMorePlayers/licenses"
cp "$ROOT/LICENSE" "$FULL/BepInEx/plugins/EggsteinMorePlayers/licenses/MorePlayers-LICENSE.txt"
cp "$ROOT/THIRD_PARTY_NOTICES.md" "$FULL/BepInEx/plugins/EggsteinMorePlayers/licenses/"

(cd "$FULL" && zip -qr9 "$DIST/JeffreyEggstein-MorePlayers-v${VERSION}.zip" .)

# --- Plugin-only package ------------------------------------------------------------------------
SMALL="$WORK/small"
mkdir -p "$SMALL/BepInEx/plugins/EggsteinMorePlayers"
cp "$DLL" "$SMALL/BepInEx/plugins/EggsteinMorePlayers/"
cp "$ROOT/LICENSE" "$SMALL/BepInEx/plugins/EggsteinMorePlayers/MorePlayers-LICENSE.txt"
(cd "$SMALL" && zip -qr9 "$DIST/JeffreyEggstein-MorePlayers-v${VERSION}-plugin-only.zip" .)

# --- Release notes: this version's section of the changelog -------------------------------------
awk -v v="$VERSION" '
  $0 ~ "^## \\[?v?"v"\\]?" {on=1; next}
  on && /^## / {exit}
  on {print}
' "$ROOT/CHANGELOG.md" > "$DIST/release-notes.md"
cat >> "$DIST/release-notes.md" <<NOTES

---
**Which file do I download?** Most people want \`JeffreyEggstein-MorePlayers-v${VERSION}.zip\`. Only grab the \`plugin-only\` one if you already have BepInEx installed for this game.

See the [README](https://github.com/${GITHUB_REPOSITORY:-OWNER/REPO}#readme) for install steps.
NOTES

rm -rf "$WORK"
echo "Packaged:"; ls -la "$DIST"
