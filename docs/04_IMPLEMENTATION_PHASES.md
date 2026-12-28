# THE LAST INFORMANT — Implementation Phases (8-Phase Roadmap)

**Protocol:** Strict phase-gated execution. **No implementation begins until the user approves this plan.** After each phase completes, work stops immediately with a **Completion Report** (implemented files, test results, screenshots/telemetry, known risks) and awaits explicit authorization before starting the next phase.

---

## Phase 1: Foundation, Core Solution & Project Bootstrap
**Goal:** Establish a clean, compilable Godot 4.8 (.NET 10) C# project with core architecture, minimal addon glue, and automated test harness.
- Initialize `project.godot`, `TheLastInformant.sln`, `TheLastInformant.csproj` (`net10.0`, Jolt Physics enabled).
- Implement `src/Core/`: `Bootstrap`, `ServiceLocator`, `EventBus`, `GameClock`, `SaveManager` (atomic JSON).
- Add core input actions (Keyboard+Mouse + Gamepad maps).
- Integrate `Dialogue Manager 4`, `Phantom Camera`, `LimboAI`, and `Terrain3D` (version-verified).
- Create `F3` Debug Telemetry overlay + Settings skeleton (Low / Medium / High presets).
- **Exit Gate:** Project compiles cleanly (`dotnet build`), boots headless and windowed with zero errors, and core unit tests pass.

---

## Phase 2: World Grid, District 1 Greybox & Streaming Engine
**Goal:** Build the `8 km × 8 km` world coordinate shell and playable **District 1** (`1.5 km × 1.5 km`, 9 cells of `500 m × 500 m`) with real async cell streaming.
- Implement `CellStreamer`, `WorldManifest.json`, and ring rules (`R0` full sim / `R1` mid / `R2` HLOD proxy).
- Block out all 9 District 1 signature locations (`LOC_01`–`LOC_09`) with navigable interiors/streets and colliders.
- Add `OuterWorld` Terrain3D ring, coastal seawall, highway loops, and distant skyline silhouettes.
- **Exit Gate:** Seamless traversal across all 9 cells with zero falling-through-floor bugs and bounded streaming frame spikes.

---

## Phase 3: Character Controller, Dual Camera & Cover Movement
**Goal:** Make moving through District 1 feel grounded, tactile, and responsive on both KBM and Gamepad.
- Implement `PlayerController` (walk/sprint/crouch/vault), stamina, and cover-snap / corner-peek system.
- Wire `Phantom Camera` rigs for **Third-Person**, **First-Person**, **Cover**, and **Dialogue** modes.
- Implement interaction prompt system (`IInteractable`) for doors, pickups, NPCs, vehicles, and safehouse stations.
- **Exit Gate:** Fluid 1st/3rd-person toggle, wall-collision-free camera, reliable cover snapping, verified on Steam Deck-class target profile.

---

## Phase 4: Vehicles, Traffic & Dynamic Monsoon Weather
**Goal:** Deliver drivable wet-road vehicles, ambient city life, and full day/night + monsoon atmosphere.
- Implement C# Jolt raycast/sphere-cast `VehicleController` with `VehicleProfile` resources (7 archetypes).
- Implement `WeatherController` (clear → overcast → drizzle → storm), global wetness shader, GPU rain, lightning/thunder, and roof-raycast rain audio occlusion.
- Add `TrafficSpawner` and `CrowdManager` (density scaled by Low/Med/High preset and weather/time of day).
- **Exit Gate:** Drivable cars respond noticeably to rain wetness; NPC traffic/pedestrians circulate District 1 cleanly; day/night and weather blend smoothly.

---

## Phase 5: Undercover Identity, Stealth AI & Investigation Tools
**Goal:** Build the signature systemic gameplay loop: disguises, witness memory, stealth detection, photography, and wiretapping.
- Implement `FactionMatrix` (4 factions × Trust/Suspicion/Exposure), `SuspicionEngine`, and `WitnessMemory`.
- Build `GuardBrain` (LimboAI C# bridge), `VisionCone`, `AcousticSensor`, and `PursuitDirector` (Tiers 1–3).
- Build `DisguiseComponent` (6 outfit rules) and `ChopShopSystem` (plate swap / respray heat clearing).
- Build Smartphone OS (`PhoneOS`): Camera evidence capture (framing/distance scoring), Voice Recorder, Map, Reputation, Messages.
- **Exit Gate:** NPCs react distinctly to disguises, gunfire, and stolen plates; photographed evidence persists into save slots and appears on the Safehouse Evidence Board.

---

## Phase 6: Tactical Combat, Dialogue & Evidence Board
**Goal:** Complete combat loops, branching conversations, and the conspiracy investigation board.
- Implement `WeaponSystem` (ballistics, recoil, reload, suppressed vs. loud acoustics), `HealthArmor`, non-lethal takedowns, and hit reactions.
- Wire `DialogueBridge` (Dialogue Manager 4 C# wrapper) with live `FactionMatrix` / `EvidenceGraph` conditions and mutations.
- Build interactive **Safehouse Evidence Board** (clue nodes + valid deduction edges unlocking mission choices).
- Implement Skill/Progression unlocks (Ghost, Silver Tongue, Analyst, Enforcer).
- **Exit Gate:** Full stealth-to-combat escalation works end-to-end; dialogue choices mutate faction trust/suspicion and persist across reload.

---

## Phase 7: Season 1 Campaign (20 Missions + Side Ops + 4 Endings)
**Goal:** Author, script, and integrate the complete District 1 storyline from the opening ambush to the 4-ending finale.
- Implement `MissionDirector`, `ObjectiveGraph`, checkpoints, and `EndingResolver`.
- Author all `.dialogue` scripts, mission data JSONs, surveillance targets, chase triggers, and raid encounters for Missions `M01`–`M20` plus Side Ops.
- Build Cinematic Opening Sequence, Mission Briefings, and Safehouse story progression hooks.
- **Exit Gate:** Complete campaign is playable start-to-finish with all 4 endings reachable via genuine player choices and systemic state.

---

## Phase 8: Art/Audio Pass, UI Polish, Optimization & Release QA
**Goal:** Elevate District 1 to production-ready vertical-slice quality across desktop and Steam Deck.
- Finalize hero PBR assets, signage, lighting bakes/SDFGI tuning, volumetric fog presets, and spatialized audio stems (music, foley, monsoon).
- Polish Splash, Title Screen, Main Menu, Loading Screens, Pause Menu, Settings (FSR2/scaling, keybinds, subtitles).
- Run full performance profiling pass on Low/Medium/High baselines, fix bugs, and execute Acceptance Criteria sign-off suite.
- **Exit Gate:** All measurable criteria in `05_ACCEPTANCE_CRITERIA.md` pass with zero blocker/critical defects.
