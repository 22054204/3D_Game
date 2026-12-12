# Known Issues & Blockers

| ID | Severity | Component | Description | Status / Workaround |
|---|---|---|---|---|
| KI-001 | **Resolved** | Environment / Toolchain | Unity `6000.3.30f1`, Windows Build Support, Android Build Support (SDK/NDK/OpenJDK), and Visual Studio 2026 are installed and verified. | Keep Unity Hub running before invoking CLI `-batchmode` commands so the MSIX licensing client serves `UnityEntitlementLicense.xml` (`exit code 198` occurs if Hub is closed). |
| KI-002 | **Blocker** | macOS / iOS Builds | Current host is Windows 11 x64. Compiling/signing macOS `.app` notarization or iOS `.ipa` requires a Mac with Xcode and Apple Developer provisioning. | `BuildScripts/build-macos.sh`, `BuildScripts/build-ios.sh`, and compatible `PlayerSettings` are provided for Mac execution; macOS/iOS runtime remains unverified. |
| KI-003 | Medium | Android runtime | ADB listed no attached devices. The APK checks cover packaging only. | On an ARM64 phone verify offline launch, safe areas, simultaneous touch, pause/resume and saves. |
| KI-004 | Resolved | Android permissions | The original v0.2 APK requested INTERNET via unityLibrary. The custom launcher manifest removes it. | The archived replacement passed the APK check. Use `Builds/Archive/v0.2/ProjectFreedom.apk`. |
| KI-005 | **Info (Unverified)** | Mobile Sensors | Gyroscope aiming and accelerometer tilt steering are implemented with touch fallback, but untested on physical mobile sensors. | Kept off by default in `GameSettingsData`; ordinary touch controls work independently. |
| KI-006 | Medium | Performance and playthrough | In the v0.2 five-scene Windows audit, RacingArena and CombatArena averaged 27.6 and 28.7 FPS respectively. Both had frames over 120 ms. | Profile full runs and a 30-minute soak. See [measured samples](Docs/PERFORMANCE_REPORT.md). |
| KI-007 | **Deferred (P2)** | Local Wi-Fi LAN Multiplayer | Secondary LAN multiplayer is deferred until offline single-player QA & v0.2 release pass complete. | Intentionally hidden from Main Menu UI. |
| KI-008 | Fixed in source | Mission retries | v0.2 players leave gates and shards disabled on restart. | PlayMode covered retries, free-roam shard collection and replay. Include this fix in the next grouped builds. |
| KI-009 | Fixed in source | Arena challenges | Menu buttons and world beacons now launch the same five challenges. | Verified scene routing, saved catalog rewards, replay, failure, restart, abandonment and standalone isolation in PlayMode. Archived v0.2 players predate this fix. |
