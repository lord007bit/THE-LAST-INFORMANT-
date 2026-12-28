# THE LAST INFORMANT — Technical Architecture

**Version:** 2.0 (Revised Pre-Production Lock)  
**Engine:** Godot 4.8 (.NET / Mono Edition)  
**Runtime:** .NET 10.0 · **Pure C# (13/14)**  
**Native Extensions:** Godot 4.8 built-in **Jolt Physics 3D** only. No fragile third-party GDScript addon stack (`Phantom Camera`, `Dialogue Manager`, `Sky3D` replaced by custom pure-C# toolkits). Outer World defaults to custom LOD terrain/coastline mesh + `MultiMeshInstance3D` skyline (`Terrain3D` optional *only* if a Phase 0A/0B smoke test proves zero C#, navmesh, or export issues).  
**Zero-AI Runtime Rule:** 100% deterministic offline execution; zero runtime AI APIs or neural dependencies.  
**Renderer:** Forward+ (Vulkan), scalable Low (GTX 1060 / 4 GB VRAM `<= 3.5 GB` target) → High-End desktop GPU.

---

## 1. Multi-Project C# Solution Layout

```text
THE-LAST-INFORMANT-/
├── .github/workflows/
│   ├── ci.yml                         # Push/PR: dotnet build, tests, headless boot, snake_case & contract audit
│   └── release-win64.yml              # Tag/Dispatch: Godot 4.8 .NET + templates → Win64 Release .zip
├── .gitignore                         # Excludes .godot/, build outputs, caches, .godot/export_credentials.cfg
├── export_presets.cfg                 # Committed! Includes *.json,*.txt,*.csv; NO Embed PCK
├── project.godot
├── TheLastInformant.sln
├── src/
│   ├── Toolkits/                      # Phase 0B — Game-agnostic pure C# core addons
│   │   ├── CameraDirector/            # Priority rig stack, damped blends, shot profiles
│   │   ├── DialogueRunner/            # JSON schema, conditions/mutations, timed choices, voice/expression tags
│   │   └── AiCore/                    # Deterministic HSM + BT/Utility runner, typed Blackboard, F3 inspector
│   ├── Editor/                        # Lightweight #if TOOLS EditorPlugin helpers (NO heavy GUI node editors)
│   │   ├── RoadSplineHelper.cs        # Directed road-lane authoring helper
│   │   ├── CoverEdgeTagger.cs         # Low/high cover edge tagging helper
│   │   ├── PatrolPathHelper.cs        # Waypoint patrol path helper
│   │   └── AssetContractValidator.cs  # Enforces lowercase snake_case, pivots, naming, and folder rules
│   └── Game/                          # Phases 1–9 — Domain game systems
│       ├── Core/                      # Bootstrap, ServiceLocator, EventBus, GameClock, SaveManager
│       ├── World/                     # CellStreamer (Ph2), InteriorPortalManager, WeatherController (Ph4)
│       ├── Road/                      # RoadLaneGraph, IntersectionController, TrafficSpawner, PursuitNav (Ph4)
│       ├── Player/                    # PlayerController, CoverSystem, DisguiseComponent (Ph3/5)
│       ├── Identity/                  # FactionMatrix, SuspicionEngine, WitnessMemory (Ph5)
│       ├── AI/                        # GuardArchetypes, VisionCone, AcousticSensor, PursuitDirector (Ph5)
│       ├── Investigation/             # PhotoEvidenceSystem, AudioRecorder, EvidenceBoardGraph (Ph5/6)
│       ├── Combat/                    # WeaponSystem, Ballistics, HealthArmor, TakedownController (Ph6)
│       ├── Vehicles/                  # VehicleController (Jolt 4-wheel), VehicleProfile, ChopShopSystem (Ph4/5)
│       ├── Missions/                  # MissionDirector, ObjectiveGraph, CheckpointManager, EndingResolver (Ph7/8)
│       └── UI/                        # PhoneOS, HudController, MapView, EvidenceBoardUI, DialogueUI, Menus
├── tests/                             # xUnit + GdUnit4 automated tests (Toolkits + Game systems)
├── data/                              # JSON schemas (missions, dialogues, vehicles, factions, items)
├── scenes/
│   ├── wrappers/                      # Proxy-to-final asset wrappers (zero C# rewrites on swap)
│   ├── world/district_01/             # 9 streamed cells (500 m × 500 m each)
│   ├── world/outer_world/             # Custom LOD coastline/terrain + MultiMesh skyline
│   └── interiors/                     # Sub-scene streamed interiors (Police HQ, Club Velvet, Tower, Safehouses)
├── assets/                            # Strict lowercase snake_case per docs/ASSET_CONTRACT.md
└── docs/                              # Full governance, toolkits, systems, reports
```

---

## 2. Phase-Scoped System Discipline

No world-coupled systems are built prematurely in isolation:
- **Phase 0B:** Game-agnostic toolkits (`CameraDirector`, `DialogueRunner`, `AiCore`, `#if TOOLS` helpers).
- **Phase 1:** Core boot, `SaveManager`, `GameClock`, `EventBus`, settings skeleton.
- **Phase 2:** `CellStreamer` + District 1 greybox + Outer World LOD mesh.
- **Phase 4:** `VehicleController`, `RoadLaneGraph`, `TrafficSpawner`, `WeatherController`.
- **Phase 5:** `FactionMatrix`, `SuspicionEngine`, `WitnessMemory`, stealth/pursuit AI, investigation tools.

---

## 3. Open-World Streaming Architecture (`CellStreamer`)

- **Grid:** `500 m × 500 m` cells indexed by `(cx, cz)` over an `8 km × 8 km` coordinate frame.
- **District 1 Core:** `3 × 3` grid (`9` high-density cells = `1.5 km × 1.5 km`).
- **Outer World Shell:** Custom multi-LOD coastline/terrain mesh + `MultiMeshInstance3D` skyline silhouettes + highway loops.
- **Rings:** `R0` (`0–350 m` full sim/physics/AI), `R1` (`350–750 m` LOD1/2 static colliders), `R2` (`750 m–4 km` HLOD proxy, zero physics).
- **Async Budget:** `ResourceLoader.LoadThreadedRequest()` with time-sliced instantiation capped at **`<= 4 ms/frame`**. Floating-origin shift triggered beyond `±8 km` in future expansions.

---

## 4. Deep Specifications for the 3 Critical Open-World Systems

### 4.1 Interior Architecture, Streaming & Lighting
- **Strategy:** Major interiors (`Central Police HQ`, `Club Velvet`, `Vardhan Tower P1–P3 Garage`, `Safehouses A–C`) use **Portal-Triggered Sub-Scene Streaming** (`InteriorPortalManager`).
  - Exterior shell doors/lobbies remain visible inside the city cell.
  - Entering an `InteriorPortalVolume` (threshold zone) smoothly streams/activates the detailed interior sub-scene (`scenes/interiors/loc_*.tscn`) and occludes unreferenced exterior far props via `VisibilityRange` / `OccluderInstance3D`.
  - Small street-level rooms (tea stalls, kiosks, tiny security booths) remain **seamless single-shell** geometry with no sub-scene load.
- **Blocking Exterior Sunlight & SDFGI Leaks:**
  - Each major interior shell is wrapped in a double-sided matte-black **light-blocker hull** (`cast_shadow = DoubleSided`, `layers` masked away from camera) plus `OccluderInstance3D` box occluders.
  - On entering an interior, `InteriorLightingVolume` smoothly crossfades (`0.35 s`) local `ReflectionProbe` / `VoxelGI` / baked `LightmapGI` exposure, suppresses exterior `DirectionalLight3D` cascade bleed via interior shadow-box envelope, and switches `Environment` fog density.
- **Rain & Puddle Occlusion Volumes (Zero Indoor Rain/Wetness):**
  - Every roofed exterior awning and every interior carries an `Area3D` tagged **`WeatherOcclusionVolume`** storing `RoofMaterial` (`Tin`, `Concrete`, `Glass`, `InteriorDry`).
  - Rain GPU particles check an inverted depth/AABB occlusion box (`shader uniform occlusion_bounds[8]`) and cull streaks + ground splash rings inside any covered volume.
  - Floors inside `InteriorDry` volumes use `wetness_scale = 0.0` (instance shader parameter), guaranteeing **zero wet indoor floors or indoor ripples** even during a max monsoon storm.
  - Failure fallback: if an NPC/camera briefly clips an edge, upward raycast (`12 m`) overrides audio & screen-rain drops immediately within `0.15 s`.

### 4.2 Road Network, Traffic AI & Pursuit Navigation
- **Directed Road-Lane Spline Graph (`RoadLaneGraph`):**
  - Authored via lightweight `#if TOOLS` `RoadSplineHelper` and serialized to `data/road_graph_d1.json`.
  - Structure: `LaneNode` (`Id`, `Position`, `SpeedLimit`, `RoadClass`: `Highway | Arterial | Dock | ChawlNarrow`, `MaxVehicleWidth`) and directed `LaneEdge` (`FromId`, `ToId`, `CubicBezierPoints`, `LaneWidth`, `TurnTag`: `Straight | Left | Right | UTurn`).
  - **Chawl & Dockland Filtering:** Edges tagged `ChawlNarrow` reject `HeavySUV` / `DeliveryVan` widths automatically, letting auto-rickshaws and hatchbacks take shortcuts while larger vehicles route around.
- **Intersection Right-of-Way & Traffic Lights (`IntersectionController`):**
  - Deterministic finite state machine per intersection (`NorthSouthGreen → NorthSouthYellow → AllRed → EastWestGreen → EastWestYellow → AllRed`).
  - **Pedestrian Crosswalk Yielding:** Crosswalk `Area3D` registers crossing pedestrians; turning vehicles yield before entering the conflict zone (`yield_priority: Pedestrian > EmergencySiren > StraightThrough > Turning`).
- **Dynamic Obstacle Avoidance:**
  - Each AI vehicle runs a 3-ray forward whisker array + bumper `ShapeCast3D` (checking stopped cars, barricades, player, props).
  - Soft slow-down → lane-offset nudge → full stop → horn honk timer.
- **Pursuit Navigation (Tiers 1–3) & Stuck/Flipped Recovery:**
  - Pursuit vehicles query shortest weighted A* path over `RoadLaneGraph` toward player's predicted `LaneNode`, switching to off-graph direct steering only in open yards/piers with LOS.
  - **Stuck / Wedged / Flipped Recovery:** Each vehicle tracks `StuckTimer` (speed `< 1.2 m/s` while throttle `> 0.5` for `> 2.5 s`) and `TiltAngle` (`dot(up, Vector3.Up) < 0.35` for `> 2.0 s`):
    1. Attempt `ReverseSteer` maneuver (`1.8 s`) with opposite steering angle.
    2. If still wedged or flipped **off-camera** (`!IsInPlayerFrustum`), snap upright to the nearest clear `LaneNode` behind the player.
    3. If flipped **in view**, disable chase AI cleanly (wrecked state) and hand pursuit slot to the next spawned interceptor.

### 4.3 Dialogue Presentation, Pacing & Facial Animation
- **Data-Driven JSON Schema (`DialogueRunner`):**
  - Each line node specifies: `id`, `speaker_id`, `text`, `voice_clip` (optional `vo_*.ogg`), `duration_sec` (fallback timed cadence computed at `~14 chars/sec`, clamped `1.8–8.0 s` if no voice clip), `expression_tag` (`expr_tense`, `expr_angry`, etc.), `camera_shot` (`over_shoulder_a`, `closeup_b`, `two_shot`), `condition`, `mutation`, and optional `choices[]` with `timeout_sec` + `default_choice_id`.
- **Deterministic Subtitle & Voice Pipeline:**
  - If `voice_clip` exists, playback length governs line completion (+ `0.25 s` breathing gap).
  - If `voice_clip` is missing (proxy stage), deterministic word-count timer drives subtitle cadence smoothly with optional procedural typewriter beep.
- **Facial Expression & Lip-Sync Triggers:**
  - `DialogueRunner` emits `ExpressionTriggered(speakerId, expressionKey, blendTime)` directly to `CharacterVisualRig`, smoothly tweening matching `MeshInstance3D` blendshapes (`expr_*`, `blink_l/r`).
  - Simple deterministic viseme cycle (`viseme_aa`/`ee`/`oo`/`m`) runs while `voice_clip` is actively playing (zero neural/AI lip-sync).
- **Camera Framing & Shot-Reverse-Shot:**
  - `CameraDirector` swaps between `DialogueShotA`, `DialogueShotB`, and `DialogueTwoShot` profiles with damped `0.35 s` blends; auto-checks wall clearance via raycast and falls back to slightly wider focal length inside tight chawl alleys.
- **Player Interruption & Walk-Away Handling:**
  - Moving `> 6.0 m` away, drawing a weapon, or taking damage emits `DialogueInterrupted(reason)`.
  - Graceful cleanup restores gameplay camera, records `Interrupted` flag in `WitnessMemory` (NPC may comment on it or raise suspicion), and prevents locked controls or stuck UI overlays.

---

## 5. Cloud Workspace Budget (`<= 16 GB`) & GitHub Actions CI/CD

### 5.1 Cloud Workspace Discipline
- Cloud workspace holds **source code, `docs/`, tests, lightweight proxies, and Godot headless/CLI tools only** — keeping total disk footprint **`<= 16 GB`**.
- Heavy multi-platform export templates and packaged Windows Release builds run **exclusively on GitHub Actions runners**, never in the cloud workspace.
- Cleanup routine (`scripts/clean_caches.sh`) purges `.godot/imported/` temp artifacts, `bin/`/`obj/` intermediates, and logs when disk pressure rises.
- `.gitignore` strictly excludes: `.godot/`, `bin/`, `obj/`, `builds/`, `exports/`, `*.zip`, `.godot/export_credentials.cfg`.

### 5.2 GitHub Actions Workflows
1. **`.github/workflows/ci.yml` (runs on every push & PR):**
   - `dotnet restore` & `dotnet build --configuration Release -warnaserror` (C# warnings treated as errors).
   - `dotnet test` (pure C# unit tests for Toolkits & Game logic) + headless `GdUnit4` tests where applicable.
   - Headless Godot 4.8 boot check (`--headless --quit-after 3`).
   - Automated **lowercase `snake_case` path audit** across `assets/`, `scenes/`, `data/`.
   - Automated `AssetContractValidator` check.
2. **`.github/workflows/release-win64.yml` (runs on git tag `v*` or manual `workflow_dispatch`):**
   - Reclaims unused runner disk space (keeping `.NET 10` SDK intact for later asset-heavy builds).
   - Installs Godot 4.8 `.NET` + Windows export templates on the runner.
   - Exports **Windows Desktop Release** using committed `export_presets.cfg`.
   - Uploads zipped build (`the-last-informant-win64-<tag>.zip`) to GitHub Releases & workflow artifacts.

### 5.3 Mandatory Godot 4.8 Export Rules (`export_presets.cfg`)
- `export_presets.cfg` is **committed** to Git (never commit `.godot/export_credentials.cfg`).
- Resources non-resource export filter **explicitly includes:** `*.json,*.txt,*.csv`.
- **Embed PCK is DISABLED** (`binary_format/embed_pck=false`) — exports `.exe` + separate `.pck` so future asset-heavy builds never hit the `~3.89 GB` Windows embedded-PCK limit.

---

## 6. Scalable Graphics Presets & Save Architecture

| Setting | Low (GTX 1060 / 4 GB / Deck) | Medium (RTX 2060 / Laptop) | High (RTX 3070+ Desktop) |
| :--- | :--- | :--- | :--- |
| Target Res & FPS | 720p–1080p @ 30–45 FPS (FSR2) | 1080p @ 60 FPS | 1440p @ 60+ FPS |
| **VRAM Budget** | **`<= 3.5 GB`** (strict 4 GB safe) | `<= 6.5 GB` | `<= 9.0 GB` |
| GI / Lighting | Baked Lightmap + Ambient | SDFGI (low cascades) | SDFGI + SSIL + SSR |
| Shadows | 2048px PCF Fast | 4096px 2-cascade | 4096px 4-cascade |
| Volumetric Fog | Off (Distance Fog) | Half-res 64×36×64 | Full-res 128×72×128 |
| Crowd / Traffic | 40% | 75% | 100% |
| Rain Particles | 1,500 GPU | 4,000 GPU | 10,000 GPU + screen drops |

- **Atomic JSON Saves:** `user://saves/slot_XX/state.json` + `evidence/*.png` thumbnails. Zero cloud dependency; instant reload verification via unit tests.
