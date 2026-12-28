# THE LAST INFORMANT — Native Dependencies, Reference Repos & Skills

**Version:** 2.0 (Revised — Pure-C# Architecture & Minimal Native Extensions)

To avoid fragile third-party GDScript addon stacks and C++ GDExtension breakage on **Godot 4.8 (.NET 10)**, **THE LAST INFORMANT** builds its core toolkits directly in **pure C#**:
- `CameraDirector` (replaces `Phantom Camera`)
- `DialogueRunner` (replaces `Dialogue Manager`)
- `AiCore` (replaces `LimboAI` GDExtension)
- `WeatherController` (replaces `Sky3D` / `weatherglass`)
- Outer World custom LOD coastline/terrain mesh + `MultiMeshInstance3D` skyline (avoids mandatory native terrain GDExtension)

---

## 1. Approved Production Dependencies

| Dependency | Role | Why Kept |
| :--- | :--- | :--- |
| **Godot 4.8 (.NET / Mono)** | Game engine & editor | First-class .NET 10 / C# 13–14 support, `[IgnoreMember]`, `delegate*` interop. |
| **Jolt Physics 3D (Built-in)** | Rigidbodies, vehicles, capsules, raycasts | Native built-in engine physics since Godot 4.6 — zero external addon risk. |
| **xUnit / GdUnit4 (C#)** | Automated unit & integration tests | Runs headless in GitHub Actions CI. |
| **Blender (User Pipeline)** | 3D modeling, rigs, trim sheets, `.glb` export | Standard authoring tool feeding `docs/ASSET_CONTRACT.md`. |

### Optional / Conditional
- **[`TokisanGames/Terrain3D`](https://github.com/TokisanGames/Terrain3D)** (MIT, C++ GDExtension) — *Disabled by default.* Adopt **only** if a Phase 0A/0B smoke test proves zero C#, navmesh, or Windows export issues on Godot 4.8.

---

## 2. Design Reference Repositories (Read-Only Study — Do Not Bundle)

| Repository | What We Study / Adapt Into Pure C# |
| :--- | :--- |
| [`YepsiQ/godot-simcade-drive`](https://github.com/YepsiQ/godot-simcade-drive) | 4-wheel Jolt sphere-cast suspension, drift grip curve, and rollover thresholds (ported to pure C# `VehicleController`). |
| [`DAShoe1/Godot-Easy-Vehicle-Physics`](https://github.com/DAShoe1/Godot-Easy-Vehicle-Physics) | Keyboard-friendly steering, ABS, and traction-control assist math. |
| [`breinsp/weatherglass`](https://github.com/breinsp/weatherglass) | One-draw GPU rain and roof-aware rain audio attenuation concepts (adapted for `WeatherOcclusionVolume`). |
| [`prajwal-mx/SimpleXTerrain`](https://github.com/prajwal-mx/SimpleXTerrain) | Godot 4 .NET C# async background chunk-loading patterns. |
| [`abduljawada/agent-game-kit`](https://github.com/abduljawada/agent-game-kit) | Automated headless check script & CI discipline. |

---

## 3. Core Engineering Skills Applied

1. **Godot 4.8 C# / .NET 10 Interop:** `[IgnoreMember]`, `Variant.To<Type>()`, zero-GC hot paths, strict event unsubscription on cell unload.
2. **Offline Determinism:** Seeded RNG, zero runtime AI APIs or neural dependencies.
3. **Cloud CI/CD Discipline:** `<= 16 GB` cloud workspace, GitHub Actions Windows Release `.zip` builds, separate `.pck` export, lowercase `snake_case` path hygiene.
4. **Open-World Streaming & Profiling:** Time-sliced cell instantiation (`<= 4 ms/frame`), interior light/rain occlusion volumes, `<= 3.5 GB` Low-preset VRAM discipline.
