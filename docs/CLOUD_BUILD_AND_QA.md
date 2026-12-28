# Cloud Build, CI/CD & QA Guide

This guide keeps our cloud workspace lean (`<= 16 GB`) while offloading heavy Windows exports to **GitHub Actions**.

---

## 1. Reproducible Local / Cloud Commands

```bash
# 1. Verify lowercase snake_case hygiene (strictly scoped to assets/, scenes/, data/)
bash scripts/audit_snake_case.sh

# 2. Build pure-C# Toolkits & run unit tests (warnings treated as errors)
dotnet build src/Toolkits/TheLastInformant.Toolkits.csproj -c Release -warnaserror
dotnet test tests/TheLastInformant.Tests.csproj -c Release

# 3. Clean regenerable caches to stay <= 16 GB
bash scripts/clean_caches.sh
```

---

## 2. Binary Asset Size Cap & Large Pack Strategy (Phases 7–9)

- **Hard Per-File Git Limit:** **`< 50 MB`** per binary file committed directly to Git (prevents GitHub warnings and keeps cloud clones fast and under the `16 GB` workspace cap).
- **Large Final Art / Audio Packs (Phases 7–9):**
  1. Split high-resolution texture/audio packs into compressed `.zip`/`.7z` release bundles attached to a **dedicated GitHub Release asset** (or external cloud storage / Git LFS when approved) rather than committing giant raw files to Git history.
  2. GitHub Actions `release-win64.yml` downloads the asset bundle only on the **runner**, imports textures during export, and packages `.exe` + separate `.pck` (`embed_pck=false`).
  3. Never commit `.godot/`, `bin/`, `obj/`, `builds/`, `*.zip`, or `.godot/export_credentials.cfg`.

---

## 3. GitHub Actions Workflows

- **`.github/workflows/ci.yml`** — Runs on push & PR:
  - `scripts/audit_snake_case.sh` (scoped strictly to `assets/`, `scenes/`, `data/`)
  - `dotnet build --configuration Release -warnaserror` (enforces XML docs on `src/Toolkits/`)
  - `dotnet test`
  - `godot --headless --path . --import --quit`
  - `godot --headless --path . --quit-after 3 > boot.log 2>&1` (fails explicitly on `SCRIPT ERROR`, `^ERROR:`, or `Unhandled exception`)
- **`.github/workflows/release-win64.yml`** — Runs on tag `v*` or manual `workflow_dispatch`:
  - Reclaims unused runner disk space (keeps `.NET 10` intact)
  - Installs Godot 4.8 `.NET` + export templates
  - Exports `builds/win64/the_last_informant.exe` + separate `the_last_informant.pck` (`embed_pck=false`, `*.json,*.txt,*.csv` included)
  - Uploads zipped Windows Release artifact & publishes GitHub Release on tags.
