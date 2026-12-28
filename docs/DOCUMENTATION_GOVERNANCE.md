# THE LAST INFORMANT — Documentation Governance Standard

Every phase of **THE LAST INFORMANT** must keep project documentation accurate, navigable, and synchronized with the actual C# codebase so any human contributor or future AI session can understand, build, test, and extend the game effortlessly.

---

## 1. Required Documentation Map

| Path | Owner / Update Frequency | Purpose |
| :--- | :--- | :--- |
| `README.md` | Updated at Phases 0A, 0B, 1, 7, 9 | Root overview, folder map, how to play/test, controls, architecture index. |
| `docs/01_MASTER_BRIEF.md` | Locked pre-production | High concept, pillars, scope, quality gates. |
| `docs/02_TECHNICAL_ARCHITECTURE.md` | Updated when architecture changes | Core C# design, streaming, interiors, road AI, dialogue/facial pipeline, cloud CI/CD. |
| `docs/03_ASSET_INVENTORY.md` | Updated at Phases 2, 7, 9 | Full asset catalog, budgets, and swap status (`Proxy` vs. `Final`). |
| `docs/04_IMPLEMENTATION_PHASES.md` | Updated at each phase gate | 11-milestone roadmap (`0A`, `0B`, `1`–`9`) with deliverables and gates. |
| `docs/05_ACCEPTANCE_CRITERIA.md` | Updated at each phase gate | Objective, testable pass/fail criteria and hardware targets. |
| `docs/06_STORY_BIBLE.md` | Locked pre-production / tweaked in Phase 7–8 | Complete Season 1 story, cast, 20 missions, side ops, 4 endings. |
| `docs/07_GITHUB_REPOS_AND_SKILLS.md` | Updated only if tooling changes | Approved native/tooling references and zero-bloat policy. |
| `docs/ASSET_CONTRACT.md` | Locked at Phase 0A | Naming, layout, pivot, rig, texture, audio, and per-phase delivery rules. |
| `docs/MODDING_AND_CONTENT.md` | Created in Phase 1, updated in 7–8 | Step-by-step data-driven guide to add a new mission, dialogue, vehicle, disguise, or evidence node. |
| `docs/CLOUD_BUILD_AND_QA.md` | Created in Phase 0A | Exact reproducible commands for `dotnet build`, unit tests, GitHub Actions export, and cloud disk cleanup (`<= 16 GB`). |
| `docs/TOOLKITS/*.md` | Created in Phase 0B | Dedicated API & usage guide for each custom C# toolkit: `camera_director.md`, `dialogue_runner.md`, `ai_core.md`, `editor_tools.md`. |
| `docs/SYSTEMS/*.md` | Updated at the end of every phase | One guide per major subsystem: `core.md`, `streaming.md`, `player_and_camera.md`, `vehicles_and_weather.md`, `identity_and_ai.md`, `combat.md`, `investigation.md`, `dialogue.md`, `missions.md`, `ui.md`. |
| `docs/reports/PHASE_XX_COMPLETION_REPORT.md` | Generated at every phase gate (`0a`, `0b`, `01`–`09`) | Formal report with built features, file tree, CI/test logs, Windows Release artifact link, screenshots/telemetry, known limits, and next-phase asset checklist. |

---

## 2. C# XML Documentation Standard

Every `public` class, struct, interface, enum, event, property, method, and JSON data schema DTO in `src/` must carry XML doc comments:

```csharp
/// <summary>
/// Tracks Trust, Suspicion, and Exposure across all four Navnagar factions.
/// </summary>
public sealed class FactionMatrix
{
    /// <summary>
    /// Applies a clamped reputation delta for the given faction and emits change events.
    /// </summary>
    public void ApplyDelta(FactionId faction, float trustDelta, float suspicionDelta) { ... }
}
```

---

## 3. Phase-Gate Documentation Checklist

Before requesting approval to advance from any phase to the next:
1. All new public C# APIs have `/// <summary>` XML comments.
2. Affected `docs/TOOLKITS/` or `docs/SYSTEMS/` files match the actual code.
3. `docs/reports/PHASE_XX_COMPLETION_REPORT.md` is written and committed.
4. `docs/03_ASSET_INVENTORY.md` reflects any newly integrated or missing user assets.
