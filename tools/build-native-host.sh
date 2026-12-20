#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
BUILD_DIR="${ROOT}/native/build"
AFIRE_ENGINE_ROOT="${AFIRE_ENGINE_ROOT:-${ROOT}/../afire}"

find_cmake() {
  if command -v cmake >/dev/null 2>&1; then
    command -v cmake
    return 0
  fi

  for candidate in \
    /opt/homebrew/bin/cmake \
    /usr/local/bin/cmake; do
    if [[ -x "${candidate}" ]]; then
      echo "${candidate}"
      return 0
    fi
  done

  return 1
}

if ! CMAKE="$(find_cmake)"; then
  cat >&2 <<'EOF'
cmake not found.

Install CMake, then re-run this script:

  macOS (Homebrew):  brew install cmake
  Ubuntu/Debian:     sudo apt install cmake
  Windows:           winget install Kitware.CMake

Or set CMAKE to the full path to your cmake binary.
EOF
  exit 1
fi

echo "Using cmake: ${CMAKE}"

"${CMAKE}" -S "${ROOT}/native" -B "${BUILD_DIR}" -DAFIRE_ENGINE_ROOT="${AFIRE_ENGINE_ROOT}"
"${CMAKE}" --build "${BUILD_DIR}"

LIB_NAME="AfireStudio.NativeHost.dylib"
if [[ "$(uname -s)" == "Linux" ]]; then
  LIB_NAME="AfireStudio.NativeHost.so"
elif [[ "$(uname -s)" == MINGW* ]] || [[ "$(uname -s)" == MSYS* ]] || [[ "$(uname -s)" == CYGWIN* ]]; then
  LIB_NAME="AfireStudio.NativeHost.dll"
fi

echo "Built: ${BUILD_DIR}/${LIB_NAME}"
