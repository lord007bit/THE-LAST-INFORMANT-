# THE LAST INFORMANT — GitHub Repositories, Addons & AI Skills

Curated from verified open-source repositories and 2026 Godot 4.7/4.8 ecosystem releases.  
**Rule:** Always inspect addon license & compatibility with **Godot 4.8 (.NET 10)** before installing. Prefer **MIT** licensed addons; wrap GDScript addons cleanly behind C# adapter classes.

---

## 1. Core Godot 4 Addons & Repositories

| Repository | Purpose | License | Godot 4.8 / C# Notes | Priority |
| :--- | :--- | :--- | :--- | :--- |
| [`TokisanGames/Terrain3D`](https://github.com/TokisanGames/Terrain3D) | High-performance C++ GDExtension terrain (up to 65.5×65.5 km, 10 LODs, foliage, sculpting) for the **Outer World** shell. | MIT | Accessible from C# via GDExtension bindings. Ideal for District 1 coastline + outer terrain. | **ADOPT** |
| [`nathanhoad/godot_dialogue_manager`](https://github.com/nathanhoad/godot_dialogue_manager) | Script-like branching `.dialogue` editor & runtime with conditions, mutations, translations, and state contexts. | MIT | **Official C# wrapper** (`DialogueManagerRuntime`). Verify v4.2+ on Godot 4.8 before lock. | **ADOPT** |
| [`limbonaut/limboai`](https://github.com/limbonaut/limboai) | C++ **Behavior Trees** + **Hierarchical State Machines** + Blackboard + visual debugger for NPC/Guard/Pursuit AI. | MIT | **1.9.x explicitly supports Godot 4.8!** Build C# bridge nodes for game state integration. | **ADOPT** |
| [`ramokz/phantom-camera`](https://github.com/ramokz/phantom-camera) | Cinemachine-style dynamic cameras (follow, look-at, SpringArm3D third-person, priority blends). | MIT | Great for seamless Third-Person ↔ Cover ↔ First-Person ↔ Dialogue camera transitions. | **ADOPT** |
| [`TokisanGames/Sky3D`](https://github.com/TokisanGames/Sky3D) | Dynamic day/night cycle (sun, moon phases, stars, fog, clouds, exposure) compatible with Forward+/Mobile/Compat. | MIT | Lightweight baseline sky that scales cleanly down to GTX 1060 / Steam Deck. | **ADOPT / ADAPT** |
| [`breinsp/weatherglass`](https://github.com/breinsp/weatherglass) | Volumetric clouds, dynamic weather transitions, fog/god rays, one-draw rain, and **roof-aware rain sound**. | MIT | Reference/adapt wetness & roof-audio occlusion patterns (check Forward+ perf on Low preset). | **ADAPT** |
| [`Niekvdm/godot-volumetric-clouds-demo`](https://github.com/Niekvdm/godot-volumetric-clouds-demo) | Physical atmosphere & weather-typed volumetric clouds on top of Sky3D (built for Godot 4.8 beta). | MIT | Optional **High-preset** sky upgrade; disable/fallback on Low preset. | **REFERENCE** |
| [`YepsiQ/godot-simcade-drive`](https://github.com/YepsiQ/godot-simcade-drive) | Zero-dependency modular **Jolt Physics** 3D simcade vehicle physics (120 Hz, FWD/RWD/AWD, drifting, rollover). | MIT | Port/adapt its sphere-cast suspension & tire model cleanly into C# `VehicleController`. | **ADAPT** |
| [`DAShoe1/Godot-Easy-Vehicle-Physics`](https://github.com/DAShoe1/Godot-Easy-Vehicle-Physics) | Raycast vehicle controller with ABS, traction control, steering assists, and Jolt compatibility. | MIT | Excellent reference for keyboard-friendly driving assists and wet-road tuning. | **REFERENCE** |
| [`prajwal-mx/SimpleXTerrain`](https://github.com/prajwal-mx/SimpleXTerrain) | **Godot 4 .NET (C#)** async procedural terrain chunk streamer integrating directly with Terrain3D. | MIT | Great C# architectural reference for background `Task` chunk streaming into Terrain3D. | **REFERENCE** |
| [`shibisty/godot-terra`](https://github.com/shibisty/godot-terra) | Streamed multi-level terrain, volumetric sky, ocean/rivers, weather & outdoor sound. | See repo | Useful reference for coastal ocean/puddle rendering and horizon LOD pyramids. | **REFERENCE** |
| [`godot-sac/godot-geo`](https://github.com/godot-sac/godot-geo) | Offline real-world DEM / OpenStreetMap terrain, roads & building footprint importer for Godot 4. | See repo | Optional offline tool if we want real Mumbai coastline/street topology as District 1 greybox seed. | **OPTIONAL TOOL** |

---

## 2. Testing, Tooling & AI-Agent Development Skills

| Repository / Tool | Purpose | Why It Helps This Project |
| :--- | :--- | :--- |
| [`abduljawada/agent-game-kit`](https://github.com/abduljawada/agent-game-kit) | AI-led Godot starter kit with `AGENTS.md` / `CLAUDE.md` rules, headless `check.sh`, `record.sh` scripted playtests, and GdUnit4 setup. | Adopt its **automated check + recorded playtest workflow** so every phase has reproducible verification. |
| **GdUnit4** (`MikeSchulze/gdUnit4`) | Unit & integration testing framework for Godot 4 (supports **C#/.NET** and headless CI execution). | Essential for testing `FactionMatrix`, `WitnessMemory`, `SaveManager`, `MissionDirector`, and `CellStreamer` automatically. |
| **Godot AI (MCP)** (`hi-godot/godot-ai`) | MIT MCP server letting coding agents launch Godot, capture viewport screenshots, and read runtime logs. | Allows visual verification of District 1 lighting, monsoon shaders, UI layouts, and errors during development (excluded from final exports). |
| **Blender + glTF 2.0 Pipeline** | Open-source 3D modeling, UV trim sheets, rigging, and `.glb` export. | Primary pipeline for modular Mumbai chawls, containers, vehicles, and named characters. |

---

## 3. Useful Technical Skills to Maintain Across Phases

1. **Godot 4.8 C# / .NET 10 Interop:** `[IgnoreMember]`, `Variant.To<Type>()`, zero-GC hot loops, signal subscription/unsubscription hygiene (no leaked delegates on cell unload).
2. **Jolt Physics 3D Tuning:** Collision layers/masks discipline, raycast/sphere-cast vehicle stability, fixed-timestep decoupling.
3. **Open-World Streaming & Profiling:** `ResourceLoader.LoadThreadedRequest`, time-sliced instantiation (`<= 4 ms/frame`), HLOD baking, MultiMesh batching, VRAM budget tracking.
4. **Atmospheric Shader Authoring:** Global shader uniforms (`global_wetness`, `wind_dir`), roughness/ripple blending, depth-tested rain particles, volumetric fog tuning for Low/Med/High presets.
5. **Narrative Systems Design:** Branching state graphs, diegetic UI storytelling, pacing stealth-to-action transitions.

---

## 4. Recommended Integration Order

- **Phase 1:** `Dialogue Manager 4`, `Phantom Camera`, `LimboAI`, `Terrain3D`, `GdUnit4`.
- **Phase 2:** `Terrain3D` outer world shell + custom C# `CellStreamer` (referencing `SimpleXTerrain`).
- **Phase 4:** `Sky3D` + custom C# `VehicleController` (adapting `godot-simcade-drive`) + monsoon wetness shaders.
- **Optional (High Preset / Tools):** `godot-volumetric-clouds-demo`, `godot-ai` MCP for visual QA.
