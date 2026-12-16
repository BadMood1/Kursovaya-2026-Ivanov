#!/usr/bin/env bash
set -eu
cd -- "$(dirname -- "$0")"
command -v mcs >/dev/null || { echo "Нужен компилятор mcs (пакет mono)."; exit 1; }
mcs -target:library -out:app/Agency.Core.dll -r:System.Windows.Forms -r:System.Drawing -r:System.Data -r:System.Core -r:app/Mono.Data.Sqlite.dll -r:System.IO.Compression src/Core.cs src/Catalog.cs src/Reports.cs src/Support.cs
for mod in References Operations Reports Settings Help; do
 mcs -target:library -out:"app/Agency.$mod.dll" -r:app/Agency.Core.dll -r:System.Windows.Forms "src/Agency.$mod.cs"
done
mcs -target:winexe -platform:x64 -out:app/Agency.exe -r:app/Agency.Core.dll -r:System.Windows.Forms -r:System.Drawing -r:System.Data -r:System.Core src/Program.cs
echo "Сборка завершена. Запуск: bash run_linux.sh"
