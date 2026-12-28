# THE LAST INFORMANT — Measurable Acceptance Criteria

Every phase and the final Season 1 build are judged against **objective, testable pass/fail criteria**.

---

## 1. Global Technical & Performance Gates

| Metric | Low (GTX 1060 / Steam Deck) | Medium (RTX 2060 / Laptop) | High (RTX 3070+ Desktop) | Test Method |
| :--- | :--- | :--- | :--- | :--- |
| **Average FPS** | `>= 30 FPS` (720p–1080p FSR) | `>= 60 FPS` (1080p) | `>= 60 FPS` (1440p) | Automated 5-min drive + foot tour across District 1 |
| **1% Low Frame Time** | `<= 45 ms` | `<= 25 ms` | `<= 22 ms` | F3 Telemetry / profiler log capture |
| **Streaming Hitch** | Max single frame `<= 50 ms` crossing cell boundary | `<= 35 ms` | `<= 25 ms` | Drive across `(0,1) → (1,1) → (2,1)` at 100 km/h |
| **VRAM Usage** | `<= 4.5 GB` | `<= 6.5 GB` | `<= 9.0 GB` | GPU profiler during heavy storm + night neon |
| **RAM Usage** | `<= 6 GB` | `<= 8 GB` | `<= 12 GB` | OS process monitor |
| **Crash / Softlock Rate** | `0` crashes in 60-min soak test | `0` | `0` | Continuous play + save/reload loop |
| **C# Code Ratio** | `>= 95%` of `src/` in C# | `>= 95%` | `>= 95%` | Repository LOC audit (excluding third-party `addons/`) |

---

## 2. Phase-by-Phase Pass Criteria

### Phase 1: Foundation
- [ ] `dotnet build` succeeds with **0 errors** on .NET 10 / Godot 4.8.
- [ ] Headless boot & window boot reach `MainMenu` with **0 runtime errors** in console.
- [ ] `SaveManager` writes and reads an atomic JSON save slot and recovers cleanly from missing/corrupt optional fields.
- [ ] Unit tests pass (`SaveManager`, `EventBus`, `GameClock`).

### Phase 2: World & Streaming
- [ ] Player can walk/fly seamlessly across all `9` District 1 cells (`1.5 km × 1.5 km`) without falling through geometry.
- [ ] `CellStreamer` loads `R0` within `350 m` and unloads beyond `R1/R2` thresholds (verified by F3 overlay cell counter returning to baseline).
- [ ] All `9` signature locations (`LOC_01`–`LOC_09`) exist with walkable entry points and placeholder signage.
- [ ] Outer world terrain & skyline silhouettes are visible from District 1 edges with no sharp "world cliff" void.

### Phase 3: Character & Camera
- [ ] Player switches between Third-Person and First-Person in `<= 0.25 s` with zero camera clipping inside walls.
- [ ] Cover snap attaches reliably to `>= 95%` of tagged low/high cover walls across a 20-wall test strip.
- [ ] Both Keyboard+Mouse and Gamepad operate movement, camera, sprint, crouch, cover, and interact seamlessly.

### Phase 4: Vehicles & Monsoon Weather
- [ ] All `7` vehicle archetypes are drivable with distinct acceleration, braking, mass, and turning curves.
- [ ] Stopping distance at `80 km/h` is measurably **`>= 25%` longer** at `GlobalWetness = 1.0` vs. `0.0`.
- [ ] Weather transitions smoothly across `Clear → Overcast → Drizzle → Storm` with no shader compilation stutter.
- [ ] Rain audio attenuates/switches material loop within `0.15 s` when stepping under a tin or concrete roof.

### Phase 5: Identity, Stealth & Investigation
- [ ] Entering a restricted `Port` zone in **Streetwear** triggers suspicion within `3 s`; wearing the **Dockworker** disguise prevents immediate hostility unless standing in close proximity to a supervisor.
- [ ] Switching vehicles or changing plates at **Safehouse B** drops vehicle-linked `WitnessMemory` heat to `0`.
- [ ] Photographing an `EvidenceTarget` saves a readable PNG thumbnail and registers the clue in `EvidenceGraph` across save/reload.
- [ ] Audio recording succeeds only within cone range & unobstructed LOS (fails gracefully when out of range).

### Phase 6: Combat, Dialogue & Evidence Board
- [ ] Suppressed gunfire produces a measurably smaller acoustic alert radius (`<= 35%`) than unsuppressed gunfire.
- [ ] Dialogue conditions accurately lock/unlock lines based on `FactionMatrix` thresholds and discovered evidence.
- [ ] Linking valid clues on the Safehouse Evidence Board unlocks at least `3` real gameplay/dialogue advantages.
- [ ] Progression unlocks from all 4 trees modify real gameplay stats (verified by unit/integration tests).

### Phase 7: Season 1 Campaign
- [ ] All `20` main missions (`M01`–`M20`) transition cleanly from `Available → Active → Completed` with working checkpoints.
- [ ] At least `5` repeatable/optional side ops function independently of main mission state.
- [ ] All `4` endings are deterministically reachable via documented faction/evidence flag combinations.
- [ ] Reloading mid-mission preserves exact objective state, ammo, disguise, and faction meters.

### Phase 8: Polish & Release QA
- [ ] Splash, Title, Main Menu, Loading Screen, Pause Menu, Map, Phone OS, Evidence Board, and Settings are complete and controller-navigable.
- [ ] All global performance gates in Section 1 pass on target hardware presets.
- [ ] Zero P0 (blocker) or P1 (critical) bugs remain open.
