# Project Freedom development checklist

Previous release 0.12.0 at 65fb8a0. Current release 0.13.0 at a4af7b8. Windows evidence fc2dacb. Android signature and ABI checked. See PROJECT_STATE.json for test paths, the packaged revision and the current step. The Git log identifies the newest commit. [x] denotes verified work, [~] denotes partial work, [ ] denotes pending work. Original offline content only. Windows and Android are the primary targets. Keep optional LAN play deferred.

## Handover

Archived 0.13.0 code 6 for Windows and Android from a4af7b8. New street physics, commuters, patrol alerts, crossing pedestrians, adjustable day and weather, and the west canal are playable offline. See Docs/PLAYING_0.13.md and the 35-image gallery. 17 distinct PlayMode cases passed on their latest runs. City-climate 6/6 and City-integrated 5/5 include the automated license driver, four physical gates, road tokens, weather settings, rain and light changes, both bridges, water drag, chase stability and pursuit recovery. Earlier City-patrol failed one brittle pedestrian lookup. City-search then passed 3/3 with stable IDs. See TestResults/City-*/results.xml. PowerShell 7.7 ran BuildScripts/Test-SaveUpgrade.ps1 with the verified Windows ZIP assemblies for 0.11.0, 0.12.0 and 0.13.0. Two synthetic profiles each passed two migration passes with unchanged progression, keys, audio, garage and reward claims. System.Text.Json carries the fields into the production domain migrator in memory. This does not test Unity JsonUtility or an OS-level device upgrade. Version 0.13.0 code 6 passed v2 verification with one debug signer, Android ARM64 IL2CPP, min SDK 25, target 36 and no INTERNET permission. Package ID com.projectfreedom.game and certificate SHA256 857bd9dec3c9d781f2f7d9cb5479f46c50f1d898c9bbd2daf13a44a2b15a34bf matched 0.12.0. All three archives passed CRC and music credit checks and have recorded SHA256 digests. Source ZIP comment matches a4af7b8068fed37a2b4f1f8b123f7f08f0da26b0.

Continue Phase 2. Run an accelerated multi-lap traffic test around the plaza and both return corridors. Log stopped durations, signal compliance, blocked turns and patrol rejoining before implementing safe rerouting and off-screen time-based traffic density. Keep the two patrols and validate the first driving lesson after each route change. Follow with pedestrian routines, district and weather expansion, then the original story and mission UI in Phase 3. See Docs/ROADMAP.md for Phases 4 to 8.

## Phase 1 release checklist

- [x] Preserve 0.11.0 and review the current player, saves, logs and tests.
- [x] Replace the 14 solid-looking mission markers while keeping their existing triggers.
- [x] Test speed-dependent street impacts, damage and recovery.
- [x] Stress-test the fallen object and particle caps during repeated pileups.
- [x] Test touch layout, simultaneous driving controls and desktop options.
- [x] Check display preference persistence, driving key remapping and legacy settings defaults.
- [x] Package the integrated changes and inspect actual player captures.
- [ ] Physical device acceptance, including sustained input and thermal performance.

## Full scope

The following requested features span several releases. Existing features listed here still need review against the upgraded goals.

# PHASE 1 — Fix existing bugs and controls

## 1. Cyan cylinders appearing on roads

During my manual Windows gameplay, I noticed large glowing cyan cylinders appearing in the middle of roads.

- [x] Investigate their actual purpose.
- [x] Remove the ugly placeholder appearance.
- [x] If they are mission markers, replace them with attractive floating icons, ground markers or holographic checkpoints.
- [x] Keep ordinary driving lanes clear.
- [x] Preserve their underlying functionality.
- [x] Ensure AI traffic does not collide with nonphysical mission markers.

## 2. Destructible streetlights and environmental physics

Improve interactions between vehicles and the environment.

- [x] Streetlight poles should bend, break or fall when hit with sufficient speed and impact force.
- [x] Low-speed collisions should produce natural resistance.
- [x] Broken streetlights should stop emitting light.
- [x] Trees should resist normal collisions but selected trees should be breakable or uprootable during sufficiently powerful impacts.
- [x] Benches, fences, signs, barriers, bins and other suitable props should have appropriate collision and destruction behavior.
- [~] Add collision sounds, debris, sparks and dust where appropriate.
- [x] Vehicle-to-vehicle collisions should feel natural.
- [~] Prevent vehicles and characters from clipping through solid objects.
- [x] Add vehicle damage, smoke, breakdown and repair mechanics.
- [x] Use pooled effects and limit active debris to maintain performance.

Verify that the previous acceleration camera-shake fix remains effective during sustained physical keyboard and mobile driving.

## 3. Mobile controls inspired by the attached Payback screenshots

Redesign the mobile gameplay controls using a professional, transparent, landscape-friendly HUD.

Driving controls:
- [x] Left and right steering arrows on the bottom-left.
- [x] Accelerator and brake/reverse buttons on the bottom-right.
- [x] Handbrake and boost buttons.
- [x] Enter/exit vehicle button.
- [~] Horn and headlight controls.
- [x] Camera-switch button.
- [ ] Combat button when supported by the current vehicle or game mode.
- [~] Speedometer, minimap, navigation, race position and lap information.

Walking controls:
- [x] Virtual joystick or directional controls on the left.
- [x] Camera movement by dragging on the right.
- [~] Sprint, jump, interaction, aim and combat buttons.
- [x] Context-sensitive vehicle entry button.
- [~] Health, shield and equipment indicators.

Technical requirements:
- [x] Support simultaneous multi-touch inputs.
- [x] Allow steering while accelerating, braking, boosting or performing other supported actions.
- [~] Prevent stuck inputs when touches are released, interrupted or cancelled.
- [x] Automatically switch HUD layouts between walking and driving.
- [~] Make button size, transparency, sensitivity and control layout configurable.
- [x] Support left-handed control layouts where practical.
- [~] Respect Android safe areas, notches and different aspect ratios.
- [x] Hide unnecessary mobile controls when playing with keyboard and mouse.
- [~] Preserve existing desktop controls and support configurable key bindings.

## 4. Fullscreen by default

Windows:
- [~] Fresh installations should launch in fullscreen by default.
- [x] Add Fullscreen, Borderless and Windowed display settings.
- [~] Support Alt+Enter where appropriate.
- [x] Persist the player's selected resolution and display mode.
- [~] Ensure all menus and HUD elements scale correctly.

Android:
- [~] Default to immersive landscape fullscreen.
- [~] Hide system navigation and status bars where supported.
- [~] Handle different resolutions, aspect ratios and display cutouts.
- [~] Ensure controls do not overlap or extend beyond the usable screen.

# PHASE 2 — Create a living open world

## 5. Pedestrians and citizens

Expand civilian AI with:
- [x] Walking, running, sitting and crossing roads.
- [~] Different original character appearances, outfits and animations.
- [x] Pedestrian crossings and sidewalk navigation.
- [~] Reactions to approaching vehicles, accidents, explosions and nearby combat.
- [~] Panic, fleeing, falling and non-graphic injury or defeat reactions.
- [x] Appropriate responses to vehicle collisions based on impact severity.
- [x] Recovery and respawning where appropriate.

Avoid pedestrians simply ignoring collisions or walking through vehicles and objects.

## 6. Traffic system

Introduce more believable city traffic:
- [x] Moving cars, SUVs, trucks and other suitable vehicles.
- [x] Traffic lights, intersections and pedestrian crossings.
- [~] Lane-following, stopping, turning and overtaking.
- [ ] Parking areas and parked vehicles.
- [~] Vehicle headlights and brake lights.
- [~] Horns, engine sounds and traffic ambience.
- [~] Accident avoidance and reasonable reactions to collisions.
- [ ] Different traffic densities depending on location and time of day.

Prevent traffic deadlocks, unnecessary spawning and excessive physics calculations.

## 7. Police and wanted-level system

Introduce an original police system inspired by open-world games.

- [x] Police patrol cars and officers.
- [x] Wanted levels that increase following in-game offences, including hitting pedestrians, dangerous collisions and property destruction.
- [x] Visible wanted-level indicators.
- [x] Police pursuit AI and sirens.
- [x] Escalating pursuit difficulty.
- [x] Search behavior when the player escapes immediate pursuit.
- [x] Wanted-level cooldown and escape conditions.
- [x] Arrest or mission-failure states.
- [x] Balanced penalties and recovery options.

Keep this entirely within fictional game mechanics and use original police models and branding.

## 8. Map expansion and environment

Improve existing districts and gradually expand the world with:
- [~] Modern city districts.
- [ ] Residential neighborhoods.
- [ ] Forests and countryside.
- [ ] Mountains and off-road trails.
- [ ] Industrial areas.
- [ ] Dedicated racing circuits.
- [~] Parks, shopping areas and garages.
- [~] Bridges, tunnels and highways.
- [~] Rivers, lakes and waterfront areas.

Ensure roads connect logically and do not end abruptly without a meaningful reason.

Improve buildings with windows, entrances, architectural details, pavement, signs, shops and nighttime lighting.

Reduce the current empty, repetitive, procedural appearance.

## 9. Water and greenery

Introduce visually attractive rivers, lakes and other suitable water features.

- [x] Animated flowing water.
- [x] Ripples, waves and shoreline effects.
- [~] Affordable reflections appropriate to each graphics preset.
- [x] Water interaction effects.
- [x] Bridges and routes around water.
- [ ] Swimming or water-based exploration where feasible.

Improve vegetation:
- [ ] More realistic trees and forests.
- [~] Grass, bushes, flowers and roadside greenery.
- [ ] Wind-based vegetation animation.
- [ ] Different vegetation across districts and seasons.
- [~] Efficient distance-based detail and rendering.

## 10. Dynamic weather, seasons and time

Add:
- [x] Day and night cycles.
- [~] Sunrise and sunset.
- [x] Automatic streetlights and vehicle headlights.
- [~] Clear weather, rain, thunderstorms, fog and snowfall.
- [ ] Spring, summer, autumn and winter.
- [ ] Seasonal vegetation and environmental changes.
- [x] Weather-dependent road appearance and vehicle handling.
- [~] Ambient sounds appropriate to weather and time.

Make these systems configurable and performance-friendly. Avoid expensive effects on Low graphics.

# PHASE 3 — Story mode and meaningful progression

## 11. Original story campaign

Create an original story campaign for Project Freedom with recurring characters, rivals, dialogue and interconnected missions.

Aim for at least 20 meaningful story missions across multiple chapters over successive development milestones.

Possible mission categories:
- [ ] Timed deliveries.
- [ ] Racing against rivals.
- [ ] Vehicle recovery.
- [ ] Exploration and collectible hunts.
- [ ] Escort missions.
- [ ] Chase and escape missions.
- [ ] Fictional combat against enemy AI.
- [ ] Off-road challenges.
- [ ] Rescue missions.
- [ ] Championship qualification and final competitions.

Avoid repetitive missions that simply change the destination.

Introduce story characters, short dialogue sequences and lightweight cinematic scenes where feasible.

## 12. Proper mission interface and lifecycle

When the player approaches or selects a mission, display a professional mission briefing popup containing:
- [ ] Mission title.
- [ ] Chapter and mission number.
- [ ] Story introduction.
- [ ] Objectives.
- [ ] Time limit where appropriate.
- [ ] Difficulty.
- [ ] Credit and XP rewards.
- [ ] Special unlockable rewards.
- [ ] Accept and Decline options.

When the player accepts:
- [ ] Start the mission and countdown where applicable.
- [ ] Display objectives and real-time progress.
- [ ] Provide navigation and destination guidance.
- [ ] Show remaining time clearly.
- [ ] Support multiple objective stages and mission checkpoints.

On mission failure:
- [ ] End the current mission.
- [ ] Display a clear Mission Failed screen and reason.
- [ ] Provide Retry Mission, Restart Checkpoint and Return to Free Roam options.
- [ ] Do not unnecessarily terminate the entire application or erase saved progression.

On mission success:
- [ ] Display Congratulations / Mission Passed.
- [ ] Show earned credits, XP, stars, trophies and unlocked items.
- [ ] Save progression automatically.
- [ ] Introduce the next mission and its objectives when unlocked.
- [ ] Offer Continue to Next Mission or Return to Free Roam.

Prevent duplicate reward exploits and preserve mission progress across game restarts.

# PHASE 4 — Major racing upgrade

## 13. Racing modes

Expand the current racing section with:
- [ ] Street racing.
- [ ] Circuit racing.
- [ ] Drag racing.
- [ ] Drift competitions.
- [ ] Off-road racing.
- [ ] Time trials.
- [ ] Elimination racing.
- [ ] Fictional vehicle combat racing.
- [ ] Demolition derbies.
- [ ] Multi-race championships.

Improve racing AI:
- [ ] Different driving styles and personalities.
- [ ] Easy, Medium, Hard and Expert difficulty levels.
- [ ] Overtaking, braking before corners and collision recovery.
- [ ] Competitive but fair racing.
- [ ] Proper checkpoint and lap validation.
- [ ] Reliable race completion.

Support approximately 8–16 racers where device performance permits, with scalable opponent counts for weaker devices.

## 14. Professional racing presentation

Add:
- [ ] Starting grid and countdown.
- [ ] Opponent names and position indicators.
- [ ] Live leaderboard.
- [ ] Lap counters and lap times.
- [ ] Upcoming turn and checkpoint guidance.
- [ ] Finish-line effects.
- [ ] Results screens and podium celebrations.
- [ ] Personal best records.
- [ ] Championship standings.
- [ ] Credits, XP, trophies and vehicle unlocks.

Make racing visually exciting through controlled motion effects, engine audio, brake lights, tire smoke, skid marks and collision feedback.

Do not reintroduce uncontrolled camera shaking.

# PHASE 5 — Garage, cars, clothing and economy

## 15. Improve the existing 18 vehicles

The current cars remain too simplistic. Improve their actual 3D models using the previously attached sports car, luxury car and off-road vehicle references.

Include original designs inspired by:
- [ ] Sports cars and supercars.
- [ ] Hypercars.
- [ ] Muscle cars.
- [ ] Luxury sedans.
- [ ] Luxury SUVs.
- [ ] Off-road SUVs.
- [ ] Pickup trucks.
- [ ] Formula-style racing vehicles.
- [ ] Rally vehicles.

Improve actual meshes and materials, not just paint colors:
- [ ] Body curves and recognizable silhouettes.
- [ ] Wheels, rims and tires.
- [ ] Windows and interiors.
- [ ] Headlights and taillights.
- [ ] Spoilers, exhausts and body kits.
- [ ] Metallic paint and affordable reflections.
- [ ] Suspension and wheel animation.
- [ ] Distinct engine sounds.

Retain at least 18 genuinely different purchasable vehicles and expand the collection over time.

Give each vehicle different performance characteristics, handling, durability, acceleration and off-road abilities.

## 16. Garage and vehicle customization

Improve the existing garage with:
- [ ] Rotatable 3D vehicle previews.
- [ ] Vehicle categories and filtering.
- [ ] Price and performance comparisons.
- [ ] Owned and locked indicators.
- [ ] Test drives.
- [ ] Paint customization.
- [ ] Wheel customization.
- [ ] Engine, handling, brakes, boost and durability upgrades.
- [ ] Repair and restoration.
- [ ] Rare and legendary vehicles.
- [ ] Purchase confirmation and insufficient-credit feedback.

Purchased cars must be usable in appropriate gameplay modes, not only displayed in the garage.

## 17. Economy and rewards

Extend the existing persistent credit system.

Players should earn credits through:
- [ ] Story missions.
- [ ] Racing and championships.
- [ ] Exploration.
- [ ] Achievements.
- [ ] Optional challenges.
- [ ] Collectible tokens and hidden treasures.

Players should spend credits on:
- [ ] Vehicles.
- [ ] Vehicle upgrades.
- [ ] Repairs.
- [ ] Clothing.
- [ ] Accessories.
- [ ] Character customization.
- [ ] Other meaningful gameplay items.

Add a rare collectible currency if useful for special unlocks, but keep everything earnable through offline gameplay.

No real-money purchases, gambling mechanics, paid currencies or online dependencies.

Balance rewards and prices so progression feels satisfying without requiring excessive grinding.

## 18. Main character and clothing shop

Improve the current Club 17 character using the previously attached F1 driver references as inspiration.

Create an original, realistically proportioned athletic character rather than copying an actual person's identity.

Improve:
- [ ] Face, hair and body proportions.
- [ ] Clothing materials and details.
- [ ] Walking, running, sprinting and jumping animations.
- [ ] Vehicle entry and exit animations.
- [ ] Sitting posture while driving.
- [ ] Turning, aiming and interaction animations.

Add a clothing shop containing:
- [ ] Racing suits.
- [ ] Casual shirts and trousers.
- [ ] Jackets.
- [ ] Shoes.
- [ ] Gloves.
- [ ] Helmets.
- [ ] Sunglasses and accessories.

Allow players to preview, purchase, equip and save outfits using in-game credits.

# PHASE 6 — Visual quality, audio and additional gameplay

## 19. Visual upgrade inspired by my latest screenshots

Use the attached Payback-style screenshots as references for the desired atmosphere.

Improve:
- [ ] Vehicle model quality.
- [ ] Third-person camera positioning.
- [ ] Realistic-looking roads and pavement.
- [ ] Building details.
- [ ] Vegetation.
- [ ] Street lighting.
- [ ] Headlights and glowing brake lights.
- [ ] Nighttime atmosphere.
- [ ] Reflections and shadows.
- [ ] Rain effects.
- [ ] Tire marks and dust.
- [ ] Smoke, sparks, fire and stylized explosions.
- [ ] Destructible environmental objects.
- [ ] Original HUD icons and minimap.
- [ ] Overall visual consistency.

The game should gradually move away from its current simple geometric prototype appearance toward a polished, semi-realistic open-world mobile game.

Do not merely improve menus or produce concept screenshots. Implement improvements within actual playable gameplay.

## 20. Audio

Improve:
- [ ] Distinct vehicle engines.
- [ ] Acceleration and gear-change sounds.
- [ ] Tire skidding.
- [ ] Collision sounds.
- [ ] Horns and sirens.
- [ ] Rain, wind and thunder.
- [ ] Footsteps and water interactions.
- [ ] City and countryside ambience.
- [ ] Mission success and failure sounds.
- [ ] Background music.

Provide separate volume controls for music, sound effects, vehicles and ambient audio.

Use only original or properly licensed free audio.

## 21. Additional improvements at your discretion

Where technically practical, introduce:
- [ ] Safe houses and respawn points.
- [ ] GPS route navigation.
- [ ] Repair shops and fuel stations.
- [ ] Optional fuel mechanics.
- [ ] Interactive shops and selected building interiors.
- [ ] Hidden treasures and secret locations.
- [ ] Achievements and player levels.
- [ ] Unlockable districts.
- [ ] Optional first-person and cockpit cameras.
- [ ] Better loading screens and progress indicators.
- [ ] Automatic saves and mission checkpoints.
- [ ] Accessibility settings.
- [ ] Pause menus with clear navigation.
- [ ] A completed-missions journal and replay system.

Prioritize meaningful, polished features over a large number of incomplete placeholder systems.

# PHASE 7 — Performance and platform optimization

My laptop has 16 GB RAM and Intel Iris Xe integrated graphics. The game must also work efficiently on Android devices.

Retain Low, Medium and High graphics presets.

Implement or improve where appropriate:
- [ ] Level of detail.
- [ ] Occlusion and distance culling.
- [ ] GPU instancing.
- [ ] Object pooling.
- [ ] Efficient materials and texture atlases.
- [ ] Mobile-compatible shaders.
- [ ] Texture compression.
- [ ] Adjustable rendering resolution.
- [ ] Scalable traffic and pedestrian densities.
- [ ] Efficient physics and collision layers.
- [ ] Limited active particles, lights and debris.
- [ ] Memory management.
- [ ] Asynchronous loading where practical.
- [ ] World streaming or district-based activation when needed.

Performance targets:
- [ ] Aim for sustained 30 FPS on lower-end supported hardware.
- [ ] Offer 60 FPS on capable hardware.
- [ ] Avoid excessive battery drain and overheating.
- [ ] Avoid long loading times, memory leaks and gameplay stutters.

Measure actual performance. Do not claim that a performance target has been achieved solely because an FPS cap was configured.

Maintain Windows and Android as primary platforms. Preserve macOS and iOS compatibility where feasible, without claiming those builds are verified if the required hardware or tools are unavailable.

Keep optional local same-Wi-Fi multiplayer as a future roadmap item, not a priority over single-player quality.

# PHASE 8 — Testing and delivery

Test actual gameplay, not just successful compilation or application startup.

Verify affected systems including:
- [~] Sustained acceleration and camera stability.
- [ ] Multi-touch driving and walking controls.
- [ ] Fullscreen and saved display settings.
- [ ] Mission acceptance, timers, success, failure and retries.
- [x] Police pursuit and wanted levels.
- [x] Pedestrian and traffic behavior.
- [x] Vehicle and environmental destruction.
- [ ] Racing AI and race completion.
- [ ] Garage purchases and vehicle selection.
- [ ] Clothing purchases and saved outfits.
- [ ] Currency persistence.
- [x] Weather and time transitions.
- [~] Road and map continuity.
- [~] Windows and Android performance.
- [~] Save compatibility with version 0.11.0. Synthetic profiles passed. Device upgrade pending.

Use automated tests, packaged gameplay tests and physical-device testing where available.

Clearly distinguish simulated input tests from actual physical keyboard or touchscreen verification.

After each substantial verified milestone:
- [ ] Update PROJECT_HANDOVER.md.
- [ ] Update PROJECT_STATE.json.
- [ ] Update DEVELOPMENT_STATUS.md.
- [ ] Update KNOWN_ISSUES.md.
- [ ] Update performance and test reports.
- [ ] Update gameplay instructions.
- [ ] Commit and push the verified checkpoint.

Produce new Windows ZIP, Android APK and matching source ZIP after a meaningful group of improvements is stable.

Preserve Android signing and package identity to support updating without uninstalling.

Create gameplay screenshot galleries and evidence of actual implemented features.
