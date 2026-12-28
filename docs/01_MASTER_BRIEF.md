# THE LAST INFORMANT — Master Brief

**Version:** 1.0 (Pre-Production Lock)  
**Engine & Language:** Godot 4.8 (.NET / Mono Edition) · C# (.NET 10, C# 13/14) · Minimal GDScript only for addon glue  
**Target Platforms:** PC (Windows / Linux) + Steam Deck / Mid-Range Laptops (Keyboard+Mouse & Gamepad)  
**Hardware Baseline:** Scalable Forward+ (GTX 1060 min @ 1080p Low/Med → High-End desktop GPU)  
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
   Your reputation is not a single meter. It is a living matrix of **Trust, Suspicion, and Exposure** across four distinct factions: **The Vardhan Syndicate**, **Navnagar Police / Anti-Corruption Unit**, **Street Informant Network**, and **Civilians / Press**. Actions echo across missions.
2. **Balanced Thriller Pacing (Quiet Tension → Brutal Escalation)**  
   Investigation, disguises, photographing evidence, wiretapping, and tense branching conversations naturally escalate into high-stakes stealth escapes, rooftop pursuits, close-quarters cover shootouts, and monsoon highway chases when cover slips.
3. **Dense, Living Urban Core (Scalable Open-World Strategy)**  
   Navnagar is designed on a massive **64 km² world coordinate footprint** using cell/chunk streaming. **District 1 ("Kala Ghoda / Docklands" — ~2.25 km² core)** is built first to full vertical-slice production density. The surrounding outer world holds lightweight landmark silhouettes, coastal highways, rail viaducts, and minimal placeholder POIs ready to be detailed in future seasons/expansions.
4. **Systemic Replayability & Real Consequences**  
   Every mission accepts multiple approaches: **Stealth**, **Social Infiltration (Disguise/Dialogue)**, **Investigation (Surveillance/Evidence)**, and **Direct Action**. NPCs remember suspicious conduct, burned vehicles remain hot, and concealed evidence changes finale alliances.
5. **Grounded Cinematic Presentation**  
   No cartoonish parody. Tactile third-person/first-person transitions, weighted driving physics on wet asphalt, monsoon acoustics (tin roofs vs. concrete tunnels), realistic PBR lighting, and clean, diegetic UI driven through the player's **encrypted burner smartphone** and **Safehouse Evidence Board**.

---

## 3. World Strategy: District 1 Dense Core + Outer World

| Zone | Footprint | Status in Season 1 | Contents |
| :--- | :--- | :--- | :--- |
| **District 1: South Docklands & Central Ward** | `1.5 km × 1.5 km` (~2.25 km²) | **Fully Detailed & Playable** | Financial towers, dense chawl lanes, container port & warehouses, underground parking garages, **Club Velvet** nightclub, **Central Police HQ**, **3 hidden safehouses**, elevated coastal road, restaurants, clinics, CCTV networks, traffic & pedestrians. |
| **Outer World Ring (Districts 2–4 Shell)** | `8 km × 8 km` total grid | **Lightweight / Streaming-Ready** | Continuous terrain & coastline, connecting highway loops, distant skyline silhouettes, low-poly rail viaducts, basic lighthouse/island/outskirt markers, minimal placeholder POIs for future district streaming. |

---

## 4. Core Gameplay Systems Summary

- **Dual-Perspective Character:** Seamless switch between **Third-Person** (exploration, cover, driving, stealth awareness) and **First-Person** (precision aiming, photography, lockpicking, intimate dialogue/surveillance).
- **Stealth, Disguises & Surveillance:** Crouch/cover snap, line-of-sight + acoustic detection cones, CCTV blind spots, outfit disguises (dockworker, valet, police officer, syndicate courier), camera zoom evidence capture, directional audio recorder.
- **Branching Conversations:** Scripted `.dialogue` trees via Dialogue Manager with live reputation checks, lie/bluff risk, timed pressure choices, and mid-dialogue recording cues.
- **Tactical Combat & Cover:** Low/high cover snap, blind-fire/lean-aim, stamina-managed vaulting, realistic weapon recoil/reload, non-lethal takedowns, suppressed sidearms, shotguns, compact SMGs, carbines.
- **Vehicles & Pursuits:** Jolt-powered simcade driving with wet-road traction multipliers, traffic AI, vehicle switching/repainting at underground chop-shops, police/syndicate pursuit tiers, break-line-of-sight escape mechanics.
- **Safehouse & Evidence Board:** Manage outfits, weapon loadouts, stolen plates, encrypted drives, rest/advance time, review photographed evidence linked via string-board conspiracy nodes.
- **Dynamic City Simulation:** Day/night cycle (dawn mist, harsh midday haze, amber dusk, sodium-lit night), dynamic monsoon weather (clear → humid overcast → drizzle → heavy storm with thunder/lightning & surface wetness), pedestrian & traffic density scaled by time and weather.

---

## 5. Progression & Player Builds

Players earn **Field XP** and **Intel Points** to unlock tools and passive specializations across four branches:
- **Ghost (Stealth):** Quieter footsteps on wet concrete, faster disguise swap, reduced CCTV lock-on speed.
- **Silver Tongue (Social):** Extra dialogue bluff/de-escalate options, lower suspicion gain in restricted zones, faster informant bribes.
- **Analyst (Investigation):** Longer zoom lens, thermal/mic filtering, faster evidence decryption, auto-tag patrol routes.
- **Enforcer (Direct Action):** Tighter recoil control, faster cover transitions, armor durability, rapid vehicle hotwiring.

---

## 6. Presentation & UI Deliverables

- Splash screen, cinematic opening sequence (rain-soaked ambush flashback), title screen, main menu.
- Dynamic loading screens (streaming District 1 cells + dossier lore cards).
- Mission briefing overlay, interactive 3D/2D city map with district fog & surveillance markers.
- Diegetic **Smartphone Interface** (Messages, Calls, Encrypted Camera, Voice Recorder, Reputation App, GPS/Map, Contacts).
- Inventory & loadouts, **Safehouse Evidence Board**, dialogue UI, pause menu, and full **Scalable Settings** (graphics presets, FOV, camera toggle, keybinds/gamepad remapping, subtitles, audio buses).

---

## 7. Non-Negotiable Quality Gates

- **Real, playable 3D game** — no static 2D mockups or disconnected room demos.
- **Strict C# Core** — all gameplay, streaming, AI orchestration, save/load, and UI logic in C# (.NET 10). GDScript permitted **only** where an existing third-party Godot addon internally requires it (e.g., plugin glue).
- **Phase-Gated Development** — No code implementation begins until this plan is explicitly approved. After each phase completes, work stops for a formal Completion Report and authorization before starting the next phase.
