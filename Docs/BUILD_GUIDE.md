# Build Guide — Project Freedom

## 1. Prerequisites
- **Unity Hub** (v4.x+) and **Unity 6 LTS Editor** (pinned `6000.0.40f1` in `ProjectSettings/ProjectVersion.txt`; compatible with `6000.0.x` LTS).
- **Unity License:** Free Unity Personal (or Pro) activated via Unity Hub sign-in.
- **Unity Build Modules:**
  - **Windows Build Support** (Mono or IL2CPP; Visual Studio 2022/2026 BuildTools C++ workload if IL2CPP is chosen).
  - **Android Build Support** (with Unity Hub's matched **Android SDK & NDK Tools** and **OpenJDK**).
  - **macOS Build Support** (Mono/IL2CPP) & **iOS Build Support** (required for Xcode export; final `.ipa` signing requires macOS + Xcode + Apple Developer account).

## 2. Generate Scenes, Prefabs & Settings
Run once (or whenever scripts/catalog change):
```powershell
.\BuildScripts\Setup.ps1
```
Pass `-UnityPath "C:\Path\To\Unity.exe"` if Unity is installed in a non-default location.

## 3. Windows x64 Build
```powershell
.\BuildScripts\Build-Windows.ps1
```
- **Output Directory:** `Builds\Windows\` (`ProjectFreedom.exe`, `ProjectFreedom_Data\`, `UnityPlayer.dll`, runtime DLLs).
- **Packaged Archive:** `Builds\ProjectFreedom-Windows-x64.zip`.
- **Distribution:** Extract the entire ZIP folder before running `ProjectFreedom.exe` (never ship the `.exe` alone without `_Data` and `UnityPlayer.dll`).

## 4. Android ARM64 Build
```powershell
.\BuildScripts\Build-Android.ps1
# Optional Play Store AAB:
.\BuildScripts\Build-Android.ps1 -BuildAab
```
- **Target:** Native ARM64 (`AndroidSdkVersions.AndroidApiLevel24`+, Landscape).
- **Outputs:** `Builds\Android\ProjectFreedom.apk` (test-signed via debug keystore) or `.aab`.
- **Production Signing:** Configure a release `.keystore` locally in Unity Publishing Settings; never commit `.keystore` or passwords to Git.

## 5. macOS & iOS (Requires macOS + Xcode)
```bash
chmod +x BuildScripts/*.sh
./BuildScripts/setup.sh
./BuildScripts/build-macos.sh
./BuildScripts/build-ios.sh
```
- **macOS:** Generates `Builds/macOS/ProjectFreedom.app` and `Builds/ProjectFreedom-macOS.zip`. Public distribution requires Apple Developer ID code signing + notarization (`codesign` / `xcrun notarytool`).
- **iOS:** Exports `Builds/iOS/XcodeProject/`. Open `Unity-iPhone.xcodeproj` in Xcode on a Mac, configure Team/Provisioning Profile, and build/install to device. Public distribution requires a paid Apple Developer Program membership.
