# GTA Six: Vice Open World (`gtasix.openworld.game`) — Project Plan & Progress

> **How to use this file after AI token reset:**
> Open this file in your next session and tell the assistant:
> *"Continue from the next unchecked `[ ]` item in `PLAN.md`."*

---

## Phase 1: Core Engine, Open World & Gameplay (Built & Verified)
- [x] **Project Setup**: Kotlin Android app (`gtasix.openworld.game`, `minSdk = 26`, `compileSdk = 36`) using inbuilt Android libraries (`SurfaceView`, `Canvas`, `Material3`, `ViewBinding`).
- [x] **Game Engine & Physics**: `Math2D.kt`, `GameWorld.kt`, `GameRenderer.kt` with 60 FPS loop, AABB/circle collisions, radial explosion physics, and screen shake.
- [x] **Open World Map (`WorldMap.kt`)**:
  - [x] Vice Beach (sand, palm trees, beach umbrellas) & Vice Ocean (animated shoreline).
  - [x] Winding Vice River with 3 drivable bridges.
  - [x] Downtown roads, Vice City Bank (Heist Vault), Safehouse, Airport Runway & Helipad.
- [x] **Player & Swimming**: Virtual joystick movement, automatic swimming mode in River/Ocean with ripple particles.
- [x] **Guns & Destruction**: Pistol, SMG, Shotgun, RPG-7 + destructible crates, street lamps, palm trees, and chain-reacting explosive Fuel Barrels.
- [x] **Vehicles (Cars, Helicopter, Plane)**:
  - [x] Sports Car (`Vice GT`), Muscle Car (`Sabre V8`), `Heist Van`, `VCPD Cruiser`.
  - [x] `Buzzard Heli` (omnidirectional flight, spinning rotor, ground shadow, flies over buildings/water).
  - [x] `Vice Jet` Plane (runway acceleration, takeoff lift-off, high-speed flight).
- [x] **Police Chase AI (1–5 Stars)**: Wanted system, pursuing VCPD Cruisers, on-foot cops, and Police Helicopters at 3+ stars.
- [x] **Missions & Bank Heist**:
  - [x] Mission 1: *Vice Beach Patrol*
  - [x] Mission 2: *Vice Bank Heist* (Vault crack progress + 4-star Police Chase escape to Safehouse)
  - [x] Mission 3: *Skyfall Escape* (Airport Helicopter/Plane escape)
- [x] **HUD, Minimap & In-App Plan Page**: Top-left minimap radar, health/armor/cash/wanted stars HUD, and `PlanActivity` (`PLAN ✓` button).
- [x] **Play Console 3D Assets & Store Listing (`play_console/`)**:
  - [x] 3D App Icon (`512x512` PNG) & Feature Graphic (`1024x500` PNG).
  - [x] 4x 3D Gameplay Screenshots (`1920x1080` PNG): Bank Heist & Police Chase, Vice Beach & Swimming, Helicopter & Jet Flight, RPG & Destruction.
  - [x] Store Listing Title, Short/Full Description & Tags (`play_console/STORE_LISTING.md`).

- [x] **3D Third-Person OpenGL ES Engine (`engine3d/`)**:
  - [x] `GLSurfaceView` + OpenGL ES 2.0 shaders (`ShaderProgram.kt`), directional sunset lighting & atmospheric fog.
  - [x] Procedural 3D textures (`TextureGenerator.kt`): neon skyscraper windows, asphalt roads with dashed lines, shimmering ocean/river water, beach sand, grass.
  - [x] Third-person chase camera behind player, cars, helicopter, and jet plane + 3D buildings, bridges, palm trees, explosive barrels, and vehicles.
- [x] **Signed Play Store App Bundle**: `app/build/outputs/bundle/release/app-release.aab` signed with `release-keystore.jks`.

---

## Phase 2: Audio, Persistence, Shop, Traffic & Boats (Completed)
- [x] **Audio & Radio (`GameAudio.kt`)**: Inbuilt Android `AudioTrack` PCM synthesis for gunshots, explosions, cash pickups, and Vice Radio toggle.
- [x] **Save / Load Persistence (`SaveManager.kt`)**: Saves player Cash, Completed Missions, Weapon Damage Multiplier, and Armor upgrades via `SharedPreferences`.
- [x] **Weapon Shop & Garage (`SHOP` Button)**: In-game Ammu-Nation & Garage dialog to refill armor/HP, upgrade weapon damage (+25%), and spawn `Vice GT`, `Sea Shark` Jet Ski, or `Buzzard Helicopter`.
- [x] **Civilian NPCs & Traffic**: Ambient pedestrians on Vice Beach / Downtown sidewalks and AI traffic cars cruising on city roads.
- [x] **Boats & Jet Ski**: Drivable `Vice Speedboat` & `Sea Shark` Jet Ski on Vice River and Ocean with water wake physics.

---

## Phase 3: 10× Open World & HD Texture Expansion (v2.0.0 — Completed)
- [x] **10× Larger Open World (`12000×9600`)**: 7 horizontal avenues, 7 vertical boulevards, 7 river bridges, International Airport (`ATC TOWER` + `JET HANGAR` + runway), Downtown, Suburban Villas, Vice Beach & Ocean.
- [x] **1024×1024 Realistic PNG Textures (`assets/textures/`)**: `skyscraper_glass.png`, `brick_apartment.png`, `asphalt_road.png`, `ocean_water.png`, `beach_sand.png`, `city_grass.png`.
- [x] **Local Tactical Minimap & Distance Culling**: 3600×3600 player-centered radar window and 3D distance culling for locked 60 FPS.

## Phase 4: Unity 3D URP Migration (`UnityViceOpenWorld/`)
- [x] **Unity Project Scaffolded**: `UnityViceOpenWorld/` with `Packages/manifest.json` (URP), `ProjectSettings.asset` (`gtasix.openworld.game`, `versionCode 4`), C# gameplay scripts (`PlayerController3D.cs`, `VehicleController3D.cs`, `PoliceAndDestruction.cs`, `ViceCityRuntime.cs`), `Jackson.glb`, `.obj` car models, and `1024x1024` textures.
- [x] **Install Unity 6 (`6000.7.0f1`) Android Build Support & Build APK**: Installed `android`, `android-sdk-ndk-tools`, `android-open-jdk-17.0.21.1+2` via Unity CLI, generated `Assets/Scenes/MainCity.unity` + `Assets/Editor/BuildScript.cs`, built `Builds/ViceOpenWorld.apk` (35.4 MB), and verified live on Moto G62 5G (`ZD2229WKZ8`).
- [ ] **Polish HUD Anchoring, URP Bloom/ACES Post-Processing & Export Signed `.aab`**: Fix top-corner HUD pivot anchoring in `ViceCityRuntime.cs`, add URP Bloom/ACES Volume + high-detail `Jackson.glb` / vehicle prefabs, and export signed `.aab` using `app/release-keystore.jks`.
