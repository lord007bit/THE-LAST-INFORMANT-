# THE LAST INFORMANT — Asset Contract & Pipeline Specification

**Version:** 1.0 (Locked Pre-Production Standard)  
**Purpose:** Single source of truth governing every user-supplied 3D model, character rig, animation clip, texture set, and audio file integrated into **THE LAST INFORMANT**.  
**Rule:** Every entity in the game is wrapped in a C#-controlled prefab scene (`scenes/wrappers/*.tscn`). During development, all phases run on standardized greybox/procedural proxies. Dropping in final assets that conform to this contract requires **zero gameplay code rewrites**.

---

## 1. Strict Naming & Path Rules

- **Lowercase `snake_case` everywhere** — all directories, filenames, extensions, animation names, blendshape keys, and JSON references.
- Allowed characters: `a-z`, `0-9`, `_`, `.` (no spaces, hyphens, uppercase letters, or special characters).
- Reason: Prevents case-sensitivity failures between Linux CI runners and exported Godot `.pck` virtual filesystems on Windows.
- Example valid path: `assets/characters/hero/chr_arjun_rao/chr_arjun_rao.glb`
- Example **invalid** path: `assets/Characters/Hero/Arjun-Rao/ArjunRao.GLB`

---

## 2. Exact Directory Layout Under `assets/`

```text
assets/
├── characters/
│   ├── hero/
│   │   └── chr_arjun_rao/          # chr_arjun_rao.glb, textures, chr_arjun_rao_anims.glb
│   ├── named/
│   │   ├── chr_vikram_deshmukh/
│   │   ├── chr_suresh_vardhan/
│   │   ├── chr_rohan_vardhan/
│   │   ├── chr_meera_nair/
│   │   ├── chr_devika_kulkarni/
│   │   ├── chr_kabir_sheikh/
│   │   └── chr_sameer_joshi/
│   ├── crowds/
│   │   ├── chr_civ_male_01/
│   │   ├── chr_civ_female_01/
│   │   ├── chr_dockworker_01/
│   │   ├── chr_police_constable_01/
│   │   └── chr_syndicate_enforcer_01/
│   └── outfits/
│       ├── out_streetwear.glb
│       ├── out_dockworker.glb
│       ├── out_club_staff.glb
│       ├── out_maintenance.glb
│       ├── out_police_constable.glb
│       └── out_syndicate_courier.glb
├── vehicles/
│   ├── veh_compact_hatchback/      # veh_compact_hatchback.glb + wheel meshes + textures
│   ├── veh_executive_sedan/
│   ├── veh_heavy_suv/
│   ├── veh_delivery_van/
│   ├── veh_auto_rickshaw/
│   ├── veh_police_interceptor/
│   └── veh_sport_coupe/
├── weapons/
│   ├── wpn_pistol_9mm/
│   ├── wpn_pistol_suppressed/
│   ├── wpn_revolver_heavy/
│   ├── wpn_smg_compact/
│   ├── wpn_shotgun_pump/
│   └── wpn_carbine_rifle/
├── environment/
│   ├── district_01/
│   │   ├── loc_01_police_hq/
│   │   ├── loc_02_kala_chawl/
│   │   ├── loc_03_container_port/
│   │   ├── loc_04_club_velvet/
│   │   ├── loc_05_vardhan_tower/
│   │   ├── loc_06_metro_viaduct/
│   │   ├── loc_07_safehouse_a/
│   │   ├── loc_08_safehouse_b/
│   │   └── loc_09_safehouse_c/
│   ├── modular_kits/               # mod_concrete_*, mod_chawl_*, mod_port_*, mod_road_*
│   ├── props/                      # prp_cctv_cam.glb, prp_tea_stall.glb, prp_barrier.glb, etc.
│   └── outer_world/                # ow_skyline_proxy.glb, ow_lighthouse.glb
├── textures/
│   ├── trim_sheets/                # tex_concrete_rain_*, tex_chawl_plaster_*, tex_asphalt_wet_*
│   ├── decals/                     # dcl_puddle_mask.png, dcl_sign_*.png
│   └── ui/                         # ui_icon_*.png, ui_map_district_01.png
├── audio/
│   ├── sfx/
│   │   ├── weapons/                # sfx_wpn_pistol_shot_01.wav
│   │   ├── footsteps/              # sfx_step_wet_concrete_01.wav
│   │   ├── vehicles/               # sfx_veh_engine_sedan_loop.wav
│   │   └── foley/                  # sfx_ui_phone_shutter.wav
│   ├── ambience/                   # amb_rain_downpour_loop.ogg, amb_harbour_horn.ogg
│   ├── music/                      # mus_investigation_stem.ogg, mus_chase_stem.ogg
│   └── voice/
│       └── en/                     # vo_m01_001_arjun.ogg
└── shaders/                        # mat_wetness_master.gdshader, fx_rain_streaks.gdshader
```

---

## 3. Coordinate, Scale & Pivot Rules

| Rule | Standard |
| :--- | :--- |
| **Scale** | `1.0 unit = 1.0 meter` (apply all transforms `Scale = (1, 1, 1)` before export) |
| **Up Axis** | `Y-up` |
| **Forward Axis** | `-Z forward` (standard Godot 4 forward direction) |
| **Character Pivot** | World origin `(0, 0, 0)` centered **between both feet on the floor** |
| **Vehicle Pivot** | `(0, 0, 0)` at **ground contact center** between all 4 wheels; separate child nodes `wheel_fl`, `wheel_fr`, `wheel_rl`, `wheel_rr` centered at each wheel axle |
| **Weapon Pivot** | Origin at **primary grip hand attachment point**; child `Marker3D`/Empty node named `muzzle_point` facing `-Z` |
| **Door Pivot** | Origin at the **hinge edge on the floor** (rotates cleanly around `Y`) |
| **Props / Evidence** | Origin at **bottom-center resting surface** |

---

## 4. Rigging, Skeleton & Animation Standards

### 4.1 Humanoid Skeleton Bone Map (`lower_snake_case`)
All characters share a single humanoid rig compatible with Godot's `Skeleton3D`:
- **Root / Core:** `root`, `hips`, `spine_01`, `spine_02`, `chest`, `neck`, `head`
- **Arms (L/R):** `shoulder_l/r`, `upper_arm_l/r`, `lower_arm_l/r`, `hand_l/r` (plus optional `weapon_socket_r`)
- **Legs (L/R):** `upper_leg_l/r`, `lower_leg_l/r`, `foot_l/r`, `toes_l/r`
- **Facial Rig:** Blendshapes on the head mesh using exact keys:
  - `expr_neutral`, `expr_tense`, `expr_angry`, `expr_fear`, `expr_smirk`, `expr_sad`, `expr_surprised`
  - `viseme_aa`, `viseme_ee`, `viseme_oo`, `viseme_m`, `blink_l`, `blink_r`

### 4.2 Root-Motion vs. In-Place Locomotion
- **In-Place (Required default):** All standard locomotion clips (`idle`, `walk`, `run`, `sprint`, `crouch_idle`, `crouch_walk`, `aim_walk`) MUST be exported **in-place** (hips locked on horizontal X/Z). Godot C# `CharacterBody3D` drives velocity.
- **Root-Motion Allowed (Optional tagged):** Vaulting, cover-roll, and melee takedown clips may include root displacement if exported with suffix `_rm`.

### 4.3 Required Animation Clips per Archetype
- **Hero & Combat NPCs:** `idle`, `walk`, `run`, `sprint`, `crouch_idle`, `crouch_walk`, `cover_idle_l`, `cover_idle_r`, `cover_peek_l`, `cover_peek_r`, `aim_pistol`, `fire_pistol`, `reload_pistol`, `aim_rifle`, `fire_rifle`, `reload_rifle`, `takedown_stealth`, `hit_react_f`, `death_01`, `talk_idle`, `phone_hold`.
- **Civilians:** `idle`, `walk`, `run_flee`, `rain_cover_idle`, `sit_bench`, `talk_gesture`.

---

## 5. Mesh & Texture Standards

- **Mesh Format:** Binary `glTF 2.0` (`.glb`) — single file per asset, triangulated or clean quads, smooth normals + tangents exported.
- **Collision Meshes:** Do **NOT** bake dense render meshes as colliders. Optionally include a low-poly sibling mesh suffixed `_colonly` (auto-detected by Godot importer).
- **PBR Texture Packing (Mandatory):**
  - `*_albedo.png` (sRGB, base color)
  - `*_normal.png` (Linear, OpenGL tangent-space normal `+Y`)
  - `*_orm.png` (Linear, packed channels: **R = Ambient Occlusion**, **G = Roughness**, **B = Metallic**)
  - `*_emission.png` (optional, sRGB)
- **Max Resolutions:**
  - Hero characters & hero vehicles: `2048 × 2048`
  - Modular building trim sheets & weapons: `2048 × 2048` (weapons `1024–2048`)
  - Crowd NPCs, background vehicles, street props: `512 × 512` to `1024 × 1024`
  - UI icons: `256 × 256` to `512 × 512`

---

## 6. Audio Standards

| Category | Format | Sample Rate | Channels | Max Peak |
| :--- | :--- | :--- | :--- | :--- |
| **3D Spatialized SFX** (gunshots, footsteps, doors, sirens, vehicle engines) | `.wav` (16-bit PCM) | `44.1 kHz` or `48 kHz` | **Mono (Mandatory for 3D panning)** | `-3 dBFS` |
| **Dialogue / Voice Clips** (`vo_*.ogg`) | `.ogg` (Vorbis q6+) | `44.1 kHz` | **Mono** | `-3 dBFS` |
| **Ambience Loops** (rain, harbour, city hum, club bass) | `.ogg` | `44.1 kHz` | Stereo (seamless loop) | `-6 dBFS` |
| **Music Stems** | `.ogg` | `44.1 kHz` | Stereo (bar-aligned loops) | `-6 dBFS` |
| **UI Clicks / Phone Beeps** | `.wav` | `44.1 kHz` | Stereo or Mono | `-6 dBFS` |

---

## 7. Wrapper Scene Architecture (Proxy-to-Final Swap)

Every asset is mounted inside a standardized Godot scene under `scenes/wrappers/`:
- `scenes/wrappers/characters/character_visual_rig.tscn` — holds a `ModelRoot` slot pointing to either a greybox capsule/dummy or final `.glb`, plus standardized `AnimationPlayer`, `Skeleton3D`, `weapon_socket_r`, and `head_anchor`.
- `scenes/wrappers/vehicles/vehicle_visual_rig.tscn` — holds `ChassisMesh` + 4 `WheelNodes` + headlight/taillight anchors.
- `scenes/wrappers/weapons/weapon_visual_rig.tscn` — holds `WeaponMesh` + `muzzle_point`.

**Swapping a proxy for a final user asset** only updates the `.glb` path inside the wrapper scene (or runs the automated Phase 0B `asset_contract_validator`). Zero C# code changes required.

---

## 8. Per-Phase Asset Checklist (User-Supplied Schedule)

| Phase | Required User Assets | Fallback If Not Ready |
| :--- | :--- | :--- |
| **0A / 0B** | None required (tooling & CI proof only). | Procedural primitives |
| **1–2** | Optional `ui_logo_main.png` and rough District 1 layout notes. | Greybox blocks & UI shapes |
| **3** | Optional `chr_arjun_rao.glb` + core locomotion clips. | Greybox articulated capsule |
| **4** | Optional `veh_executive_sedan.glb`, `veh_heavy_suv.glb`, `veh_auto_rickshaw.glb`, basic rain/engine SFX. | Box-mesh vehicles with wheels |
| **5–6** | Optional 2–3 disguise outfits, `wpn_pistol_9mm.glb`, `wpn_pistol_suppressed.glb`, gunshot/footstep SFX. | Proxy meshes + synth SFX |
| **7** | Optional named cast for Act I (`Vikram`, `Suresh`, `Rohan`, `Kabir`) + Act I voice clips. | Tagged proxy rigs + timed subtitles |
| **8–9** | **Full final delivery:** All `loc_01`–`loc_09` kits, remaining cast/crowds, vehicles, weapons, PBR trim sheets, full voiceover, music stems, and final ambience. | Required before Phase 9 sign-off |
