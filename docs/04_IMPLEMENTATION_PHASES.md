# THE LAST INFORMANT — Implementation Phases (11 Gated Milestones)

**Protocol:** Strict phase-gated execution. **No implementation begins until the user explicitly approves `Phase 0A`.** Work stops after every single completed milestone with a formal Completion Report (`docs/reports/PHASE_XX_COMPLETION_REPORT.md`) and awaits explicit authorization before proceeding.

### Mandatory Per-Phase Deliverables (Applies to EVERY Milestone: `0A`, `0B`, `1`–`9`)
1. **Green GitHub Actions CI run** (`dotnet build -warnaserror`, unit tests, headless boot check, `snake_case` path audit, `ASSET_CONTRACT` validator).
2. **Downloadable Windows Release `.zip`** built by `.github/workflows/release-win64.yml` (`.exe` + separate `.pck`, **NO Embed PCK**).
3. **Verification telemetry & screenshots** where headless rendering permits.
4. **Formal Phase Completion Report** in `docs/reports/PHASE_XX_COMPLETION_REPORT.md` + updated `docs/SYSTEMS/` / `docs/TOOLKITS/` guides.

---

## Phase 0A — Repository, GitHub Actions CI/CD & Export Proof
- Set up multi-project C# solution (`src/Toolkits/`, `src/Game/`, `src/Editor/`, `tests/`).
- Configure `.gitignore` (excluding `.godot/`, `bin/`, `obj/`, `builds/`, `*.zip`, `.godot/export_credentials.cfg`).
- Commit `export_presets.cfg` (explicitly including `*.json,*.txt,*.csv`; `embed_pck=false`).
- Add `.github/workflows/ci.yml` and `.github/workflows/release-win64.yml`.
- Add `docs/CLOUD_BUILD_AND_QA.md` and `scripts/clean_caches.sh` keeping cloud workspace `<= 16 GB`.
- **Exit Gate:** Green CI on push/PR + downloadable Windows Release `.zip` that boots cleanly to a test window with zero errors.

## Phase 0B — Custom C# Core Addon Suite (Game-Agnostic Toolkits)
Build, document (`docs/TOOLKITS/`), and unit-test our four custom pure-C# addons in isolation **before Phase 1**:
1. **`CameraDirector`** — priority rig stack, damped blends, 1st/3rd-person, cover, chase, dialogue shot profiles.
2. **`DialogueRunner`** — JSON schema, condition/mutation hooks, timed choices, subtitle cadence, voice-clip playback, facial-expression triggers.
3. **`AiCore`** — deterministic HSM + Behavior Tree / Utility runner, typed Blackboard, runtime `F3` debug state inspector.
4. **Lightweight `#if TOOLS` EditorPlugin utilities** — `RoadSplineHelper`, `CoverEdgeTagger`, `PatrolPathHelper`, `AssetContractValidator` (no heavy GUI node editors).
- **Exit Gate:** All toolkit unit tests pass in CI + GitHub Actions builds a playable **Toolkit Sandbox** Windows Release demonstrating live camera blends, branching dialogue, and AI state transitions.

## Phase 1 — Core Game Foundation & Save/Boot Loop
- `Bootstrap`, `ServiceLocator`, `EventBus`, `GameClock`, atomic JSON `SaveManager`, input maps (KBM + Gamepad), settings skeleton (Low/Med/High), `docs/MODDING_AND_CONTENT.md`.
- **Exit Gate:** Clean boot → main menu → save/load round-trip verified in CI and Win64 release.

## Phase 2 — World Grid, District 1 Greybox & `CellStreamer`
- `8 km × 8 km` world coordinate frame; `CellStreamer` (`500 m × 500 m`, `R0`/`R1`/`R2` rings, `<= 4 ms/frame` time-slice).
- District 1 (`9` cells, `loc_01`–`loc_09`) greybox with portal sub-scene interior shells (`InteriorPortalManager`).
- Outer World custom LOD coastline/terrain mesh + `MultiMeshInstance3D` skyline silhouettes. *(Optional `Terrain3D` smoke test only if zero C#/navmesh/export issues.)*
- **Exit Gate:** Seamless traversal across all 9 cells with bounded streaming spikes and working interior portals.

## Phase 3 — Character Controller, Dual Camera Integration & Cover
- `PlayerController` (Jolt `CharacterBody3D`), walk/sprint/crouch/vault, cover-snap & peek, `IInteractable`, wrapper rig integration, `CameraDirector` live hookup.
- **Exit Gate:** Fluid 1st/3rd-person toggle (`<= 0.25 s`), reliable cover snapping, KBM + Gamepad parity.

## Phase 4 — Vehicles, Road/Traffic AI & Dynamic Monsoon Weather
- Jolt-powered `VehicleController` (7 archetypes), `RoadLaneGraph`, `IntersectionController` (lights + crosswalk yielding), obstacle avoidance, Tier 1–3 pursuit corner navigation & stuck/flipped recovery.
- `WeatherController` (clear → overcast → drizzle → storm), global wetness shader, `WeatherOcclusionVolume` (zero indoor rain/wetness), roof-raycast rain audio occlusion.
- **Exit Gate:** Measurable wet-road stopping distance increase, clean traffic/intersection behavior, zero indoor rain.

## Phase 5 — Undercover Identity, Stealth AI & Investigation Tools
- `FactionMatrix`, `SuspicionEngine`, `WitnessMemory`, `DisguiseComponent` (6 outfits), `ChopShopSystem`.
- `GuardArchetypes` (built on `AiCore`), `VisionCone`, `AcousticSensor`, `PursuitDirector`.
- `PhoneOS` (Camera evidence capture, directional Voice Recorder, Map, Reputation, Messages).
- **Exit Gate:** Disguises, plate swaps, photo evidence, and audio recording work end-to-end and persist across saves.

## Phase 6 — Tactical Combat, Dialogue Integration & Safehouse Evidence Board
- `WeaponSystem` (ballistics, recoil, reload, suppressed vs. loud acoustics), `HealthArmor`, non-lethal takedowns.
- `DialogueRunner` wired to live `FactionMatrix` / `EvidenceGraph` conditions, facial blendshape triggers, shot-reverse-shot framing, and walk-away interruption handling.
- Interactive **Safehouse Evidence Board** + 4 skill progression trees (Ghost, Silver Tongue, Analyst, Enforcer).
- **Exit Gate:** Full stealth-to-combat escalation, live dialogue mutations, and Evidence Board deductions unlock real gameplay advantages.

## Phase 7 — Mission Engine & Act I Vertical Slice (`M01`–`M04` + 2 Side Ops)
- `MissionDirector`, `ObjectiveGraph`, checkpoints, cinematic opening sequence.
- Fully playable **Act I** (`M01` Operation Monsoon → `M04` Silent Plates) + 2 Side Ops for early end-to-end pacing validation.
- **Exit Gate:** Act I vertical slice plays smoothly start-to-finish in the Win64 Release build with working checkpoints and save/reload.

## Phase 8 — Acts II–V Full Campaign (`M05`–`M20` + Remaining Side Ops + 4 Endings)
- Author, wire, and verify remaining 16 main missions (`M05`–`M20`), remaining side operations, and `EndingResolver` covering all 4 endings (*The Badge*, *Front Page*, *The New King*, *Burned*).
- **Exit Gate:** Full Season 1 campaign completable with all 4 endings deterministically reachable.

## Phase 9 — Final Asset Integration, Audio/Lighting Pass, Optimization & Release QA
- Swap greybox proxies for final user-supplied PBR assets, animations, voiceover, ambience, and music stems per `docs/ASSET_CONTRACT.md`.
- Final polish of all menus/UI, lighting/SDFGI tuning, and full performance profiling across Low (`<= 3.5 GB` VRAM), Medium, and High presets.
- **Exit Gate:** Every acceptance criterion in `docs/05_ACCEPTANCE_CRITERIA.md` passes with zero P0/P1 bugs.
