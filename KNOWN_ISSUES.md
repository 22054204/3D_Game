# Known Issues & Blockers

| ID | Severity | Component | Description | Status / Workaround |
|---|---|---|---|---|
| KI-001 | **Resolved** | Environment / Toolchain | Unity `6000.3.30f1`, Windows Build Support, Android Build Support (SDK/NDK/OpenJDK), and Visual Studio 2026 are installed and verified. | Keep Unity Hub running before invoking CLI `-batchmode` commands so the MSIX licensing client serves `UnityEntitlementLicense.xml` (`exit code 198` occurs if Hub is closed). |
| KI-002 | **Blocker** | macOS / iOS Builds | Current host is Windows 11 x64. Compiling/signing macOS `.app` notarization or iOS `.ipa` requires a Mac with Xcode and Apple Developer provisioning. | `BuildScripts/build-macos.sh`, `BuildScripts/build-ios.sh`, and compatible `PlayerSettings` are provided for Mac execution; macOS/iOS runtime remains unverified. |
| KI-003 | Medium | Android runtime | ADB listed no attached devices. The APK checks cover packaging only. | On an ARM64 phone verify offline launch, safe areas, simultaneous touch, pause/resume and saves. |
| KI-004 | Resolved | Android permissions | The original v0.2 APK requested INTERNET via unityLibrary. The custom launcher manifest removes it. | The archived replacement passed the APK check. Use `Builds/Archive/v0.2/ProjectFreedom.apk`. |
| KI-005 | **Info (Unverified)** | Mobile Sensors | Gyroscope aiming and accelerometer tilt steering are implemented with touch fallback, but untested on physical mobile sensors. | Kept off by default in `GameSettingsData`; ordinary touch controls work independently. |
| KI-006 | Medium | Performance and playthrough | The 14 challenge progression paths have automated coverage. Scripted events cannot assess difficulty or sustained performance. | Profile full races and a 30-minute soak. See [performance report](Docs/PERFORMANCE_REPORT.md). |
| KI-007 | **Deferred (P2)** | Local Wi-Fi LAN Multiplayer | Secondary LAN multiplayer is deferred until offline single-player QA & v0.2 release pass complete. | Intentionally hidden from Main Menu UI. |
| KI-008 | Resolved | Mission retries | v0.2 left gates and shards disabled on restart. | Fixed in `732d499`. PlayMode covered free-roam pickups and replay. |
| KI-009 | Resolved | Arena missions | The two entry paths disagreed and completion credit was missing. | Fixed in `1e943dd`, packaged with `732d499`. Tested 10 entry paths, payout, replay, failure and isolation. |
| KI-010 | Fixed in source | Smoke route and map | In the 732d499 build, the OpenWorld audit can stop against a wall and the arena map says Recreational Hub. | PlayMode now drives the hub sedan through two training gates and checks the arena label. Recheck the next grouped standalone capture. |
