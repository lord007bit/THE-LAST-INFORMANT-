# Toolkit Guide: `DialogueRunner`

**Location:** `src/Toolkits/DialogueRunner/`  
**Dependencies:** Pure C# (.NET 10) + `System.Text.Json`.

## Overview
Deterministic branching dialogue runtime driven by JSON files under `data/dialogues/*.json` (included in exported `.pck` via `export_presets.cfg` `include_filter="*.json,*.txt,*.csv"`).

## Key Features
- Condition evaluation (`ConditionEvaluator`) filtering branching choices.
- State mutation callbacks (`MutationHandler`) on node enter or choice selection.
- Timed choices (`choice_timeout_sec`) with automatic fallback (`default_choice_id`).
- Subtitle cadence helper (`ComputeSubtitleDuration`, ~14 chars/sec, clamped `1.8–8.0 s`).
- Events: `ExpressionTriggered`, `VoiceClipRequested`, `DialogueInterrupted`, `DialogueEnded`.
