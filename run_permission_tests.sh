#!/usr/bin/env bash
set -euo pipefail
cd -- "$(dirname -- "$0")"
if [ -z "${DISPLAY:-}" ]; then echo "Запустите из графического сеанса X11/XWayland." >&2; exit 1; fi
mcs -out:tests/PermissionTests.exe -r:app/Agency.Core.dll -r:app/Agency.exe -r:app/Mono.Data.Sqlite.dll -r:System.Windows.Forms -r:System.Drawing -r:System.Data -r:System.Core tests/PermissionTests.cs
out="tests/permissions_$(date +%Y%m%d_%H%M%S)"
mkdir -p "$out"
cp database/agency_initial.sqlite "$out/test.sqlite"
MONO_PATH="$PWD/app${MONO_PATH:+:$MONO_PATH}" mono tests/PermissionTests.exe "$out/test.sqlite" | tee "$out/results.txt"
