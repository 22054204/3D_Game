# Changelog

## 0.13.1 / Traffic patch verified for Windows and Android

The Windows ZIP and Android code 7 APK share player source 72bb7f1. A practice board blocked southbound traffic. Moving it to the practice pad restored the route. Two West Avenue commuters now park at night and wait for a gap before merging in the morning. The release includes dynamic collisions, repeat damage, adaptive driving lessons, protected crossings, Valley Patrol, weather and the canal loop.

## 0.13.1 / West Avenue evening parking

Two commuters now pull into marked bays after 20:00 and wait for traffic to clear after 06:00. They use actual steering throughout. Includes the 5f9fe14 southern lane fix and the two-bay packaged audit.

## 0.13.0 / Southbound lane fix after packaging

A practice board occupied the southbound lane near (-4,-22). Re-spaced the four stands on the adjacent pad for both generated and existing scenes. This source update follows packaged a4af7b8.

## 0.13.0 / Windows and Android city preview

Archived 0.13.0 code 6 for Windows and Android from a4af7b8. New street physics, commuters, patrol alerts, crossing pedestrians, adjustable day and weather, and the west canal are playable offline. See Docs/PLAYING_0.13.md and the 35-image gallery.

## 0.13.0 / Packaged city verified on Windows

Windows 0.13.0 at a4af7b8 passed the packaged route. Inspect 35 captures in Builds/Archive/v0.13.0/Windows-evidence/index.html. Matching source and seven test XML files are in the same versioned archive.

## 0.13.0 / Waterfront, weather and lighting

Added the west canal loop with a market, minimap roads, two driveable bridges, flowing surface, shallows and spray. The valley now cycles through day and night with a local rain effect, wet-road grip, rain ambience, automatic lights and saved time and weather preferences. Extended packaged city captures.

## 0.13.0 / Valley Patrol and alerts

Added the Valley Patrol post, officer, two marked cars, original siren, three alert levels, staged dispatch, search and automatic release with a single wallet-capped fine. Traffic and scenery contacts and civilian hits report incidents. Residents have stable IDs.

## 0.13.0 / Plaza signals and street routines

Six commuter cars now circulate across connected roads. Added traffic signals, a protected crossing phase, ten visitors, bench seating, fleeing, impact reactions and recovery.

## 0.13.0 / Traffic contact physics and adaptive lesson

Dynamic commuters follow closed road loops, slow for obstacles and coast briefly on impact. Repeated contacts have separate damage windows per collider. Vehicle impulse limits loss. Paired dipped beams replace the bright spot and lesson prompts follow selected keys, joystick side and pedal icons.

## 0.12.0 / Windows and Android preview verified

Packaged the Phase 1 changes from 8f95afc for Windows and Android. The previous stable build remains in Builds/Archive/v0.11.0. See Docs/ROADMAP.md for the active checklist, Docs/PLAYING_0.12.md for controls and Builds/Archive/v0.12.0/Windows-evidence/index.html for 31 local captures.

## 0.12.0 / Windows player verified

Windows build from 8f95afc passed its packaged audit. Browse the 31 screenshots in Builds/Archive/v0.12.0/Windows-evidence/index.html. TouchDrive, Crests, StreetImpact and AfterImpact were reviewed visually.

## 0.12.0 / Touch controls and display preferences

Added independent finger capture, touch cancellation on pause and lost focus, mirrored steering and walking, context-sensitive entry and repair, a vehicle condition readout, headlight and horn buttons, and directional icons. Windows restores a saved display mode at startup unless a command-line override is present. Driving keys can be changed with duplicate and reserved letter checks. Added Windows street captures and legacy settings coverage.

## 0.12.0 / Street impacts and mission signs

Replaced the 14 visible start cylinders with floating category signs and landing rings, moving starts clear of the main lanes. Removed duplicate post and fence colliders. Lamps, benches, bins, signs, barriers, selected young trees and fence sections release under different loads. Normal impact speed and vehicle toughness govern damage. Added capped sparks, dust, smoke, lamp spill, headlights and a free 2.5 second stationary repair. See Docs/PLAYING_0.12.md and Docs/ROADMAP.md.

## 0.11.0 / Offline test release / 14 December 2026

Released the grouped 0.11.0 offline test pair from 4d00e17. The change set covers the acceleration camera, collision responses, visitors, connected roads and minimap, exploration credits, Garage, all 18 cars and the Club 17 driver. The earlier source changes for beacon previews, race turns and bot sidesteps are included. See Docs/PLAYING_0.11.md. Archived the 27-image Windows review, metrics, grouped tests, source and APK inspection under Builds/Archive/v0.11.0.

## 0.11.0 / Windows review and trim corrections

The f056369 Windows audit verified all 18 previews, a 180 CR purchase, plaza delivery, 75 CR token pickup, saved training credit and five race gates. Captured frames showed reversed suit and token inscriptions and a floating pickup bar. Corrected the geometry on both faces and tied the bar to the actual cab roof.

## 0.11.0 / Club 17 and valley economy

18 original vehicles across nine classes. Preserved the original three ids, prices, upgrades and local credit ledger. The Garage now displays costs, ownership and the equipped car. Buy once and equip for the plaza and starting grid. A dozen gold tokens pay 1,200 CR in total. Loose ground changes grip and acceleration. Toughness affects recovery from impacts. The original Club 17 driver has a race suit, gloves, boots, swept hair, visor, movement-based stride and turn lean. See Docs/PLAYING_0.11.md.

## 0.11.0 / Driving and street contact

Resumed 9bbeecc from manual feedback. Follow the interpolated vehicle pivot with a damped chase arm. Added physical trunks, lamps, fence, breakaway benches, traffic hulls, yielding pedestrians, continuous vehicle collision detection, perimeter lanes and district connectors shared with the minimap. Removed raised road collision seams.

## 0.10.0 / Source after release / combat movement

Opponents now keep facing the player while stepping sideways. Patrol restores navigation steering. New opponents receive a difficulty-based reaction window even on the first frame. The fallback animation follows actual travel instead of a stationary pose. The separate source checkpoint 05eac41 added beacon terms, corrected menu separators, turn cues and finish-aware rival driving.

## 0.10.0 / Source after release / beacon previews and race turns

Free Roam now previews the nearest challenge, distance, first or replay reward and entry action before contact, up to 12 m on foot and 28 m in a vehicle. Fixed the two corrupted separators. A shared route rule tells rivals and the HUD when another lap follows. Drivers see upcoming turns and a finish cue. Rivals no longer brake for a fictitious turn back to gate one at the finish.

## 0.10.0 / Archived offline test release, 14 December 2026

Archived the revised Windows and Android players and matching source from 19cb87f, plus 40 images, metrics, test logs, instructions and offline credits. Keep the earlier Windows review candidate, 0.9.1 players and player saves intact.

## 0.10.0 / Player review fixes

Reframed the Garage and on-foot cameras, moved turns off the car, coloured sleeves to match outfits, fitted the menu artwork, detailed shop fronts and rear lights, added ramp markings and solid farm buildings. The smoke check now requires a complete, saved license run from the hub.

## 0.10.0 / Integrated valley and driving lesson

Dressed all five districts, tracks, combat arena and garage at runtime. Added procedural skies and paving, quality-scaled foliage, walkers, decorative traffic, race directions, a seven-step skippable lesson, audio and camera controls, cornering assistance and mobile HUD spacing. Expanded the packaged audit and wrote Docs/PLAYING_0.10.md.

## 0.10.0 / Character and vehicle checkpoint

Added procedural articulated characters, three vehicle bodies with alloy wheels and lights, camera framing and steering response. Reused the existing prefab collision geometry.

## 0.10.0 / Audio and grid checkpoint

The owner confirmed the 0.9.1 features they tried now work and resumed development. Earlier P0 holds below are historical. Added Sunset Valley startup, live scene progress, redesigned menu with icons, six mixer sliders, settings migration, district ambience, footsteps and vehicle cues. Electric Dreams and Twilight Echo stream locally with crossfades. See THIRD_PARTY_NOTICES.md for credits. Separated rival launch lanes.

All notable changes to **Project Freedom (`3D_Game`)** are documented in this file.

## 0.9.1 input fix · 2026-12-13

0.9.1 selects Input System Package (New) only (activeInputHandler 1). A pre-build guard rejects the legacy and mixed configurations. The runtime keeps the package defaults for mouse, keyboard and touch. The generator never set the backend and creates no competing UI module. Changes also cover focus in menus and dialogs, cursor capture and release, blocked background controls, scroll selection, wide displays, touch state and input update order.

The 732d499 players failed manual testing on Windows and Android. New PlayMode coverage sends mouse, touch and keyboard state through the Input System and checks raycast targets and downstream outcomes. Use the testing guide for packaged acceptance.

The first Windows candidate (9a81151) accepted the same desktop Settings and Free Roam clicks that failed in 732d499. Audio status changed and the camera turned. Synthetic keys were inconclusive. A brief fire click could finish between frames. The follow-up consumes the fire press alongside held input and adds middle-click pause alongside Escape and gamepad Start. The combined regression run passed 21/21 including same-frame press and release (TestResults/P0-final/results.xml).

Use `Builds/Archive/ui-input-fix/` from Git `ac898b3fd265c8917739ccb79fcbc53b2ae88608`. Both players reuse the existing generated scenes. The package checks confirmed ARM64, Android 25/36, landscape, version 0.9.1 (2), no INTERNET permission and the same v2 debug signer as 732d499. The 21 targeted tests passed. Windows screenshots and logs are under `Windows-evidence/` in the release folder.

P0 remains open. Test 0.9.1 on a physical Windows keyboard and Android touchscreen using Docs/TESTING_GUIDE.md. Triage failures before resuming the roadmap.

## Unreleased · 2026-12-12

- Made the tutorial drive the nearest sedan through training gates. Driving challenges highlight a vehicle first. Fixed the combat map's district name and scale.
- Added an ordered cargo pickup and drop-off, low-speed parking checks and elevated ramp crossings at speed. Tested invalid approaches as well as completion.

## Player QA · 2026-12-12

- Packaged gameplay snapshot `732d499` for Windows and Android. Added a standalone ZIP audit for mission routing, capture, quality presets, saves and log checks.

## Gameplay snapshot 732d499 · 2026-12-12

- Replaced interchangeable relay gates with an ordered drive, four moving drone targets, on-foot core recovery and return. Added open gate markers, district shading, route lines, next-objective guidance and vehicle tracking.
- Added speed-dependent steering, chase camera recentering, rival checkpoint recovery and a stationary start grid. Staggered bot scanning and navigation updates and separated crowded arena spawns.
- Added touch sprint, crouch, camera and reset. Clear held inputs on pause, map and mode changes. Smoothed stride and engine feedback, respected the effects slider and removed double application of master volume.
- Restored Garage selections on re-entry and in gameplay. Isolated smoke saves. Added range, relay, rival physics, Garage, touch and standalone mode tests.

- Routed all five arena missions through one menu and beacon path. Added challenge timers, saved mission credit and unlocks, separate standalone rewards, reliable retry and clear failure results.
- Added PlayMode checks of both entry paths, reward amounts, saved progression, replay and failure handling.

- Fixed Restart Activity for active, failed and completed OpenWorld missions. Used gates return on the next attempt. Driving gates now require a player-driven vehicle and agility gates require the player on foot.
- Restored all six shards for each challenge attempt while keeping first-collection rewards and counts unique across saves.
- Isolated command-line PlayMode saves and added three physics regression tests. Movement tests now reuse an existing audio listener when available. All 15 PlayMode tests passed.

## [0.2.0-alpha] — 2026-12-12

- Fixed menu and Garage layout, added fog, procedural animation, collision audio, racing AI corner braking and a standalone five-scene smoke audit.
- Removed INTERNET from the final Android manifest via the custom launcher. Added automatic APK checks for offline permissions, package identity, SDK, ABI, landscape support, launcher and v2 signing.
- Archived the verified Windows ZIP and corrected Android APK locally. Preserved the original APK separately and recorded the existing Windows timings in the performance report.

## [0.1.0-alpha] — 2026-12-12
### Changed & Fixed
- Migrated project from `6000.0.40f1` to **Unity 6.3 LTS (`6000.3.30f1`)** with updated package manifest (`URP 17.3.0`, `InputSystem 1.20.1`, `AI.Navigation 2.0.17`, `Test Framework 1.6.0`, `uGUI 2.0.0`) and `AndroidApiLevel25`.
- Relocated `ProjectFreedom.Runtime.asmdef` to `Assets/Game/Scripts/`, qualified `UnityEngine.ShadowQuality`, added missing `ProjectFreedom.AI` import, and persisted `URP_Renderer.asset` across `URP_Low`, `URP_Medium`, `URP_High`.
- Split `MissionBeacon.cs`, `CollectibleShard.cs`, and `ObjectiveGate.cs` into standalone files to eliminate missing-script references in `OpenWorld.unity`.
- Synced `GameManager` state on direct scene load, added `GaragePortalTrigger.cs`, isolated active racing tracks in `RaceManager.cs`, added team/FFA hostility rules in `CombatActor.cs`/`EnemyAIController.cs`/`CombatArenaManager.cs`, added S-curve Sprint track + open checkpoint arches + district pads + FPS HUD readout.
- Preserved first playable builds in `Builds/Archive/v0.1-alpha/`:
  - Windows x64 ZIP (`35.51 MB`, 0 errors/warnings, standalone smoke-tested at 1280×720).
  - Android ARM64 APK (`31.88 MB`, `arm64-v8a`, `apksigner` v2 verified, 0 errors/warnings).
- Verified **7/7 EditMode** and **11/11 PlayMode** Unity tests passing.

## [0.1.0-source] — 2026-12-10
### Added
- Initialized private Git repository, Unity 6 LTS baseline, `ProjectFreedom.Domain` (7/7 Roslyn tests), `ProjectFreedom.Runtime`, `ProjectFreedom.Editor`, `BuildScripts/*`, and initial docs.
