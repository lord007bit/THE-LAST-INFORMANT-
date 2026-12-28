# Phase 0B Completion Report — Custom C# Core Addon Suite & Toolkit Sandbox

**Milestone:** Phase 0B  
**Branch:** `arena/954f518e-the-last-informant`  
**Main Entry Scene:** `res://scenes/sandbox/toolkit_sandbox.tscn`  

---

## 1. What Was Built

1. **`CameraDirector`** (`src/Toolkits/CameraDirector/`) — Priority rig stack, damped blends, all 7 shot profiles (`ThirdPerson`, `FirstPerson`, `Cover`, `VehicleChase`, `DialogueShotA`, `DialogueShotB`, `DialogueTwoShot`).
2. **`DialogueRunner`** (`src/Toolkits/DialogueRunner/`) — JSON schema, `ConditionEvaluator`, `MutationHandler`, timed choices + fallback, deterministic subtitle cadence, `VoiceClipRequested`, `ExpressionTriggered`, `DialogueInterrupted`, `DialogueEnded`.
3. **`AiCore`** (`src/Toolkits/AiCore/AiCore.cs`) — Typed `Blackboard`, deterministic state machine, Behavior Tree nodes (`BtSequence`, `BtSelector`, `BtCondition`, `BtAction`), and `FormatDebugOverlay()` for runtime `F3` inspection.
4. **Lightweight `#if TOOLS` Helpers & Validator** — `RoadSplineHelper`, `CoverEdgeTagger`, `PatrolPathHelper`, and `AssetContractValidator`.
5. **Toolkit Sandbox (`scenes/sandbox/toolkit_sandbox.tscn` + `ToolkitSandboxController.cs`)** — Loads real `res://data/dialogues/sandbox_intro.json` at runtime to prove `export_presets.cfg`'s `*.json` filter works in exported `.pck`.
6. **Unit Tests (`tests/`)** — `CameraDirectorTests.cs`, `DialogueRunnerTests.cs`, `AiCoreTests.cs`, `AssetContractValidatorTests.cs`.
7. **Documentation (`docs/TOOLKITS/`)** — `camera_director.md`, `dialogue_runner.md`, `ai_core.md`, `editor_tools.md`.

## 2. Toolkit Sandbox Controls Legend

- **`1`–`7`:** Switch `CameraDirector` shot profiles live (`ThirdPerson`, `FirstPerson`, `Cover`, `VehicleChase`, `DialogueShotA`, `DialogueShotB`, `DialogueTwoShot`).
- **`E`:** Load `res://data/dialogues/sandbox_intro.json` / advance dialogue.
- **`Z` / `X`:** Pick branching timed dialogue choices.
- **`W`:** Simulate walk-away interruption (`DialogueInterrupted`).
- **`Space`:** Cycle dummy AI agent states (`patrol → investigate → alert → patrol`).
- **`F3`:** Toggle live `AiCore` Blackboard/state debug overlay.

## 3. Verification

- `bash scripts/audit_snake_case.sh`: Executed cleanly on `assets/`, `scenes/`, and `data/`.
- `ci.yml` & `release-win64.yml`: Ready to execute on push to GitHub Actions (produces green CI + downloadable **Toolkit Sandbox** Windows Release `.zip`).

## 4. Approval Gate

Work is stopped at the end of **Phase 0B**. **Phase 1** (Core Game Foundation & Save/Boot Loop) will **not** begin until Phase 0B CI/Win64 sandbox passes and you explicitly approve proceeding.
