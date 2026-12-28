# THE LAST INFORMANT — Asset Inventory & Budgets

**Version:** 2.0 (Revised — User-Supplied Pipeline + Proxy Wrappers)  
**Contract Reference:** Every filename, directory path, pivot, skeleton bone, blendshape, PBR map, and audio spec MUST follow **`docs/ASSET_CONTRACT.md`** (strict lowercase `snake_case`).  
**Swap Status:** All assets start as `Proxy` (greybox primitives / wrapper scenes under `scenes/wrappers/`) and swap to `Final` user-supplied assets with zero C# rewrites.

---

## 1. Global Performance Budgets

| Asset Category | LOD0 Tris | LOD1 Tris | LOD2 / HLOD | Max Texture Res | Max VRAM Target |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Hero Character (Player / Key NPC) | 25k – 35k | 12k | 4k | `2048²` | 24 MB each |
| Crowd / Generic NPC | 8k – 12k | 4k | 1.2k | `1024²` atlas | 4 MB each |
| Hero Drivable Vehicle | 28k – 40k | 12k | 3k | `2048²` body / `1024²` int. | 20 MB each |
| Traffic / Background Vehicle | 6k – 10k | 3k | 800 | `512²–1024²` shared | 2 MB each |
| Modular Building Kit Piece | 400 – 2,500 | 200 – 800 | Merged block | `2048²` trim sheet | Shared trims |
| Weapon (1st/3rd Person) | 6k – 12k | 2.5k | 600 | `1024²–2048²` | 8 MB each |
| Small Props / Evidence | 150 – 1,500 | 80 – 500 | Culled >80m | `512²–1024²` atlas | Shared |

---

## 2. District 1 Signature Locations (`loc_01` – `loc_09`)

| ID | Asset Folder | Cell | Streaming Mode | Status |
| :--- | :--- | :--- | :--- | :--- |
| `loc_01` | `loc_01_police_hq` | `(1, 0)` | Portal Sub-Scene | `Proxy` |
| `loc_02` | `loc_02_kala_chawl` | `(0, 1)` | Seamless Exterior + Small Interiors | `Proxy` |
| `loc_03` | `loc_03_container_port` | `(0, 2)` | Seamless Exterior + Warehouse Sub-Scenes | `Proxy` |
| `loc_04` | `loc_04_club_velvet` | `(1, 1)` | Portal Sub-Scene | `Proxy` |
| `loc_05` | `loc_05_vardhan_tower` | `(2, 0)` | Portal Sub-Scene (Lobby + P1–P3 Garage) | `Proxy` |
| `loc_06` | `loc_06_metro_viaduct` | `(1, 2)` | Seamless Exterior | `Proxy` |
| `loc_07` | `loc_07_safehouse_a` | `(0, 1)` | Portal Sub-Scene | `Proxy` |
| `loc_08` | `loc_08_safehouse_b` | `(0, 2)` | Portal Sub-Scene | `Proxy` |
| `loc_09` | `loc_09_safehouse_c` | `(2, 1)` | Portal Sub-Scene | `Proxy` |

---

## 3. Characters & Systemic Disguises

### 3.1 Named Cast (`assets/characters/hero/` & `named/`)
| ID | Folder | Role | Status |
| :--- | :--- | :--- | :--- |
| `chr_arjun_rao` | `chr_arjun_rao/` | Protagonist ("Ravi Mehta") | `Proxy` |
| `chr_vikram_deshmukh` | `chr_vikram_deshmukh/` | Missing police handler | `Proxy` |
| `chr_suresh_vardhan` | `chr_suresh_vardhan/` | Syndicate boss | `Proxy` |
| `chr_rohan_vardhan` | `chr_rohan_vardhan/` | Enforcer & heir | `Proxy` |
| `chr_meera_nair` | `chr_meera_nair/` | Investigative journalist | `Proxy` |
| `chr_devika_kulkarni` | `chr_devika_kulkarni/` | ACP / Anti-Corruption lead | `Proxy` |
| `chr_kabir_sheikh` | `chr_kabir_sheikh/` | Dockland fixer & mechanic | `Proxy` |
| `chr_sameer_joshi` | `chr_sameer_joshi/` | Underground clinic doctor | `Proxy` |

### 3.2 Disguise Outfits (`assets/characters/outfits/`)
`out_streetwear.glb` · `out_dockworker.glb` · `out_club_staff.glb` · `out_maintenance.glb` · `out_police_constable.glb` · `out_syndicate_courier.glb` (all `Proxy`).

---

## 4. Vehicles (`assets/vehicles/`)

`veh_compact_hatchback` (FWD) · `veh_executive_sedan` (RWD) · `veh_heavy_suv` (AWD) · `veh_delivery_van` (Heavy RWD) · `veh_auto_rickshaw` (3-wheeler, Chawl-compatible) · `veh_police_interceptor` (AWD + lightbar) · `veh_sport_coupe` (High-power RWD). All `Proxy`.

---

## 5. Weapons, Gadgets & Investigation Tools (`assets/weapons/`)

`wpn_pistol_9mm` · `wpn_pistol_suppressed` · `wpn_revolver_heavy` · `wpn_smg_compact` · `wpn_shotgun_pump` · `wpn_carbine_rifle` + Phone Camera / Voice Recorder / Signal Tracker / Lockpick / Keycard Cloner. All `Proxy`.

---

## 6. Shaders, VFX & Audio

- **Shaders:** `mat_wetness_master.gdshader` (with `wetness_scale = 0.0` interior override), `fx_rain_streaks.gdshader` (with occlusion volume culling).
- **Audio:** Strict mono `.wav` for 3D spatialized SFX, mono `.ogg` for `vo_*.ogg`, stereo `.ogg` for ambience loops & music stems (exact specs in `docs/ASSET_CONTRACT.md` §6).
- **Delivery Schedule:** See `docs/ASSET_CONTRACT.md` §8 for the exact **Per-Phase Asset Checklist**.
