# Game Design — Project Freedom

## 1. Core Gameplay Loop
1. Player launches offline without login/account -> **Main Menu**.
2. Player chooses **Continue Game** (only if valid save exists), **New Game**, **Free Roam**, **Racing**, **Combat**, **Challenges**, or **Garage**.
3. In **Open World** (`OpenWorld.unity`), player explores 500 × 500 m across 5 districts on foot or in vehicles, discovers `MissionBeacon`s, collects `CollectibleShard`s, drives stunt ramps, or practices on the shooting range.
4. Completing races, combat modes, and missions awards **Credits** and **XP** (idempotently by event ID), unlocking new vehicles, weapons, paint colors, outfits, and achievements.
5. **Garage & Customization** (`Garage.unity`) allows equipping, purchasing, painting, and upgrading owned items.
6. Local JSON save persists automatically after milestones and app pause/quit.

## 2. World Layout (500 × 500 m, `x, z ∈ [-250, 250]`)
- **Recreational Hub (Center `0, 0`):** Safe player spawn, 4 shooting range target lanes, 4 driving tutorial gates, agility obstacles, parked `Horizon GT-4`.
- **Urban District (NW `-130, 120`):** City street grid, multi-height buildings, delivery drop-off zone, parked `Vortex Apex`.
- **Industrial District (NE `130, 120`):** Warehouses, dockyard precision parking bays, combat arena relay.
- **Countryside (SW `-130, -120`):** Stylized trees, rural checkpoint rush route.
- **Rocky Desert (SE `130, -120`):** 4 angled stunt ramps, off-road rally terrain, parked `Dune Striker X`.

## 3. Vehicles & Racing
- **Vehicles (`GameCatalog`):** `veh_sedan` (Horizon GT-4, 115 km/h), `veh_sports` (Vortex Apex, 152 km/h, 500 CR), `veh_buggy` (Dune Striker X, 126 km/h, 0.96 off-road grip, 450 CR). Each supports Upgrade Tiers 0–3.
- **Race Modes (`RaceModeType`):** Circuit (multi-lap), Sprint, Time Trial (Gold ≤ 45s / Silver ≤ 60s / Bronze ≤ 80s), Off-Road.
- **Tracks (`RacingArena.unity`):** `Track_CityCircuit`, `Track_HighwaySprint`, `Track_RedrockOffroad`.
- **Rules:** Sequential checkpoint enforcement (`RaceProgressTracker`), false-start lock during `3..2..1..GO!`, wrong-direction detection, and AI racers (`RacingAIController`) with Easy/Medium/Hard difficulty & personalities.

## 4. Stylized Blaster Combat
- **Blasters (`WeaponStats`):** `wpn_standard` (Arc Carbine, 25 dmg), `wpn_rapid` (Pulse Repeater, 14 dmg, fast ROF, 300 CR), `wpn_precision` (Vector Rail, 55 dmg, 120m range, 450 CR).
- **Modes (`CombatModeType`):** Target Challenge (stationary & moving dummies), Free-for-All, Survival (3 escalating waves with mid-wave shield/HP recovery), Arena Challenge.
- **Bot AI (`EnemyAIController`):** Local FSM (`Patrol`, `Chase`, `Attack`, `Reload`, `Retreat`, `Defeated`) with raycast line-of-sight (bots cannot see through walls) and difficulty scaling.

## 5. Catalog of 14 Challenges (`MissionCatalog`)
1. `mis_01_drive_tutorial` — Horizon License Run (Recreational Zone)
2. `mis_02_city_circuit` — Metro District Circuit (Urban District)
3. `mis_03_highway_sprint` — Coastal Highway Sprint (Countryside)
4. `mis_04_offroad_rally` — Redrock Off-Road Rally (Rocky Desert)
5. `mis_05_timed_delivery` — Express Cargo Drop (Industrial District)
6. `mis_06_precision_park` — Dockyard Precision Park (Industrial District)
7. `mis_07_stunt_ramps` — Canyon Ramp Airtime (Rocky Desert)
8. `mis_08_checkpoint_rush` — Rural Checkpoint Rush (Countryside)
9. `mis_09_target_practice` — Range Calibration (Recreational Zone)
10. `mis_10_combat_arena` — Warehouse Bot Skirmish (Industrial District)
11. `mis_11_robot_survival` — Steel Wave Survival (Industrial District)
12. `mis_12_hidden_beacons` — Valley Data Shards (Open World)
13. `mis_13_obstacle_course` — Proving Grounds Agility (Recreational Zone)
14. `mis_14_combined_ops` — Operation Horizon Relay (Cross-District)
