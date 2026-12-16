#!/usr/bin/env bash
set -euo pipefail
cd -- "$(dirname -- "$0")"
mcs -out:app/Tests.exe -r:app/Agency.Core.dll -r:System.Data -r:System.Core tests/Tests.cs
out="tests/run_$(date +%Y%m%d_%H%M%S)"
mkdir -p "$out"
cp database/agency_initial.sqlite "$out/test.sqlite"
mono app/Tests.exe "$out/test.sqlite" | tee "$out/results.txt"
