#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
MDWEB_CLI="${MDWEB_CLI:-$ROOT/../MDWeb/src/MDWeb.Cli}"
DOC_DIR="$ROOT/docs"
BUILD_DIR="$DOC_DIR/_build"

if [ ! -e "$MDWEB_CLI" ]; then
  echo "MDWeb CLI not found at: $MDWEB_CLI" >&2
  echo "Clone MDWeb as a sibling repo or set MDWEB_CLI to your MDWeb.Cli project path." >&2
  exit 1
fi

dotnet run --project "$MDWEB_CLI" -- \
  --source "$DOC_DIR/pages" \
  --output "$BUILD_DIR" \
  --theme "$DOC_DIR/theme" \
  --title "Afire Studio" \
  --description "Cross-platform C# Avalonia game editor for 2D and 3D games on the Afire engine" \
  --footer "<p>Afire Studio documentation · <a href=\"https://github.com/hoihky/afire-studio\">GitHub</a> · Generated with <a href=\"https://github.com/hoihky/MDWeb\">MDWeb</a></p>" \
  --no-fix-markdown-links

mkdir -p "$DOC_DIR/assets"
cp -R "$BUILD_DIR/assets/." "$DOC_DIR/assets/"

for html in "$BUILD_DIR"/*.html; do
  [ -f "$html" ] || continue
  cp "$html" "$DOC_DIR/"
done

echo "Built HTML pages in $DOC_DIR"
