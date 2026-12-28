# THE LAST INFORMANT — Measurable Acceptance Criteria

**Version:** 2.0 (Revised — Tightened Low VRAM Gate + 11-Milestone Alignment)

---

## 1. Global Technical, Hardware & Cloud Gates

| Metric | Low (GTX 1060 / 4 GB / Steam Deck) | Medium (RTX 2060 / Laptop) | High (RTX 3070+ Desktop) | Test Method |
| :--- | :--- | :--- | :--- | :--- |
| **Average FPS** | `>= 30 FPS` (720p–1080p FSR2) | `>= 60 FPS` (1080p) | `>= 60 FPS` (1440p) | Automated 5-min District 1 tour |
| **1% Low Frame Time** | `<= 45 ms` | `<= 25 ms` | `<= 22 ms` | F3 Telemetry log |
| **Streaming Hitch** | `<= 50 ms` max frame | `<= 35 ms` | `<= 25 ms` | Drive across 3 cells at 100 km/h |
| **VRAM Budget** | **`<= 3.5 GB`** *(tightened for 4 GB safety)* | `<= 6.5 GB` | `<= 9.0 GB` | GPU profiler during heavy storm + night neon |
| **System RAM** | `<= 6 GB` | `<= 8 GB` | `<= 12 GB` | OS process monitor |
| **Cloud Workspace Disk** | `<= 16 GB` total | — | — | `du -sh` check in cloud workspace |
| **Crash / Softlock Rate** | `0` crashes in 60-min soak | `0` | `0` | Continuous play + save/reload loop |
| **Runtime AI Dependencies** | `0` (100% deterministic offline) | `0` | `0` | Dependency audit |
| **Filename Case Hygiene** | `100%` lowercase `snake_case` under `assets/`, `scenes/`, `data/` | `100%` | `100%` | CI path audit script |

---

## 2. Mandatory Per-Milestone Release Gate (`0A`, `0B`, `1`–`9`)

- [ ] `.github/workflows/ci.yml` passes **100%** (zero warnings-as-errors failures, tests pass, headless boot clean, `snake_case` + `AssetContractValidator` pass).
- [ ] `.github/workflows/release-win64.yml` produces a downloadable **Windows Release `.zip`** (`.exe` + separate `.pck`, `embed_pck=false`, `*.json,*.txt,*.csv` included).
- [ ] Public C# APIs contain `/// <summary>` XML comments; matching `docs/TOOLKITS/` or `docs/SYSTEMS/` doc updated.
- [ ] Formal `docs/reports/PHASE_XX_COMPLETION_REPORT.md` committed.

---

## 3. Milestone-Specific Pass Criteria

- **Phase 0A:** Green CI + Win64 test window `.zip` boots cleanly with zero errors; `export_presets.cfg` verified; `.godot/export_credentials.cfg` ignored.
- **Phase 0B:** `CameraDirector`, `DialogueRunner`, `AiCore` unit tests pass in CI; Win64 **Toolkit Sandbox** visibly demonstrates camera blends, timed branching dialogue, and AI state transitions.
- **Phase 1:** Atomic JSON save/load round-trip recovers from missing optional fields; clean menu boot; `docs/MODDING_AND_CONTENT.md` exists.
- **Phase 2:** Seamless traversal across all `9` District 1 cells (`1.5 km × 1.5 km`); `R0/R1/R2` ring load/unload verified on F3 overlay; major interior portals load without world voids.
- **Phase 3:** 1st/3rd-person toggle `<= 0.25 s` with zero wall clipping; `>= 95%` cover snap reliability; KBM + Gamepad parity.
- **Phase 4:** All `7` vehicle archetypes drivable; stopping distance at `80 km/h` is `>= 25%` longer at `GlobalWetness=1.0`; traffic obeys lights & crosswalks; stuck/flipped recovery works; **zero indoor rain or wet indoor floors** inside `WeatherOcclusionVolume`.
- **Phase 5:** Disguise vs. Streetwear detection rules verified; plate swap clears vehicle heat; photo evidence saves PNG + persists; audio recorder respects range/LOS.
- **Phase 6:** Suppressed gunfire alert radius `<= 35%` of unsuppressed; dialogue conditions mutate `FactionMatrix`, blendshape triggers fire, walk-away interruption restores player control cleanly; Evidence Board links unlock `>= 3` gameplay advantages.
- **Phase 7 (Act I Vertical Slice):** Missions `M01`–`M04` + `2` side ops completable end-to-end with working checkpoints and save/reload.
- **Phase 8 (Full Campaign):** Missions `M05`–`M20` + remaining side ops + all `4` endings deterministically reachable.
- **Phase 9 (Final Polish & QA):** Final user-supplied assets pass `AssetContractValidator`; all global performance gates (including Low **`<= 3.5 GB` VRAM**) pass; `0` open P0/P1 defects.
