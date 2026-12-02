#!/usr/bin/env bash
# Scaffold a new day from template.cs.
# Usage: ./new-day.sh <day>    e.g. ./new-day.sh 2  ->  2026/02/02.cs + empty sample.txt and input.txt
# Only runs when the day folder doesn't exist yet, so it can never overwrite an existing input.
set -euo pipefail

if [[ $# -ne 1 || ! "$1" =~ ^[0-9]+$ ]]; then
    echo "Usage: $0 <day>" >&2
    exit 1
fi

script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
day="$(printf '%02d' "$((10#$1))")"
day_dir="$script_dir/$day"

if [[ -e "$day_dir" ]]; then
    echo "Error: $day_dir already exists; not overwriting." >&2
    exit 1
fi

mkdir "$day_dir"
cp "$script_dir/template.cs" "$day_dir/$day.cs"
touch "$day_dir/sample.txt" "$day_dir/input.txt"

echo "Created $day_dir/$day.cs, sample.txt and input.txt"
echo "Next: paste your puzzle input into $day_dir/input.txt"
echo "Run:  dotnet run ${day_dir#"$(dirname "$script_dir")/"}/$day.cs"
