#!/usr/bin/env bash
set -eu
cd -- "$(dirname -- "$0")"
if ! command -v mono >/dev/null 2>&1; then
 echo "Не найден Mono. Для CachyOS: sudo pacman -S mono" >&2
 exit 1
fi
if [ ! -f app/agency.sqlite ]; then echo "Нет app/agency.sqlite. Распакуйте комплект целиком." >&2; exit 1; fi
exec mono app/Agency.exe "$@"
