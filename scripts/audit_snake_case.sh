#!/usr/bin/env bash
set -euo pipefail

# Strictly scoped lowercase snake_case path audit per ASSET_CONTRACT.md.
# ONLY checks assets/, scenes/, and data/ so C# PascalCase scripts (src/, tests/)
# and standard documentation (README.md, docs/) are NEVER falsely flagged.

TARGET_DIRS=("assets" "scenes" "data")
FAILED=0

for dir in "${TARGET_DIRS[@]}"; do
    if [[ ! -d "$dir" ]]; then
        continue
    fi

    while IFS= read -r path; do
        base="$(basename "$path")"
        # Ignore .gitkeep helper files
        if [[ "$base" == ".gitkeep" ]]; then
            continue
        fi
        if [[ ! "$path" =~ ^[a-z0-9_./]+$ ]]; then
            echo "ERROR [snake_case violation]: $path"
            FAILED=1
        fi
    done < <(find "$dir" -mindepth 1 | sort)
done

if [[ "$FAILED" -ne 0 ]]; then
    echo "FAILED: One or more paths under assets/, scenes/, or data/ violate lowercase snake_case."
    exit 1
fi

echo "OK: All checked paths under assets/, scenes/, and data/ conform to lowercase snake_case."
