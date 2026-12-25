#!/usr/bin/env bash
set -euo pipefail
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$SCRIPT_DIR"

if ! command -v mono >/dev/null 2>&1; then
  echo "Error: mono not found. Install Mono first (e.g. sudo apt-get install mono-complete libgdiplus)." >&2
  exit 1
fi

if [[ "${1:-}" == "--headless" ]]; then
  shift
  exec xvfb-run -a mono GastrOs.Wrapper.exe "$@"
fi

exec mono GastrOs.Wrapper.exe "$@"
