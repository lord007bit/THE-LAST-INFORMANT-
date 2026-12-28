# THE LAST INFORMANT — Asset Inventory & Budgets

**Art Direction:** Grounded South Asian Neo-Noir (Mumbai-inspired Navnagar) — humid sodium vapor nights, overcast monsoon afternoons, rain-slicked asphalt, teal/concrete chawl facades, rusted corrugated metal, glass financial towers, neon signage.  
**Format Standard:** `glTF 2.0 (.glb)` for meshes/animations · `PNG/WebP` VRAM-compressed PBR (`Albedo`, `Normal`, `ORM` — Occlusion/Roughness/Metallic) · `OGG/WAV` for audio.

---

## 1. Global Performance Budgets

| Asset Category | LOD0 Tris | LOD1 Tris | LOD2 / HLOD | Texture Res | Max VRAM Target |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Hero Character (Player / Key NPC) | 25k – 35k | 12k | 4k | 2048² (body/face) | 24 MB each |
| Crowd / Generic NPC | 8k – 12k | 4k | 1.2k | 1024² atlas | 4 MB each |
| Hero Drivable Vehicle | 28k – 40k | 12k | 3k | 2048² body + 1024² int. | 20 MB each |
| Traffic / Background Vehicle | 6k – 10k | 3k | 800 | 512²–1024² shared | 2 MB each |
| Modular Building Kit Piece | 400 – 2,500 | 200 – 800 | Merged block | 2048² trim sheet | Shared trims |
| Weapon (1st/3rd Person) | 6k – 12k | 2.5k | 600 | 1024²–2048² | 8 MB each |
| Small Props / Evidence | 150 – 1,500 | 80 – 500 | Culled >80m | 512²–1024² atlas | Shared |

---

## 2. District 1 Environment Assets (Hero + Modular Kits)

### 2.1 Signature Locations (District 1 Core)
| ID | Location | Cell | Key Requirements |
| :--- | :--- | :--- | :--- |
| `LOC_01` | **Central Police HQ & ACU Wing** | `(1, 0)` | Lobby, interrogation room, evidence lockup, rooftop helipad/radio tower, CCTV control room, courtyard parking. |
| `LOC_02` | **Kala Chawl & Narrow Alleys** | `(0, 1)` | Dense 3–4 story balconies, hanging laundry/wires, tea stalls, narrow bike-only shortcuts, drainage grates, rooftop jumps. |
| `LOC_03` | **Container Port & Customs Docks** | `(0, 2)` | Shipping container stacks (color-coded), gantry cranes, warehouse interiors, wet concrete piers, guard towers, boat slips. |
| `LOC_04` | **Club Velvet (Nightclub & Backrooms)** | `(1, 1)` | Neon facade, velvet-rope entry, crowded dance floor, VIP mezzanine, soundproof syndicate office, alley fire escape. |
| `LOC_05` | **Vardhan Corporate Tower (Lobby & Garage)** | `(2, 0)` | Glass atrium, security turnstiles, underground multi-level parking garage (P1–P3), executive elevator hook. |
| `LOC_06` | **Metro Viaduct & Coastal Flyover** | `(1, 2)` | Elevated concrete pillars, pedestrian skywalk, commuter station entry, rain shelter, high-speed chase lanes. |
| `LOC_07` | **Safehouse A — Old Press Loft** | `(0, 1)` | Bed/clock, wardrobe/disguises, weapon locker, evidence wall board, laptop terminal, window overlooking alley. |
| `LOC_08` | **Safehouse B — Dockside Garage** | `(0, 2)` | Vehicle bay (respray/plate swap), tool bench, secret trapdoor, stashed sedan. |
| `LOC_09` | **Safehouse C — Sea-View Studio** | `(2, 1)` | High-tier unlockable apartment, encrypted server rack, panoramic rain window, balcony escape. |

### 2.2 Modular Building Kits & Urban Props
- **Facade Trim Sheets:** Concrete rain-stained, weathered plaster, tile/mosaic retail frontage, glass curtain wall, rusted corrugated iron.
- **Street Furniture:** Sodium vapor streetlights, traffic signals, concrete Jersey barriers, bus stops, auto-rickshaw stands, CCTV pole cameras, electrical junction boxes, dumpsters, bolted street grates, glowing bilingual/English neon shop signs, tarpaulin stalls.
- **Outer World Placeholders (Cells outside District 1):** Low-poly skyscraper cluster silhouettes, coastal seawall spline, highway bridge spans, distant cranes, port lighthouse.

---

## 3. Characters & Outfits

### 3.1 Named Cast (Unique Models / Face Rig)
1. **Arjun Rao ("Ravi Mehta")** — Protagonist (civilian jacket, tactical rain coat, undercover casual).
2. **Inspector Vikram Deshmukh** — Missing police handler (rumpled trench, worn badge).
3. **Suresh Vardhan** — Syndicate boss (tailored charcoal suit, composed menace).
4. **Rohan Vardhan** — Impetuous nephew/enforcer (leather jacket, sharp silhouette).
5. **Meera Nair** — Investigative journalist & reluctant ally (press lanyard, messenger bag).
6. **ACP Devika Kulkarni** — Internal Affairs / Anti-Corruption lead (sharp police uniform / blazer).
7. **Kabir "Kabs" Sheikh** — Dockland fixer & mechanic (oil-stained coveralls).
8. **Dr. Sameer Joshi** — Underground clinic doctor / data broker.

### 3.2 Disguise Outfits (Systemic Gameplay)
- Default Streetwear (Neutral)
- Dockworker High-Vis Vest + Helmet (`Port` access)
- Club Velvet Bartender / Security Suit (`Nightclub` VIP access)
- Municipal Maintenance Coverall (`Underground Garages` / `Substation` access)
- Navnagar Police Constable Uniform (`Police HQ` outer wing — high scrutiny near officers)
- Vardhan Courier Jacket (`Warehouse` / `Garage` drop-off access)

---

## 4. Vehicles

| ID | Archetype | Role | Handling Profile |
| :--- | :--- | :--- | :--- |
| `VEH_01` | **Compact Hatchback** | Everyday civilian / low profile | FWD, nimble, tight alley turn radius |
| `VEH_02` | **Executive Sedan** | Undercover / Syndicate default | RWD, balanced speed & drift control |
| `VEH_03` | **Heavy SUV / 4x4** | Police Tactical / Syndicate convoy | AWD, high mass/ramming, slower turn |
| `VEH_04` | **Delivery Van / Mini-Truck** | Smuggling / Cargo / Disguise op | Heavy RWD, slow accel, blocks gunfire |
| `VEH_05` | **Auto-Rickshaw (3-Wheeler)** | Ambient city traffic + emergency getaway | Light, unstable cornering, fits chawls |
| `VEH_06` | **Police Interceptor Sedan** | Pursuit Tier 1–2 | Tuned AWD, roof lightbar + siren |
| `VEH_07` | **Sport Coupe** | Unlockable / High-speed finale chase | High-power RWD, slick in monsoon rain |

---

## 5. Weapons, Gadgets & Investigation Tools

- **Sidearms:** Standard 9mm Pistol, Suppressed Tactical 9mm, Heavy Revolver.
- **Long Guns:** Compact SMG, Tactical Pump Shotgun, Carbine Rifle (burst/semi).
- **Non-Lethal / Stealth:** Chokehold (animation), Distraction Coin/Bolt, Flashbang/Smoke grenade.
- **Investigation Tools:**
  - **Encrypted Smartphone** (Camera with 1x–6x zoom, Voice Recorder, SMS/Call app, GPS Map).
  - **Signal Tracker / Bug** (placeable on vehicles or conference tables).
  - **Lockpick Kit** (mini-interaction for restricted doors).
  - **Burner Keycard Cloner** (late-campaign unlock for Police HQ / Tower).

---

## 6. Shaders, VFX & Weather Assets

- **Wetness Master Shader (`.gdshader`):** Driven by global shader uniform `global_wetness` — darkens albedo, lowers roughness, blends animated rain-ripple normal maps on horizontal surfaces (`normal.y > 0.7`), accumulates shallow puddle reflections.
- **Monsoon Rain Particles:** GPU-accelerated camera-attached rain streaks + ground splash rings + vehicle tire water spray + roof drip lines.
- **Muzzle Flash / Tracers / Sparks / Concrete Debris / Glass Shatter** (pooled `GPUParticles3D`).
- **Lightning Flash Controller:** Random storm intervals illuminating clouds + brief `DirectionalLight3D` spike + delayed thunder crack.

---

## 7. Audio Inventory

- **Ambience Layers (Dynamic Crossfade):** Distant traffic hum, harbour foghorn, commuter train rumble, bazaar/alley chatter, club muffled bass (low-pass filtered outside), rain intensity stems (light drizzle / downpour / storm wind).
- **Material-Specific Rain Occlusion:** Rain on corrugated tin, rain on concrete awning, rain on car windshield, dry interior silence.
- **Foley & Gameplay:** Wet vs. dry footsteps, crouch/cover cloth rustle, weapon firing (suppressed/unsuppressed + interior reverb tail), casings, reloads, vehicle engine RPM loops, tire screech (wet/dry), sirens, phone camera shutter, recorder beep, UI clicks.
- **Music Score (Adaptive Stems):** Tense ambient investigation pulse, undercover paranoia drone, percussive stealth motif, high-energy chase/combat drums.
