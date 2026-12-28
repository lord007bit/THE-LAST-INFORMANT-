# THE LAST INFORMANT — Master Brief

**Version:** 2.0 (Revised Pre-Production Lock)  
**Engine & Language:** Godot 4.8 (.NET / Mono Edition) · **Pure C# (.NET 10, C# 13/14)**  
**Native Extensions Policy:** Minimal — Godot 4.8 built-in **Jolt Physics** only (no fragile stack of third-party GDScript addons or unnecessary C++ GDExtensions).  
**Zero-AI Runtime Rule:** 100% deterministic offline execution; zero runtime AI APIs or neural dependencies.  
**Target Platforms:** PC (Windows Desktop primary, Linux) + Steam Deck / Mid-Range Laptops (KBM & Gamepad)  
**Hardware Baseline:** Scalable Forward+ (Low: GTX 1060 / 4 GB VRAM `<= 3.5 GB` target → High-End desktop GPU)  
**Asset Pipeline:** User-supplied final 3D models, rigs, animations, textures & audio via strict `docs/ASSET_CONTRACT.md` + greybox proxy wrappers.  
**Cloud Build Model:** Lean cloud workspace (`<= 16–17 GB`) + GitHub Actions CI/CD building downloadable Windows Release `.zip` artifacts at every phase.  
**Campaign Scope:** Season 1 (Complete Arc — District 1) · 20 Main Missions + Side Ops · 4 Endings · Future District Hooks  
**Dialogue Language:** English Only  

---

## 1. High Concept

**THE LAST INFORMANT** is a grounded, realistic 3D single-player open-world crime thriller set in **Navnagar**, a sprawling, rain-slicked South Asian megacity inspired by Mumbai's stark contrasts: gleaming glass financial towers rising above labyrinthine chawl alleys, monsoon-flooded industrial docks, underground parking decks, neon nightclubs, elevated commuter rail corridors, and fortified police precincts.

You are **Arjun Rao (alias: "Ravi Mehta")**, a seasoned undercover police informant who spent four years embedded inside the **Vardhan Syndicate**, one of the country's most ruthless organized crime networks. On the night of a joint takedown operation, everything collapses: your cover is flagged, your police handler **Inspector Vikram Deshmukh** vanishes without a trace, and the syndicate locks down the city to hunt you down.

Caught between dirty cops, paranoid cartel lieutenants, and innocent civilians caught in the crossfire, you must survive, protect your dwindling cover, uncover the mole who burned you, and decide how far you are willing to go to expose the truth.

---

## 2. Core Design Pillars

1. **Double-Life Paranoia (Undercover Identity System)**  
   Reputation is a living matrix of **Trust, Suspicion, and Exposure** across four factions: **The Vardhan Syndicate**, **Navnagar Police / ACU**, **Street Informant Network**, and **Civilians / Press**.
2. **Balanced Thriller Pacing (Quiet Tension → Brutal Escalation)**  
   Investigation, disguises, photographing evidence, wiretapping, and tense branching conversations naturally escalate into stealth escapes, cover shootouts, and monsoon highway chases when cover slips.
3. **Dense, Living Urban Core (Scalable Open-World Strategy)**  
   Designed on an **8 km × 8 km** world coordinate frame using `500 m × 500 m` cell streaming. **District 1 ("South Docklands & Central Ward" — ~2.25 km²)** is built first to full vertical-slice density; the outer world holds a custom LOD coastline/terrain mesh + `MultiMeshInstance3D` skyline silhouettes ready for future expansion.
4. **Custom Pure-C# Architecture & Deterministic Reliability**  
   All core toolkits (`CameraDirector`, `DialogueRunner`, `AiCore`, `#if TOOLS` editor helpers) and gameplay systems are custom-built in C# (.NET 10) for full control, zero third-party breakage on Godot 4.8, and 100% offline determinism.
5. **Proxy-First, Zero-Rewrite Asset Pipeline**  
   Every phase runs cleanly on standardized greybox proxies wrapped in reusable scenes. User-supplied final `.glb` models, rigs, animations, PBR textures, and audio drop straight in via `docs/ASSET_CONTRACT.md` without rewriting gameplay code.

---

## 3. World Strategy: District 1 Dense Core + Outer World

| Zone | Footprint | Status in Season 1 | Contents |
| :--- | :--- | :--- | :--- |
| **District 1: South Docklands & Central Ward** | `1.5 km × 1.5 km` (~2.25 km²) | **Fully Detailed & Playable** | Financial towers, dense chawl lanes, container port & warehouses, underground parking garages, **Club Velvet**, **Central Police HQ**, **3 hidden safehouses**, elevated coastal road, restaurants, clinics, CCTV networks, traffic & pedestrians. |
| **Outer World Ring (Districts 2–4 Shell)** | `8 km × 8 km` total grid | **Lightweight / Streaming-Ready** | Custom LOD terrain/coastline mesh + `MultiMeshInstance3D` skyline silhouettes, connecting highway loops, low-poly rail viaducts, lighthouse/island markers, minimal placeholder POIs. (`Terrain3D` optional only if Phase 0A/0B smoke test proves zero C#/navmesh/export issues.) |

---

## 4. Core Gameplay Systems Summary

- **Dual-Perspective Character:** Seamless switch between **Third-Person** and **First-Person** driven by custom C# `CameraDirector`.
- **Stealth, Disguises & Surveillance:** Crouch/cover snap, LOS + acoustic cones, CCTV blind spots, 6 systemic disguises, camera zoom evidence capture, directional audio recorder.
- **Branching Conversations:** Custom pure-C# `DialogueRunner` (JSON schema, condition/mutation hooks, timed choices, subtitle cadence, voice-clip playback, facial-expression triggers).
- **Tactical Combat & Cover:** Low/high cover snap, lean-aim, recoil/reload, non-lethal takedowns, suppressed sidearms, shotguns, SMGs, carbines.
- **Vehicles & Pursuits:** Custom Jolt-powered simcade driving on a directed road-lane spline graph with intersection lights, crosswalk yielding, wet-road traction, chop-shop plate swaps, and Tier 1–3 pursuit recovery.
- **Safehouse & Evidence Board:** Manage outfits, loadouts, stolen plates, encrypted drives, rest/advance time, link clues on the Evidence Board.
- **Dynamic City Simulation:** Day/night cycle + dynamic monsoon weather (clear → overcast → drizzle → heavy storm) with interior rain/wetness occlusion volumes.

---

## 5. Progression & Player Builds

Four specialization branches unlocked with **Field XP** and **Intel Points**:
- **Ghost (Stealth)** · **Silver Tongue (Social)** · **Analyst (Investigation)** · **Enforcer (Direct Action)**.

---

## 6. Presentation, Documentation & Cloud Delivery

- Full UI suite: Splash, cinematic opening, title/main menu, loading screens, mission briefings, map, encrypted smartphone OS, inventory, Evidence Board, dialogue UI, pause menu, and scalable settings.
- Full documentation governance per `docs/DOCUMENTATION_GOVERNANCE.md`.
- Every gated milestone (`Phase 0A`, `Phase 0B`, `Phases 1–9`) delivers a green CI run, a downloadable **Windows Release `.zip`** built by GitHub Actions, telemetry/screenshots where headless rendering permits, and a formal Completion Report in `docs/reports/`.
