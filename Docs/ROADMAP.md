{
  "projectName": "Project Freedom",
  "repositoryName": "3D_Game",
  "repositoryUrl": "https://github.com/22054204/3D_Game.git",
  "repositoryVisibility": "PRIVATE",
  "workspacePath": "C:\\Users\\KIIT\\Downloads\\3D_Game",
  "branch": "main",
  "lastPushedCommit": "65fb8a0",
  "unityVersion": "6000.3.30f1",
  "unityExecutable": "C:\\Program Files\\Unity\\Hub\\Editor\\6000.3.30f1\\Editor\\Unity.exe",
  "renderPipeline": "URP 17.3.0",
  "scriptingBackends": {
    "windowsStandalone": "Mono2x",
    "android": "IL2CPP (arm64-v8a, minSdk 25, targetSdk 36)"
  },
  "currentVersion": "0.13.0",
  "releaseClassification": "Traffic contact physics and adaptive lesson",
  "activeBackgroundProcess": null,
  "v02AndroidApk": {
    "path": "Builds/Archive/v0.2/ProjectFreedom.apk",
    "archivePath": "Builds/Archive/v0.2/ProjectFreedom.apk",
    "sizeLabel": "31.93 MiB",
    "sizeBytes": 33483828,
    "sha256": "0C75550A096E65A0D073002AEC5CCB99EFB8357D1FC34B27A485F4B11179F88F",
    "logPath": "Builds/Archive/before-gameplay-374174f/build-android.log",
    "exitCode": 0,
    "aapt2Verified": true,
    "package": "com.projectfreedom.game",
    "abi": "arm64-v8a",
    "minSdk": 25,
    "targetSdk": 36,
    "landscape": true,
    "requestsInternet": false,
    "apksignerV2": true,
    "signers": 1,
    "certificate": "Android Debug",
    "physicalDeviceTested": false
  },
  "v02WindowsPackage": {
    "path": "Builds/Archive/v0.2/ProjectFreedom-Windows-x64.zip",
    "sizeLabel": "35.52 MB",
    "sha256": "3031579C64E378AB632CF9C5236A0A4A8A97D4F1910266A8E93320B7707B3DA1",
    "previousPreUiFixSha256": "3D5F17A5055CAF4DDB64D2D8850CAD8F4FD875D6A64281EC475E2F2663306FE1",
    "logPath": "Builds/Archive/before-gameplay-374174f/build-windows.log",
    "smokeTested": true,
    "smokeAudit": {
      "resolution": "1280x720",
      "preset": "Low",
      "gpu": "Intel(R) Iris(R) Xe Graphics",
      "metricsPath": "TestResults/SmokeAudit/smoke_metrics.txt",
      "playerLogPath": "Logs/player-v0.2-smoke.log",
      "playerLogErrors": 0,
      "saveExists": true,
      "screenshots": [
        "TestResults/SmokeAudit/MainMenu.png",
        "TestResults/SmokeAudit/OpenWorld.png",
        "TestResults/SmokeAudit/RacingArena.png",
        "TestResults/SmokeAudit/CombatArena.png",
        "TestResults/SmokeAudit/Garage.png"
      ],
      "scenes": {
        "MainMenu": {
          "avgFps": 29.9,
          "avgFrameMs": 33.39,
          "worstFrameMs": 35.64,
          "allocatedMemMB": 66.4
        },
        "OpenWorld": {
          "avgFps": 30.0,
          "avgFrameMs": 33.35,
          "worstFrameMs": 33.86,
          "allocatedMemMB": 68.2
        },
        "RacingArena": {
          "avgFps": 27.6,
          "avgFrameMs": 36.22,
          "worstFrameMs": 125.09,
          "allocatedMemMB": 68.2
        },
        "CombatArena": {
          "avgFps": 28.7,
          "avgFrameMs": 34.88,
          "worstFrameMs": 123.27,
          "allocatedMemMB": 68.0
        },
        "Garage": {
          "avgFps": 29.9,
          "avgFrameMs": 33.4,
          "worstFrameMs": 34.35,
          "allocatedMemMB": 68.1
        }
      }
    },
    "archivePath": "Builds/Archive/v0.2/ProjectFreedom-Windows-x64.zip",
    "sizeBytes": 37241165,
    "zipEntries": 182
  },
  "verifiedTests": {
    "roslynDomainTests": {
      "passed": 7,
      "failed": 0,
      "script": "BuildScripts/Run-DomainTests.ps1"
    },
    "unityEditMode": {
      "passed": 7,
      "failed": 0,
      "skipped": 0,
      "durationSec": 0.278,
      "xml": "TestResults/EditMode-results.xml",
      "note": "Historical XML. The Domain suite was run via Roslyn after the catalog change."
    },
    "unityPlayMode": {
      "passed": 23,
      "failed": 0,
      "skipped": 0,
      "durationSec": 83.311,
      "xml": "TestResults/PlayMode-results.xml",
      "missingScripts": 0
    },
    "windowsV01SmokeTest": {
      "resolution": "1280x720",
      "workingSetMB": 99.97,
      "privateMemMB": 169.82,
      "playerLogErrors": 0,
      "saveWritten": true
    },
    "rivalPlayMode": {
      "difficulty": "Medium",
      "test": "RacingArena_GridHoldsAndRivalsFinishEachTrackThroughPhysics",
      "finishers": 12,
      "total": 12,
      "simulationSeconds": {
        "Circuit": [
          45.23,
          39.9,
          32.97,
          31.37
        ],
        "Sprint": [
          19.37,
          18.57,
          15.1,
          16.17
        ],
        "OffRoad": [
          22.83,
          20.7,
          19.1,
          17.5
        ]
      },
      "log": "TestResults/gameplay-732d499/test-PlayMode.log"
    },
    "gameplay732d499": {
      "passed": 22,
      "failed": 0,
      "xml": "TestResults/gameplay-732d499/PlayMode-results.xml",
      "log": "TestResults/gameplay-732d499/test-PlayMode.log"
    },
    "interaction": {
      "passed": 9,
      "failed": 0,
      "skipped": 0,
      "durationSec": 42.9618287,
      "xml": "TestResults/P0-interaction/results.xml"
    },
    "inputGameplay": {
      "passed": 11,
      "failed": 0,
      "skipped": 0,
      "durationSec": 45.6509181,
      "xml": "TestResults/P0-gameplay/results.xml"
    },
    "inputRelease": {
      "passed": 21,
      "failed": 0,
      "skipped": 0,
      "durationSec": 105.7130617,
      "xml": "TestResults/P0-final/results.xml"
    },
    "horizonScore": {
      "passed": 14,
      "xml": "TestResults/Horizon-score/results.xml"
    },
    "horizonIntegrated": {
      "passed": 38,
      "failed": 0,
      "skipped": 0,
      "xml": "TestResults/Horizon-integration2/results.xml"
    },
    "horizonFinal": {
      "passed": 27,
      "failed": 0,
      "skipped": 0,
      "xml": "TestResults/Horizon-final/results.xml"
    },
    "horizonPlayers": {
      "revision": "19cb87f",
      "windows": "Builds/Archive/v0.10.0/Windows-evidence/smoke_metrics.txt",
      "android": "Builds/Archive/v0.10.0/package-Android.txt",
      "checksums": "Builds/Archive/v0.10.0/SHA256SUMS.txt"
    },
    "beaconsAndTurns": {
      "playMode": [
        "TestResults/Horizon-beacons/results.xml",
        "TestResults/Horizon-turns/results.xml"
      ],
      "domain": "TestResults/Horizon-turns-domain.txt"
    },
    "horizonCombatMovement": {
      "path": "TestResults/Horizon-movement/results.xml",
      "passed": 6,
      "failed": 0,
      "sidestepMetres": 1.4,
      "facingErrorDegrees": 2.2
    },
    "apexSource": {
      "domain": "TestResults/Apex-domain.txt",
      "playMode": "TestResults/Apex-group/results.xml",
      "passed": 24,
      "failed": 0
    },
    "apexPlayers": {
      "revision": "4d00e17",
      "windows": "Builds/Archive/v0.11.0/Windows-evidence/smoke_metrics.txt",
      "android": "Builds/Archive/v0.11.0/package-Android.txt",
      "checksums": "Builds/Archive/v0.11.0/SHA256SUMS.txt",
      "screenshots": 27
    }
  },
  "preservedArtifacts": {
    "windowsAlphaZip": {
      "path": "Builds/Archive/v0.1-alpha/ProjectFreedom-Windows-x64.zip",
      "sizeBytes": 37232429,
      "sha256": "1BD10059E2FD2EB456507AF49D99BFA377842095F8F1CF80F86A1F8DBB1E5281",
      "commit": "42317b6"
    },
    "androidAlphaApk": {
      "path": "Builds/Archive/v0.1-alpha/ProjectFreedom.apk",
      "sizeBytes": 33431920,
      "sha256": "66D4D6A5C784DA9CB5336F9E9B73AA2456CEA1A9BD141699D5F898EB5BDB4060",
      "commit": "7ad2bcd",
      "apksignerV2": true,
      "physicalDeviceTested": false
    },
    "sourceArchive": {
      "path": "Builds/Archive/ProjectFreedom-Source-9e68c7c.zip",
      "sizeBytes": 107646,
      "sha256": "B5BDB83C287C870EB9A61878187910C32E122588456991BBC8C1C6B1B2A8FA8A",
      "commit": "9e68c7c"
    },
    "androidPreFix2919947": {
      "path": "Builds/Archive/v0.2/pre-fix-2919947/ProjectFreedom.apk",
      "sizeLabel": "31.93 MB",
      "sha256": "73E5C7C8BC4B36C268A2B5221A8071750F6EBAA0C32AE4E52E0233AD5CECC9F5",
      "logPath": "Builds/Archive/v0.2/pre-fix-2919947/build-android.log",
      "exitCode": 0,
      "duration": "19m21s",
      "aapt2Verified": true,
      "physicalDeviceTested": false,
      "apksignerV2": true,
      "requestsInternet": true
    },
    "beforeUI": "Builds/Archive/before-ui-a3e2ff2/",
    "gameplay732d499": {
      "sourceCommit": "732d499",
      "windows": {
        "path": "Builds/Archive/gameplay-732d499/ProjectFreedom-Windows-x64.zip",
        "sizeBytes": 37248856,
        "sha256": "BD29C06FE3EBD1635B5E9DD0958FADC57F5FA88D7A9DD3E857E333B057678F4B",
        "smokeDirectory": "TestResults/Smoke-20261212-182209-BD29C06F",
        "sceneSamples": {
          "MainMenu": {
            "avgFps": 30.0,
            "avgMs": 33.34,
            "worstMs": 33.4,
            "allocatedMiB": 66.4
          },
          "OpenWorld": {
            "avgFps": 30.0,
            "avgMs": 33.34,
            "worstMs": 33.43,
            "allocatedMiB": 68.3
          },
          "RacingArena": {
            "avgFps": 30.0,
            "avgMs": 33.35,
            "worstMs": 33.63,
            "allocatedMiB": 68.2
          },
          "CombatArena": {
            "avgFps": 30.0,
            "avgMs": 33.34,
            "worstMs": 33.51,
            "allocatedMiB": 68.0
          },
          "Garage": {
            "avgFps": 30.0,
            "avgMs": 33.34,
            "worstMs": 33.47,
            "allocatedMiB": 68.0
          }
        },
        "smokeMissions": [
          "mis_02_city_circuit",
          "mis_11_robot_survival"
        ],
        "ownerReport": "Menu ignores mouse clicks. Reproduced via desktop automation."
      },
      "android": {
        "path": "Builds/Archive/gameplay-732d499/ProjectFreedom.apk",
        "sizeBytes": 33507212,
        "sha256": "3C8D8784CFF1C9FE7F8D65F0B46B7870180923C7F28EF519E19498DE551BF82B",
        "package": "com.projectfreedom.game",
        "abi": "arm64-v8a",
        "minSdk": 25,
        "targetSdk": 36,
        "apksignerV2": true,
        "requestsInternet": false,
        "physicalDeviceTested": true,
        "certificate": "Android Debug",
        "ownerReport": "Menu ignores taps"
      },
      "source": {
        "path": "Builds/Archive/gameplay-732d499/ProjectFreedom-Source.zip",
        "sizeBytes": 364634,
        "sha256": "22DB28E66D722C3B48CFA3C4540F08640EA6AAEC3540C88524DC1543B9619D30"
      }
    },
    "input091": {
      "sourceCommit": "ac898b3fd265c8917739ccb79fcbc53b2ae88608",
      "windows": {
        "path": "Builds/Archive/ui-input-fix/ProjectFreedom-Windows-x64.zip",
        "sizeBytes": 37252729,
        "sha256": "1C52DD1978180212C0F9F0B704C9E23E842B503CED0D092A9F4D88131EF895C3",
        "builtLocal": "2026-12-13T21:56:01+05:30",
        "evidence": "Builds/Archive/ui-input-fix/Windows-evidence/index.html",
        "log": "Builds/Archive/ui-input-fix/Windows-evidence/player.log",
        "mouseNavigationVerified": true,
        "keyboardDetected": true,
        "keyboardMovementVerified": false,
        "physicalKeyboardTestPending": true
      },
      "android": {
        "path": "Builds/Archive/ui-input-fix/ProjectFreedom.apk",
        "sizeBytes": 33522276,
        "sha256": "5517BD944B7D1AAD2E0920E12A5017D50F40234260F178B5760C26555D6CBCA6",
        "builtLocal": "2026-12-13T22:15:38+05:30",
        "package": "com.projectfreedom.game",
        "versionName": "0.9.1",
        "versionCode": 2,
        "abi": "arm64-v8a",
        "minSdk": 25,
        "targetSdk": 36,
        "landscape": true,
        "requestsInternet": false,
        "apksignerV2": true,
        "certificate": "Android Debug",
        "matchesPreviousSigner": true,
        "physicalDeviceTested": false,
        "verification": "Builds/Archive/ui-input-fix/apk-check.txt"
      },
      "source": {
        "path": "Builds/Archive/ui-input-fix/ProjectFreedom-Source.zip",
        "sizeBytes": 382567,
        "sha256": "FBC74669B37E4F86A7EA8294CD2D19889EF2367B150EAE8F401BCAD2540E1A00",
        "builtLocal": "2026-12-13T21:53:31+05:30"
      }
    },
    "source02": {
      "path": "Builds/Archive/v0.2/ProjectFreedom-Source.zip",
      "commit": "7e382a3",
      "sha256": "5B8910511AE74A91B7D1EA9AC8F3A5C3D8E1BB266136DD86210516E5AE19779F"
    },
    "horizon010": {
      "sourceCommit": "19cb87fc2e0b8f8fa39198a872030520e3f0fe9a",
      "windows": {
        "path": "Builds/Archive/v0.10.0/ProjectFreedom-Windows-x64.zip",
        "sizeBytes": 53499031,
        "sha256": "DEF4DFEFE810F0A398B3432F03AC22020BE6399A90FC21408588691CFBF4FDAA",
        "builtLocal": "2026-12-14T07:45:49+05:30",
        "evidence": "Builds/Archive/v0.10.0/Windows-evidence/index.html",
        "log": "Builds/Archive/v0.10.0/Windows-evidence/player.log",
        "mouseNavigationVerified": true,
        "keyboardMovementVerified": false,
        "physicalKeyboardTestPending": true
      },
      "android": {
        "path": "Builds/Archive/v0.10.0/ProjectFreedom.apk",
        "sizeBytes": 49544557,
        "sha256": "7B5B1648AF01072D1BEF3A32F83BB6759231B196A071E4939F5C21F7A4152539",
        "builtLocal": "2026-12-14T08:02:54+05:30",
        "package": "com.projectfreedom.game",
        "versionName": "0.10.0",
        "versionCode": 3,
        "abi": "arm64-v8a",
        "minSdk": 25,
        "targetSdk": 36,
        "landscape": true,
        "requestsInternet": false,
        "apksignerV2": true,
        "certificate": "Android Debug",
        "matchesPreviousSigner": true,
        "physicalDeviceTested": false,
        "verification": "Builds/Archive/v0.10.0/package-Android.txt"
      },
      "source": {
        "path": "Builds/Archive/v0.10.0/ProjectFreedom-Source.zip",
        "sizeBytes": 26019670,
        "sha256": "86219AA199D7B1DCD879622DDECE52180132A34811F72D9CD90F1EACAE1A18AF",
        "builtLocal": "2026-12-14T07:44:51+05:30"
      }
    },
    "apex011": {
      "sourceCommit": "4d00e176f80c1cc4f0a4ce919a060494d11c8a8e",
      "windows": {
        "path": "Builds/Archive/v0.11.0/ProjectFreedom-Windows-x64.zip",
        "sizeBytes": 53508922,
        "sha256": "49CA88AF8665CFE358BC0A58220C6E36DBEF3947E1E48361A86F96B1BB6CAAFC",
        "builtLocal": "2026-12-14T13:03:17+05:30",
        "evidence": "Builds/Archive/v0.11.0/Windows-evidence/index.html",
        "log": "Builds/Archive/v0.11.0/Windows-evidence/player.log",
        "scriptedAuditPassed": true,
        "physicalKeyboardTestPending": true
      },
      "android": {
        "path": "Builds/Archive/v0.11.0/ProjectFreedom.apk",
        "sizeBytes": 49571329,
        "sha256": "9D593F781B046A6ED7549AE7E1421440774F54E2562756FCFDFACDBBC1250747",
        "builtLocal": "2026-12-14T13:15:31+05:30",
        "package": "com.projectfreedom.game",
        "versionName": "0.11.0",
        "versionCode": 4,
        "abi": "arm64-v8a",
        "minSdk": 25,
        "targetSdk": 36,
        "landscape": true,
        "requestsInternet": false,
        "apksignerV2": true,
        "certificate": "Android Debug",
        "matchesPreviousSigner": true,
        "physicalDeviceTested": false,
        "verification": "Builds/Archive/v0.11.0/package-Android.txt"
      },
      "source": {
        "path": "Builds/Archive/v0.11.0/ProjectFreedom-Source.zip",
        "sizeBytes": 26053267,
        "sha256": "DDC440B56523F1A0938456A46B404DD1ECB016BF561ADE0A442ABADFE667AFF0",
        "builtLocal": "2026-12-14T13:01:31+05:30"
      }
    }
  },
  "blockers": [
    "Unity Hub 4.0.3 MSIX must be running before Unity -batchmode commands (licensing client dependency).",
    "macOS/iOS builds blocked on Windows host (requires Mac + Xcode + Apple signing)."
  ],
  "nextPendingTask": {
    "step": 1,
    "action": "Add plaza intersection signals, protected pedestrian crossing, seated and recovery poses and traffic reactions. Then implement the fictional patrol and wanted loop."
  },
  "revisionNote": "lastPushedCommit records the base before this checkpoint. Use git log -1 and git rev-parse origin/main for current revisions.",
  "sourceArchive": {
    "path": "Builds/ProjectFreedom-Source.zip",
    "revision": "git archive HEAD (commit in ZIP comment)",
    "checksumPath": "Builds/ProjectFreedom-Source.zip.sha256"
  },
  "releaseSource": {
    "path": "Builds/Archive/v0.12.0/ProjectFreedom-Source.zip",
    "sizeBytes": 26087001,
    "sha256": "B83E49422847607762D7B72F85DD0E0D96172666E282D147D41E549C8AB5FCCF",
    "builtLocal": "2026-12-14T23:28:29+05:30",
    "commit": "8f95afc72a70665c76fb891db6492b2c5973f59a"
  },
  "postReleaseChanges": "City work from 65fb8a0 in progress. Inspect git log 65fb8a0..HEAD.",
  "latestPlayerBuild": {
    "sourceCommit": "8f95afc72a70665c76fb891db6492b2c5973f59a",
    "windows": {
      "path": "Builds/Archive/v0.12.0/ProjectFreedom-Windows-x64.zip",
      "sizeBytes": 53520946,
      "sha256": "45842104A29AABEBDE46EE254BC06BF2F730AAA34A5EC139CC918497BD87E273",
      "builtLocal": "2026-12-14T23:32:02+05:30"
    },
    "android": {
      "path": "Builds/Archive/v0.12.0/ProjectFreedom.apk",
      "sizeBytes": 50210385,
      "sha256": "C463AA68BA4061E90613C80A4E7C851D3DDAB9C6D65B1FD71AAB42D554CBBDFC",
      "builtLocal": "2026-12-14T23:50:45+05:30"
    },
    "source": {
      "path": "Builds/Archive/v0.12.0/ProjectFreedom-Source.zip",
      "sizeBytes": 26087001,
      "sha256": "B83E49422847607762D7B72F85DD0E0D96172666E282D147D41E549C8AB5FCCF",
      "builtLocal": "2026-12-14T23:28:29+05:30"
    }
  },
  "inputIncident": {
    "baseline": "The owner found that both 732d499 players rendered the menu and played audio but ignored every click or tap. Windows desktop automation reproduced this on Settings and Free Roam. The shared project selected legacy input only (activeInputHandler 0) through a3e2ff2. Both player compiler responses defined ENABLE_LEGACY_INPUT_MANAGER without ENABLE_INPUT_SYSTEM. The runtime reads Input System devices and uses InputSystemUIInputModule. The native device feed was missing upstream of uGUI. The baseline Settings raycast reached the intended button and its UI actions were enabled. The old smoke driver navigated directly, and earlier button tests invoked callbacks without a pointer.",
    "change": "0.9.1 selects Input System Package (New) only (activeInputHandler 1). A pre-build guard rejects the legacy and mixed configurations. The runtime keeps the package defaults for mouse, keyboard and touch. The generator never set the backend and creates no competing UI module. Changes also cover focus in menus and dialogs, cursor capture and release, blocked background controls, scroll selection, wide displays, touch state and input update order.",
    "baselineXml": "TestResults/P0-baseline/results.xml",
    "baselineScreenshots": "TestResults/P0-before",
    "androidAcceptancePending": true,
    "firstWindowsCandidate": "The 9a81151 ZIP restored Settings, mute, Free Roam and camera rotation under desktop automation. Keyboard injection did not establish movement or pause. Preserved in Builds/Archive/ui-input-fix/windows-candidate-9a81151.",
    "windowsResults": "Windows desktop automation launched the fresh ZIP extraction in TestResults/P0-Windows/Windows with no debug arguments. Clicks opened Settings, Racing, Combat, Challenges, Garage, Stats and Help. Next Vehicle changed the preview. New Game displayed the prompt and Cancel kept progress. Continue and Free Roam entered the world. A mouse action rotated the camera and changed ammo from 18 to 17. Middle click opened Pause, Resume returned to play, and the on-screen Jump, Pause and Map buttons responded with the touch overlay enabled. A waypoint appeared. Circuit selection, restart, combat deployment, Save & Return and Exit worked. The player log showed native devices and clean shutdown. Original Windows save and backup hashes matched after restoring the pre-test files.",
    "limitations": "The Windows player detected a keyboard. Injected W, Escape and Down did not produce an observable response. Unity PlayMode keyboard tests passed. Hold WASD, press Space and Esc, and test arrow keys and Enter with a physical keyboard. Middle click opens Pause without a keyboard. The on-screen Jump button worked but ammo text appeared behind it. On the circuit, the idle car advanced with rivals behind it. Check rival contact and vehicle input manually. Neither desktop overlay clicks nor simulated multi-touch establish Android hardware support. No phone or emulator was available. Verify offline launch, multi-touch, sensors, safe areas and saves on the phone before closing KI-011.",
    "status": "User confirmed 0.9.1. 0.11.0 simulated held keyboard, mouse and touch passed. Physical keyboard and Android device checks pending.",
    "windows010": "Native Windows overlay buttons and menu mouse navigation passed. Simulated held W and a sustained mouse stick drag passed in PlayMode. Physical tests still needed. The earlier limitations describe 0.9.1."
  },
  "horizon": [
    {
      "base": "34e517c",
      "changes": "The owner confirmed the 0.9.1 features they tried now work and resumed development. Earlier P0 holds below are historical. Added Sunset Valley startup, live scene progress, redesigned menu with icons, six mixer sliders, settings migration, district ambience, footsteps and vehicle cues. Electric Dreams and Twilight Echo stream locally with crossfades. See THIRD_PARTY_NOTICES.md for credits. Separated rival launch lanes.",
      "tests": "TestResults/Horizon-grid-2 passed 2/2 including 12 rival finishes. TestResults/Horizon-score passed 14/14 including simulated touch slider persistence, mute and restore, startup progress, streaming imports and existing interactions. Check actual sound on speakers separately."
    },
    {
      "base": "e21fb41",
      "changes": "Added procedural articulated characters, three vehicle bodies with alloy wheels and lights, camera framing and steering response. Reused the existing prefab collision geometry.",
      "tests": "TestResults/Horizon-models/results.xml passed 13/13 including UI, three-track rival finishes and idle car regression."
    },
    {
      "base": "5d175fd",
      "changes": "Dressed all five districts, tracks, combat arena and garage at runtime. Added procedural skies and paving, quality-scaled foliage, walkers, decorative traffic, race directions, a seven-step skippable lesson, audio and camera controls, cornering assistance and mobile HUD spacing. Expanded the packaged audit and wrote Docs/PLAYING_0.10.md.",
      "tests": "TestResults/Horizon-integration2/results.xml passed all 38 PlayMode tests in 203.144 s with zero skips. The initial Horizon-integrated compile stopped on a missing import, corrected before this run. TestResults/Horizon-integrated/domain.txt records 7/7 pure C# tests. The lesson test simulates touch, checks skip persistence and verifies the Jump and ammo bounds."
    },
    {
      "base": "064320c",
      "changes": "Reframed the Garage and on-foot cameras, moved turns off the car, coloured sleeves to match outfits, fitted the menu artwork, detailed shop fronts and rear lights, added ramp markings and solid farm buildings. The smoke check now requires a complete, saved license run from the hub.",
      "tests": "TestResults/Horizon-final/results.xml passed 27/27 targeted tests in 112.17 s. Horizon-license2 passed the isolated four-gate test in 10.72 s. The earlier license diagnostic used an unavailable contact method, replaced with a nonallocating overlap query. CLI test startup can log absent listeners before the first generated scene loads."
    },
    {
      "base": "19cb87f",
      "changes": "Archived the revised Windows and Android players and matching source from 19cb87f, plus 40 images, metrics, test logs, instructions and offline credits. Keep the earlier Windows review candidate, 0.9.1 players and player saves intact.",
      "tests": "Integrated PlayMode 38/38, then 27/27 targeted PlayMode on the revised build including the physical training gates. Pure C# suite 7/7 at integration. These suites overlap. See PlayMode-integrated.xml, PlayMode-final.xml and Domain-results.txt. The packaged audit from TestResults/Smoke-20261214-074554-DEF4DFEF used isolated progress and scripted inputs. It recorded six startup samples, all districts, four training gates, completion saved (250 to 400 CR), a race, survival, Garage and Low / Medium / High / Low preset switching. District visits and car entry were scripted. See Windows-evidence/index.html.\n\nSeparate Windows launch without audit flags loaded the existing level 4 profile. Mouse navigation, slider persistence, camera, quality switch, Jump, Fire, Pause, lesson skip, return to menu and three Garage previews worked. The original save and backup were restored and matched their pre-test hashes. An injected brief W press and short mouse drags did not demonstrate sustained movement in the native player. Held W and simulated multitouch passed in PlayMode. No physical phone or keyboard verification in this run."
    },
    {
      "base": "40e30e2",
      "changes": "Free Roam now previews the nearest challenge, distance, first or replay reward and entry action before contact, up to 12 m on foot and 28 m in a vehicle. Fixed the two corrupted separators. A shared route rule tells rivals and the HUD when another lap follows. Drivers see upcoming turns and a finish cue. Rivals no longer brake for a fictitious turn back to gate one at the finish.",
      "tests": "TestResults/Horizon-beacons/results.xml passed 13/13 in 54.59 s. The test held a virtual mouse drag through the actual joystick UI, verified walking, release and no firing and checked five replay previews. Horizon-turns-domain.txt passed 8/8. Horizon-turns/results.xml passed 6/6 in 64.17 s with 12/12 medium rivals finishing, a corner preview between laps, finish prompts on all routes and saved mission credit."
    },
    {
      "base": "05eac41",
      "changes": "Opponents now keep facing the player while stepping sideways. Patrol restores navigation steering. New opponents receive a difficulty-based reaction window even on the first frame. The fallback animation follows actual travel instead of a stationary pose. The separate source checkpoint 05eac41 added beacon terms, corrected menu separators, turn cues and finish-aware rival driving.",
      "tests": "TestResults/Horizon-movement/results.xml passed 6/6 in 37.37 s. The new Survival check waits for a nearby opponent to sidestep, measures facing and displacement, checks Easy reaction time, and verifies that moving away restores patrol steering. Also covered combat initialization, standalone mode isolation, both mission entry paths, failure, restart, abandonment and simultaneous touch."
    }
  ],
  "apex": [
    {
      "base": "9bbeecc",
      "changes": "Resumed 9bbeecc from manual feedback. Follow the interpolated vehicle pivot with a damped chase arm. Added physical trunks, lamps, fence, breakaway benches, traffic hulls, yielding pedestrians, continuous vehicle collision detection, perimeter lanes and district connectors shared with the minimap. Removed raised road collision seams.",
      "tests": "Apex-baseline reproduced camera jitter. Apex-streets passed 4/5 including held W, avoidance, training and upright reset. The east road hit an outcrop. After moving it Apex-props passed 1/1 with clear connectors, 10 m/s tree, post and bench stops and a bench released at 25 m/s."
    },
    {
      "base": "4aeec4a",
      "changes": "18 original vehicles across nine classes. Preserved the original three ids, prices, upgrades and local credit ledger. The Garage now displays costs, ownership and the equipped car. Buy once and equip for the plaza and starting grid. A dozen gold tokens pay 1,200 CR in total. Loose ground changes grip and acceleration. Toughness affects recovery from impacts. The original Club 17 driver has a race suit, gloves, boots, swept hair, visor, movement-based stride and turn lean. See Docs/PLAYING_0.11.md.",
      "tests": "TestResults/Apex-domain.txt passed 9/9. Apex-shop passed 3/4. A previous purchase left the shared test profile low on funds at Lime. Start the navigation test at Azure and separately check refusal of unaffordable paint. TestResults/Apex-group/results.xml passed all 24 affected PlayMode tests in 110.17 s, including 18 previews, purchase, save/load, driving and collision checks, all 12 rival finishes, mission payouts, walking, the new suit and both token entry paths."
    },
    {
      "base": "f056369",
      "changes": "The f056369 Windows audit verified all 18 previews, a 180 CR purchase, plaza delivery, 75 CR token pickup, saved training credit and five race gates. Captured frames showed reversed suit and token inscriptions and a floating pickup bar. Corrected the geometry on both faces and tied the bar to the actual cab roof.",
      "tests": "The initial Windows package audit passed from TestResults/Smoke-20261214-125814-7954666D. Verify the corrected geometry with a fresh package capture."
    },
    {
      "base": "4d00e17",
      "changes": "Released the grouped 0.11.0 offline test pair from 4d00e17. The change set covers the acceleration camera, collision responses, visitors, connected roads and minimap, exploration credits, Garage, all 18 cars and the Club 17 driver. The earlier source changes for beacon previews, race turns and bot sidesteps are included. See Docs/PLAYING_0.11.md. Archived the 27-image Windows review, metrics, grouped tests, source and APK inspection under Builds/Archive/v0.11.0.",
      "tests": "The grouped source (f056369) passed 9/9 domain and 24/24 affected PlayMode checks with no skips. The final changes in 4d00e17 adjusted lettering and cab supports only. The packaged Windows ZIP was extracted and tested in TestResults/Smoke-20261214-130324-49CA88AF with a disposable profile. The audit exercised the real scenes and save service with scripted controls, scene entry, Garage button callbacks and selected starting positions.\n\n* All four training gates credited once. The profile went from 250 to 400 CR. The circuit registered five gates during sampling and survival started with the right mission.\n* All 18 vehicle previews matched. The Finch Club cost 180 CR, appeared in the plaza and collected a 75 CR urban token, leaving 295 CR. The two separate PlayMode pickups stayed claimed after loading. Button tests used simulated touch.\n* Reviewed corrected suit front and back, pickup supports and token orientation in the packaged images. Windows-evidence/index.html browses the 27 original screenshots. The packaged log check found no runtime exceptions.\n* The collision regression targeted actual trunk, post and bench shapes. The high-speed check released the bench. The pedestrian check covered a clear escape path and return. The road checks sampled the main outer and district lane corridors. No exhaustive test of every obstacle, vehicle combination or blocked pedestrian route was performed."
    }
  ],
  "roadmap": {
    "path": "Docs/ROADMAP.md",
    "base": "65fb8a0",
    "phase": 2,
    "status": "Dynamic commuters follow closed road loops, slow for obstacles and coast briefly on impact. Repeated contacts have separate damage windows per collider. Vehicle impulse limits loss. Paired dipped beams replace the bright spot and lesson prompts follow selected keys, joystick side and pedal icons.",
    "tests": [
      "TestResults/Night-streets/results.xml",
      "TestResults/Night-controls/results.xml",
      "TestResults/Night-service/results.xml",
      "TestResults/City-baseline/results.xml",
      "TestResults/City-contact/results.xml"
    ],
    "playerCommit": "8f95afc",
    "windowsRun": "TestResults/Smoke-20261214-233205-45842104",
    "gallery": "Builds/Archive/v0.12.0/Windows-evidence/index.html",
    "next": "Add plaza intersection signals, protected pedestrian crossing, seated and recovery poses and traffic reactions. Then implement the fictional patrol and wanted loop."
  },
  "nightfall": [
    {
      "base": "9a7c900",
      "changes": "Replaced the 14 visible start cylinders with floating category signs and landing rings, moving starts clear of the main lanes. Removed duplicate post and fence colliders. Lamps, benches, bins, signs, barriers, selected young trees and fence sections release under different loads. Normal impact speed and vehicle toughness govern damage. Added capped sparks, dust, smoke, lamp spill, headlights and a free 2.5 second stationary repair. See Docs/PLAYING_0.12.md and Docs/ROADMAP.md.",
      "tests": "Unity PlayMode passed 6/6 in TestResults/Night-streets/results.xml including all five arena routes and rewards, 14 nonblocking starts, low-speed resistance, high-speed releases, breakdown, interrupted and completed repair, camera, walkers and tokens. Inputs were simulated."
    },
    {
      "base": "4b388e9",
      "changes": "Added independent finger capture, touch cancellation on pause and lost focus, mirrored steering and walking, context-sensitive entry and repair, a vehicle condition readout, headlight and horn buttons, and directional icons. Windows restores a saved display mode at startup unless a command-line override is present. Driving keys can be changed with duplicate and reserved letter checks. Added Windows street captures and legacy settings coverage.",
      "tests": "TestResults/Night-controls/results.xml passed 7/8. The remaining test checked InteractPressed after vehicle entry cleared it. Night-service verifies actual vehicle entry, HUD and exit instead. TestResults/Night-service/results.xml passed 2/2, including bin, sign, work barrier and fence impacts plus touch repair paused and resumed. Across both runs and Night-streets, 15 distinct tests passed on their latest run. Simulated input only. Preferences and a legacy settings sample round-tripped without touching a personal save."
    },
    {
      "base": "8f95afc",
      "changes": "Windows build from 8f95afc passed its packaged audit. Browse the 31 screenshots in Builds/Archive/v0.12.0/Windows-evidence/index.html. TouchDrive, Crests, StreetImpact and AfterImpact were reviewed visually.",
      "tests": "Windows ZIP SHA256 45842104A29AABEBDE46EE254BC06BF2F730AAA34A5EC139CC918497BD87E273 passed BuildScripts/Test-WindowsPlayer.ps1. TestResults/Smoke-20261214-233205-45842104 contains the original metrics and player log. The packaged audit used a disposable profile with scripted driving and a staged 29 m/s collision. The lamp fell, car condition read 82.6%, and Fix appeared. All four training gates and save passed, five race gates were traversed, survival activated, 18 garage choices were present, Finch cost 180 CR and was delivered, and the road token paid 75 CR. No player log exceptions. No human keyboard or touchscreen run."
    },
    {
      "base": "05e48e7",
      "changes": "Packaged the Phase 1 changes from 8f95afc for Windows and Android. The previous stable build remains in Builds/Archive/v0.11.0. See Docs/ROADMAP.md for the active checklist, Docs/PLAYING_0.12.md for controls and Builds/Archive/v0.12.0/Windows-evidence/index.html for 31 local captures.",
      "tests": "15 distinct PlayMode tests passed on their latest runs. The Windows ZIP passed scripted gameplay checks. Android 0.12.0 code 5 passed APK v2 verification with one debug signer, ARM64 IL2CPP only, min SDK 25, target 36 and no INTERNET permission. Package com.projectfreedom.game and certificate SHA256 857bd9dec3c9d781f2f7d9cb5479f46c50f1d898c9bbd2daf13a44a2b15a34bf matched the 0.11.0 report. APK, Windows and matching source passed ZIP CRC, bundled music credit and SHA256 checks. The source ZIP comment matches 8f95afc72a70665c76fb891db6492b2c5973f59a. See Builds/Archive/v0.12.0/TEST-RESULTS.md for the per-test ledger and device limitations.",
      "gallery": "Builds/Archive/v0.12.0/Windows-evidence/index.html",
      "testReport": "Builds/Archive/v0.12.0/TEST-RESULTS.md",
      "performance": "No Android runtime measurements. The scripted Windows ZIP run used Intel Iris Xe, D3D11 at 1280 x 720, Low, capped at 30 FPS. All ten sampled windows averaged 30.0 FPS. Frame time p95 ranged from 33.35 to 33.56 ms. The worst sampled frame was 34.42 ms in Industrial. Reported Unity allocated memory ranged from 66.8 to 74.0 MB. First OpenWorld transition wait was 536 ms. Race and combat windows lasted 20.01 and 12.01 s. These short samples exclude load transitions and the staged lamp impact. They do not measure sustained device performance."
    }
  ],
  "city": [
    {
      "base": "65fb8a0",
      "changes": "Dynamic commuters follow closed road loops, slow for obstacles and coast briefly on impact. Repeated contacts have separate damage windows per collider. Vehicle impulse limits loss. Paired dipped beams replace the bright spot and lesson prompts follow selected keys, joystick side and pedal icons.",
      "tests": "TestResults/City-baseline recorded the old behavior. TestResults/City-contact/results.xml passed 4/4 including six vehicle contacts, separate and repeated impacts, mirrored lesson, key remapping, lights, stationary repairs and held acceleration. These were scripted PlayMode trials."
    }
  ]
}
