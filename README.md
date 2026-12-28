# THE LAST INFORMANT

A grounded 3D single-player open-world crime thriller set in **Navnagar** (a Mumbai-inspired megacity), built with **Godot 4.8 (.NET 10 / pure C#)** and built-in **Jolt Physics 3D**.

> **Status:** Phase 0A — Repository, GitHub Actions CI/CD & Export Proof.  
> **License:** TBD (to be decided later).

## Repository Layout

| Path | Purpose |
| :--- | :--- |
| `src/Toolkits/` | Pure-C# game-agnostic core toolkits (Phase 0B: `CameraDirector`, `DialogueRunner`, `AiCore`) |
| `src/Game/` | Game-specific C# systems (Phases 1–9) |
| `src/Editor/` | Lightweight `#if TOOLS` editor helpers (Phase 0B) |
| `tests/` | Automated xUnit tests (runs headless in CI) |
| `scenes/` | Godot scenes (strict lowercase `snake_case`) |
| `assets/` | User-supplied 3D models, rigs, textures, audio (`docs/ASSET_CONTRACT.md`) |
| `data/` | JSON schemas for missions, dialogues, vehicles, and factions |
| `scripts/` | CI audit (`audit_snake_case.sh`) & cloud cache cleanup (`clean_caches.sh`) |
| `docs/` | Complete pre-production, architecture, story bible, and phase reports |

## Documentation Index

- [`docs/01_MASTER_BRIEF.md`](docs/01_MASTER_BRIEF.md) — Vision, pillars, scope
- [`docs/02_TECHNICAL_ARCHITECTURE.md`](docs/02_TECHNICAL_ARCHITECTURE.md) — Pure-C# architecture, streaming, interiors, road AI, dialogue, CI/CD
- [`docs/03_ASSET_INVENTORY.md`](docs/03_ASSET_INVENTORY.md) — Asset catalog & budgets
- [`docs/04_IMPLEMENTATION_PHASES.md`](docs/04_IMPLEMENTATION_PHASES.md) — 11-milestone roadmap (`0A`, `0B`, `1`–`9`)
- [`docs/05_ACCEPTANCE_CRITERIA.md`](docs/05_ACCEPTANCE_CRITERIA.md) — Measurable pass/fail gates
- [`docs/06_STORY_BIBLE.md`](docs/06_STORY_BIBLE.md) — Complete Season 1 campaign (20 missions, 4 endings)
- [`docs/ASSET_CONTRACT.md`](docs/ASSET_CONTRACT.md) — Strict naming, pivots, rigs, textures & audio rules
- [`docs/CLOUD_BUILD_AND_QA.md`](docs/CLOUD_BUILD_AND_QA.md) — Build/test commands, binary size cap, cloud cleanup
- [`docs/DOCUMENTATION_GOVERNANCE.md`](docs/DOCUMENTATION_GOVERNANCE.md) — Documentation & XML comment standard

## Quick Verification Commands

```bash
bash scripts/audit_snake_case.sh
dotnet build src/Toolkits/TheLastInformant.Toolkits.csproj -c Release -warnaserror
dotnet test tests/TheLastInformant.Tests.csproj -c Release
```
