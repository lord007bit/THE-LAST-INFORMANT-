#!/usr/bin/env bash
set -euo pipefail

# Cleans regenerable caches and build outputs to keep the cloud workspace <= 16 GB.
rm -rf .godot/imported .godot/shader_cache bin obj builds exports tmp
find src tests -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} + 2>/dev/null || true

echo "Cache cleanup complete. Current workspace size:"
du -sh .
