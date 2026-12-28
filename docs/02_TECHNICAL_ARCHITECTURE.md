# THE LAST INFORMANT — Technical Architecture

**Engine:** Godot 4.8 (.NET / Mono Edition)  
**Runtime:** .NET 10.0 · C# 13/14 (with `[IgnoreMember]` and `delegate*` interop optimizations)  
**Physics:** Jolt Physics 3D (default in Godot 4.6+, tuned at 60 Hz for character/AI, 120 Hz fixed sub-stepping option for vehicles)  
**Renderer:** Forward+ (Vulkan) with scalable presets down to GTX 1060 & Steam Deck  

---

## 1. Language Policy: C# First, Minimal GDScript

- **95%+ C#:** All game systems, state machines, streaming managers, identity/reputation engine, inventory, evidence board, combat, vehicle controller integration, save/load, and UI controllers are written in strongly typed C# (`.cs`).
- **Minimal GDScript Rule:** GDScript is strictly limited to:
  1. Unmodified third-party addon internals (`addons/dialogue_manager/`, `addons/phantom_camera/`, etc.).
  2. Thin 5–15 line editor/shader bridge scripts only when a Godot addon exposes no C# binding.
- C# code leverages Godot 4.8 features:
  - **`[IgnoreMember]`** on internal C# properties/helpers so Godot source generators skip unnecessary bindings.
  - **`Variant.To<Type>()`** explicit conversions for zero-ambiguity interop.
  - **C# `async`/`await` + `Task.Run`** for background chunk manifest loading, JSON serialization, and save-state hashing (never touching Godot scene tree off the main thread).

---

## 2. Solution & Repository Layout

```text
THE-LAST-INFORMANT-/
├── project.godot
├── TheLastInformant.sln
├── TheLastInformant.csproj        # net10.0, Godot.NET.Sdk/4.8.0
├── addons/                        # Third-party addons (Dialogue Manager, Terrain3D, LimboAI, Phantom Camera)
├── src/                           # 100% C# Game Code
│   ├── Core/                      # Bootstrap, ServiceLocator, EventBus, GameClock, SaveManager
│   ├── World/                     # CellStreamer, WorldManifest, WeatherController, TrafficSpawner, CrowdManager
│   ├── Player/                    # PlayerController (1st/3rd person), CoverSystem, DisguiseComponent, CameraRig
│   ├── Identity/                  # FactionMatrix, SuspicionEngine, WitnessMemory, ReputationEvents
│   ├── AI/                        # GuardBrain (LimboAI C# bridge), VisionCone, AcousticSensor, PursuitDirector
│   ├── Investigation/             # PhotoEvidenceSystem, AudioRecorder, EvidenceBoardGraph, Decryptor
│   ├── Combat/                    # WeaponSystem, Ballistics, HealthArmor, TakedownController, HitReaction
│   ├── Vehicles/                  # VehicleController, VehicleProfile, PursuitAI, ChopShopSystem
│   ├── Missions/                  # MissionDirector, ObjectiveGraph, CheckpointManager, EndingResolver
│   ├── Dialogue/                  # DialogueBridge (DM4 C# wrapper), ReputationConditionAdapter
│   └── UI/                        # PhoneOS, HudController, MapView, EvidenceBoardUI, SettingsMenu
├── data/                          # JSON / Godot .tres data definitions (factions, items, missions, vehicles)
├── dialogue/                      # .dialogue script files (Season 1 campaign + side ops)
├── scenes/
│   ├── core/                      # Boot.tscn, MainMenu.tscn, LoadingScreen.tscn
│   ├── world/
│   │   ├── District01/            # 9 streamed cells (500m x 500m each)
│   │   └── OuterWorld/            # Terrain3D shell, highway loops, distant skyline LODs
│   ├── interiors/                 # Safehouses, Club Velvet, Police HQ, Underground Parking
│   ├── characters/                # Player + NPC archetypes
│   ├── vehicles/                  # Drivable vehicle prefabs
│   └── ui/                        # Phone, Evidence Board, HUD, Menus
├── assets/                        # Models (.glb), Textures, Shaders, Audio, Fonts
└── tests/                         # GdUnit4 / xUnit tests for Identity, Mission, Streaming, Save logic
```

---

## 3. Open-World Streaming Architecture (District 1 → Outer World)

To support a massive **8 km × 8 km** world coordinate frame while keeping District 1 richly detailed and smoothly playable on **GTX 1060 & Steam Deck**:

### 3.1 Dual-Layer World Grid
- **Cell Size:** `500 m × 500 m` logical chunks addressed by integer grid coordinates `(cx, cz)`.
- **District 1 Core:** `3 × 3` grid = `9` high-density cells (`1.5 km × 1.5 km`).
- **Outer World Shell:** Remaining cells around District 1 rendered via **Terrain3D** (up to 10 LODs) + lightweight **MultiMeshInstance3D** distant skyline silhouettes, low-poly highway splines, and coastal water plane.

### 3.2 Streaming Ring Rules
| Ring | Distance from Player | State | What Loads |
| :--- | :--- | :--- | :--- |
| **R0 (Active)** | `0 – 350 m` | Full Simulation | Full geometry, PBR materials, physics colliders, interiors triggers, dynamic lights, AI NPCs, traffic, rain audio zones. |
| **R1 (Mid)** | `350 – 750 m` | Visual + Nav | LOD1/LOD2 meshes, simplified static colliders, parked vehicles, no pedestrian AI simulation. |
| **R2 (Horizon)** | `750 m – 4 km` | Proxy / HLOD | Merged city block HLOD mesh, emissive window cards, Terrain3D outer ring, zero physics. |
| **Unloaded** | `> 4 km` | Manifest Only | Lightweight metadata in `WorldManifest.json` (sector ID, faction ownership, future expansion hook). |

- **Floating-Origin Support:** Shift world origin in `4 km` increments if future districts push coordinates past `±8 km` to prevent Jolt/shader precision jitter.
- **Async Loading:** `ResourceLoader.LoadThreadedRequest()` driven by C# `CellStreamer`, budgeting max **1 cell instantiation per frame** (or time-sliced via `Stopwatch` capped at `4 ms/frame`) to prevent traversal stutters.

---

## 4. Core Systemic Architectures

### 4.1 Undercover Identity & Reputation Engine (`src/Identity/`)
- **Four Factions:** `Syndicate`, `Police`, `Informants`, `Civilians`.
- Each faction tracks three normalized floats (`0.0 – 100.0`):
  - `Trust` (unlocks intel, discounts, safehouse support, peaceful access)
  - `Suspicion` (raises patrol scrutiny, dialogue checks, search frequency)
  - `Exposure` (when `>= 100`, triggers active manhunt / burned-cover state)
- **Witness Memory (`WitnessMemory`):** NPCs log witnessed events (`EventType`, `DisguiseId`, `VehiclePlate`, `Timestamp`, `LocationCell`). Switching outfits or repainting/swapping vehicles drops active visual heat until a witness matches your voice/face or connects a clue.

### 4.2 Dual Camera & Character Controller (`src/Player/`)
- **CharacterBody3D** with Jolt capsule collision, root-motion-optional procedural lean/crouch/cover blend.
- **Phantom Camera** (via C# bridge) manages smooth priority transitions:
  - `ThirdPersonExploration` (SpringArm3D collision avoidance)
  - `ThirdPersonCover` (over-the-shoulder offset + corner peek)
  - `FirstPersonPrecision` (ADS, camera viewfinder, directional mic aiming, tight interiors)
  - `VehicleChase` (speed-scaled FOV + look-ahead damping)
  - `DialogueCinematic` (two-shot / over-shoulder framing with subtle handheld noise)

### 4.3 Stealth, AI & Pursuit (`src/AI/`)
- **LimboAI** (Behavior Trees + Hierarchical State Machines, native Godot 4.8 support) drives NPC archetypes:
  - *Civilian:* Walk sidewalk spline → Seek shelter in rain → Flee on gunfire.
  - *Guard / Enforcer:* Patrol → Investigate noise/sight → Search last known → Combat / Cover → Alert squad.
  - *Police:* Routine patrol → Traffic stop / inspect → Pursuit escalate (Tier 1: Patrol → Tier 2: Tactical SUV → Tier 3: Lockdown Roadblocks).
- **Detection Pipeline:** Vision cone (`dot product` + raycast LOS + lighting/rain visibility modifier) + Acoustic impulse events (footstep surface type, suppressed vs. loud gunfire, car horn/engine).

### 4.4 Investigation & Evidence Board (`src/Investigation/`)
- **Photo Evidence:** Renders viewfinder frustum raycasts against tagged `EvidenceTarget` nodes; computes framing score, distance, and lighting clarity before saving a compressed thumbnail to `user://saves/<slot>/evidence/`.
- **Audio Recorder:** Captures directional conversations within cone distance, gated by line-of-sight attenuation and ambient monsoon noise floor.
- **Evidence Board:** Directed graph (`Node` = Clue/Person/Location, `Edge` = Link) rendered in 3D/UI. Discovering valid links unlocks dialogue options and mission branches.

### 4.5 Vehicles & Driving (`src/Vehicles/`)
- Custom C# raycast/sphere-cast suspension rigidbody (modeled on proven Jolt 4-wheel patterns from `godot-simcade-drive` & `Godot-Easy-Vehicle-Physics`).
- **Surface Wetness Coupling:** `WeatherController.GlobalWetness` (`0.0–1.0`) directly scales tire lateral grip, brake distance, and tire-spray particle intensity.
- **Vehicle Identity:** Each vehicle carries a `PlateId`, `HeatLevel`, and `PaintColor`. Visiting an underground garage swaps plates/resprays to shed pursuit heat.

### 4.6 Dialogue & Mission Director (`src/Dialogue/`, `src/Missions/`)
- **Dialogue Manager 4** (`DialogueManagerRuntime` C# API) parses `.dialogue` files.
- Conditions/mutations bind directly to a `DialogueStateContext` C# singleton exposing `FactionMatrix`, `Inventory`, `EvidenceGraph`, and `MissionFlags`.
- **MissionDirector** tracks a finite state machine per mission (`Locked → Available → Active → Completed / Failed`), persisting exact objective flags and world consequences in save slots.

---

## 5. Weather, Lighting & Scalable Graphics Presets

- **Sky & Monsoon Weather:** `WeatherController` drives sun/moon elevation, volumetric fog density, `DirectionalLight3D` energy, puddle shader roughness/ripples, GPU rain particle box following camera, and spatialized rain-on-roof audio occlusion (raycast upward checks roof material: concrete / tin / glass / open sky).
- **Graphics Scalability Matrix:**

| Setting | Low (GTX 1060 / Steam Deck) | Medium (RTX 2060 / Laptop) | High (RTX 3070+ Desktop) |
| :--- | :--- | :--- | :--- |
| Target Res & FPS | 720p–1080p @ 30–45 FPS (FSR2) | 1080p @ 60 FPS | 1440p @ 60+ FPS |
| GI / Lighting | Baked Lightmap + Ambient | SDFGI (low cascades) / VoxelGI | SDFGI + SSIL + SSR |
| Shadows | 2048px PCF Fast | 4096px 2-cascade | 4096px 4-cascade + soft |
| Volumetric Fog | Off (Distance Fog only) | Half-res 64×36×64 | Full-res 128×72×128 |
| Crowd / Traffic Density | 40% | 75% | 100% |
| Rain Particles | 1,500 GPU | 4,000 GPU | 10,000 GPU + screen drops |

---

## 6. Save / Load & Telemetry Architecture

- **Atomic JSON Save Slots** (`user://saves/slot_XX/state.json`) + `evidence/*.png` thumbnails.
- Saves: player transform, active cell, health/armor/ammo, outfit, active vehicle & heat, `FactionMatrix`, `WitnessMemory`, `EvidenceBoard` discovered nodes/links, `MissionDirector` state, game clock, weather seed.
- **Dev Telemetry Overlay (F3):** Frame time (ms), active cells count, draw calls, physics bodies, VRAM usage, AI active count, streaming queue depth.
