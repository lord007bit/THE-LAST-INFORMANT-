# Toolkit Guide: Lightweight `#if TOOLS` Editor Helpers

**Location:** `src/Editor/EditorHelpers.cs` & `src/Toolkits/Validation/AssetContractValidator.cs`

## Helpers Included
- **`RoadSplineHelper`** — marks directed road-lane waypoints (`RoadClass`, `LaneWidthMeters`).
- **`CoverEdgeTagger`** — marks tactical cover edges (`IsLowCover`).
- **`PatrolPathHelper`** — marks patrol waypoints (`WaitSeconds`).
- **`AssetContractValidator`** — validates lowercase `snake_case` rules strictly under `assets/`, `scenes/`, and `data/`. Reusable both inside Godot editor tooling and headless CI tests.
