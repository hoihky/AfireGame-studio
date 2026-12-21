#!/usr/bin/env bash
# Fail if source/config files contain machine-specific absolute paths or common secret patterns.
# Scans tracked + untracked (non-ignored) files so new work is checked before git add.
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

if ! git rev-parse --is-inside-work-tree >/dev/null 2>&1; then
  echo "check-paths-privacy: not a git repository" >&2
  exit 1
fi

GLOB=(
  '*.cs' '*.axaml' '*.py' '*.sh' '*.json' '*.yml' '*.yaml' '*.cmake' '*.cmake.in'
  'CMakeLists.txt' 'CMakePresets.json' 'Directory.Build.props'
  '*.md' '*.html' '*.xml' '*.csproj' '*.sln' '*.props' '*.targets'
  '.vscode/*' '.run/*' '.idea/runConfigurations/*'
)

PATH_PATTERN='(/Users/|/home/[^/]+/|\\\\Users\\\\|C:\\\\Users\\\\)'
ALLOW_PATH_DOC='docs/PATHS_AND_PRIVACY.md'
ALLOW_PATH_SELF='tools/check-paths-privacy.sh'

# Literal credential-like assignments only (ignore UI fields named password / short test fixtures).
SECRET_PATTERN='(api[_-]?key\s*[:=]\s*["'\''][^"'\'']{8,}["'\'']|(password|secret|token)\s*[:=]\s*["'\''][^"'\'']{8,}["'\'']|Bearer\s+[A-Za-z0-9._-]{20,}|sk-[A-Za-z0-9]{20,})'

PATH_HITS=0
SECRET_HITS=0
COUNT=0

list_files() {
  git ls-files -- "${GLOB[@]}" 2>/dev/null || true
  git ls-files --others --exclude-standard -- "${GLOB[@]}" 2>/dev/null || true
}

while IFS= read -r f; do
  [[ -n "$f" ]] || continue
  COUNT=$((COUNT + 1))
  [[ -f "$f" ]] || continue
  if [[ "$f" == "$ALLOW_PATH_DOC" || "$f" == "$ALLOW_PATH_SELF" ]]; then
    continue
  fi
  if grep -qE "$PATH_PATTERN" "$f" 2>/dev/null; then
    echo "absolute path pattern in: $f"
    grep -nE "$PATH_PATTERN" "$f" | head -5
    PATH_HITS=1
  fi
  # Case-sensitive: avoid UI identifiers like Password = "sastrugi-password".
  if grep -qE "$SECRET_PATTERN" "$f" 2>/dev/null; then
    echo "possible secret pattern in: $f"
    grep -nE "$SECRET_PATTERN" "$f" | head -3
    SECRET_HITS=1
  fi
done < <(list_files | sort -u)

while IFS= read -r f; do
  [[ -n "$f" && -f "$f" ]] || continue
  COUNT=$((COUNT + 1))
  if strings "$f" 2>/dev/null | grep -qE "$PATH_PATTERN"; then
    echo "absolute path embedded in binary: $f"
    strings "$f" | grep -E "$PATH_PATTERN" | head -3
    PATH_HITS=1
  fi
done < <({
  git ls-files -- '*.jpg' '*.jpeg' '*.png' '*.webp' 2>/dev/null || true
  git ls-files --others --exclude-standard -- '*.jpg' '*.jpeg' '*.png' '*.webp' 2>/dev/null || true
} | sort -u)

if ((COUNT == 0)); then
  echo "check-paths-privacy: no files matched"
  exit 0
fi

if ((PATH_HITS != 0 || SECRET_HITS != 0)); then
  echo "check-paths-privacy: FAILED (use /path/to/... placeholders and env vars in committed files)" >&2
  exit 1
fi

echo "check-paths-privacy: OK ($COUNT files scanned)"
