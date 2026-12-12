using System.Collections;
using NUnit.Framework;
using ProjectFreedom.Combat;
using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Input;
using ProjectFreedom.Missions;
using ProjectFreedom.Player;
using ProjectFreedom.Racing;
using ProjectFreedom.UI;
using ProjectFreedom.Vehicles;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ProjectFreedom.Tests.PlayMode
{
    public class GameplayPlayModeTests
    {
        [UnityTest]
        public IEnumerator GameManager_InitializesCleanlyWithoutDuplicates()
        {
            yield return null;
            Assert.IsNotNull(GameManager.Instance);
            Assert.IsNotNull(GameManager.Instance.CurrentSave);

            var extra = new GameObject("ExtraGM").AddComponent<GameManager>();
            yield return null;
            Assert.AreEqual(1, Object.FindObjectsByType<GameManager>(FindObjectsSortMode.None).Length);
            Assert.IsTrue(extra == null);
        }

        [UnityTest]
        public IEnumerator Player_OutOfBoundsFallRecoversToSafeSpawn()
        {
            yield return null;
            GameManager.Instance.SetState(GameState.Playing);

            var camGo = new GameObject("TestCam");
            camGo.AddComponent<UnityEngine.Camera>();
            camGo.AddComponent<AudioListener>();

            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.transform.position = Vector3.zero;
            floor.transform.localScale = new Vector3(5f, 1f, 5f);

            var playerGo = new GameObject("TestPlayer");
            playerGo.AddComponent<CharacterController>();
            var pc = playerGo.AddComponent<PlayerController>();
            pc.SetSafeSpawn(new Vector3(0f, 1.5f, 0f));

            yield return new WaitForSeconds(0.15f);
            pc.TeleportTo(new Vector3(0f, -50f, 0f));
            yield return null;
            yield return null;

            Assert.Greater(pc.transform.position.y, -5f);

            Object.Destroy(playerGo);
            Object.Destroy(floor);
            Object.Destroy(camGo);
        }

        [UnityTest]
        public IEnumerator Player_MovesWithTouchInput()
        {
            yield return null;
            GameManager.Instance.SetState(GameState.Playing);

            var camGo = new GameObject("TestCam");
            camGo.tag = "MainCamera";
            camGo.AddComponent<UnityEngine.Camera>();
            camGo.AddComponent<AudioListener>();

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.transform.position = new Vector3(0f, -0.5f, 0f);
            floor.transform.localScale = new Vector3(40f, 1f, 40f);

            var input = InputManager.Instance;
            bool createdInput = false;
            if (input == null)
            {
                var inputGo = new GameObject("InputMgr");
                input = inputGo.AddComponent<InputManager>();
                createdInput = true;
            }
            input.SetActionMap(InputActionMapMode.OnFoot);

            var playerGo = new GameObject("TestPlayer");
            playerGo.AddComponent<CharacterController>();
            var pc = playerGo.AddComponent<PlayerController>();
            pc.SetSafeSpawn(new Vector3(0f, 1.2f, 0f));

            Vector3 startPos = pc.transform.position;
            input.SetTouchMove(new Vector2(0f, 1f));
            yield return new WaitForSeconds(0.25f);
            input.SetTouchMove(Vector2.zero);

            Assert.Greater(Vector3.Distance(startPos, pc.transform.position), 0.25f);

            Object.Destroy(playerGo);
            if (createdInput && input != null) Object.Destroy(input.gameObject);
            Object.Destroy(floor);
            Object.Destroy(camGo);
        }

        [UnityTest]
        public IEnumerator Vehicle_SafeExitFindsClearSpotAndSwitchesInputMap()
        {
            yield return null;
            GameManager.Instance.SetState(GameState.Playing);

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.transform.position = new Vector3(0f, -0.5f, 0f);
            floor.transform.localScale = new Vector3(40f, 1f, 40f);

            var input = InputManager.Instance;
            bool createdInput = false;
            if (input == null)
            {
                var inputGo = new GameObject("InputMgr");
                input = inputGo.AddComponent<InputManager>();
                createdInput = true;
            }

            var playerGo = new GameObject("Player");
            playerGo.AddComponent<CharacterController>();
            var pc = playerGo.AddComponent<PlayerController>();
            pc.SetSafeSpawn(new Vector3(2f, 1.2f, 0f));

            var vehGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            vehGo.transform.position = new Vector3(0f, 1.0f, 0f);
            var vc = vehGo.AddComponent<VehicleController>();

            var interGo = new GameObject("VehicleInteraction");
            var inter = interGo.AddComponent<VehicleInteraction>();

            yield return null;
            inter.EnterVehicle(vc);
            Assert.IsTrue(inter.IsInVehicle);
            Assert.AreEqual(InputActionMapMode.Vehicle, input.CurrentMap);

            inter.ExitVehicle();
            Assert.IsFalse(inter.IsInVehicle);
            Assert.AreEqual(InputActionMapMode.OnFoot, input.CurrentMap);
            Assert.IsTrue(pc.gameObject.activeSelf);

            Object.Destroy(interGo);
            Object.Destroy(vehGo);
            Object.Destroy(playerGo);
            if (createdInput && input != null) Object.Destroy(input.gameObject);
            Object.Destroy(floor);
        }

        [UnityTest]
        public IEnumerator Vehicle_AcceleratesAndResetsUpright()
        {
            yield return null;
            GameManager.Instance.SetState(GameState.Playing);

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.transform.position = new Vector3(0f, -0.5f, 0f);
            floor.transform.localScale = new Vector3(120f, 1f, 120f);

            var vehGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            vehGo.transform.position = new Vector3(0f, 1.0f, 0f);
            var vc = vehGo.AddComponent<VehicleController>();
            vc.CanDrive = true;
            vc.ThrottleInput = 1f;

            yield return new WaitForSeconds(0.45f);
            Assert.Greater(vc.CurrentSpeedKmh, 5f);

            vehGo.transform.rotation = Quaternion.Euler(180f, 0f, 0f);
            vc.ResetUpright();
            Assert.Greater(Vector3.Dot(vehGo.transform.up, Vector3.up), 0.9f);

            Object.Destroy(vehGo);
            Object.Destroy(floor);
        }

        [UnityTest]
        public IEnumerator Combat_ActorAndDummyRespondToRaycastFire()
        {
            yield return null;
            GameManager.Instance.SetState(GameState.Playing);

            var shooterGo = new GameObject("Shooter");
            shooterGo.transform.position = new Vector3(0f, 1f, 0f);
            var shooter = shooterGo.AddComponent<CombatActor>();

            var botGo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            botGo.transform.position = new Vector3(0f, 1f, 10f);
            var bot = botGo.AddComponent<CombatActor>();
            bot.ConfigureForBot(50f, 0f, WeaponCategory.StandardBlaster);
            Physics.SyncTransforms();

            bool botDefeated = false;
            bot.OnDefeated += (a, b) => botDefeated = true;

            yield return new WaitForFixedUpdate();
            Assert.IsTrue(shooter.TryFireAtDirection(new Vector3(0f, 1f, 0f), Vector3.forward));
            Assert.Less(bot.Health.CurrentHealth, 50f);

            yield return new WaitForSeconds(0.35f);
            shooter.ActiveWeapon.Tick(0.4f);
            Assert.IsTrue(shooter.TryFireAtDirection(new Vector3(0f, 1f, 0f), Vector3.forward));
            Assert.IsTrue(botDefeated);

            Object.Destroy(shooterGo);
            Object.Destroy(botGo);
        }

        [UnityTest]
        public IEnumerator Scenes_LoadAllGeneratedScenesCleanly()
        {
            string[] scenes = { "MainMenu", "OpenWorld", "RacingArena", "CombatArena", "Garage" };
            foreach (var s in scenes)
            {
                var op = SceneManager.LoadSceneAsync(s);
                Assert.IsNotNull(op, $"Scene {s} missing from Build Settings.");
                while (!op.isDone) yield return null;
                yield return null;
                Assert.AreEqual(s, SceneManager.GetActiveScene().name);
            }

            // Return to MainMenu and verify single GameManager & MainMenuUI exist
            Assert.AreEqual(1, Object.FindObjectsByType<GameManager>(FindObjectsSortMode.None).Length);
            var opMenu = SceneManager.LoadSceneAsync("MainMenu");
            while (!opMenu.isDone) yield return null;
            yield return null;
            Assert.IsNotNull(Object.FindFirstObjectByType<MainMenuUI>());
        }

        [UnityTest]
        public IEnumerator GraphicsPresets_SwitchLowMediumHigh()
        {
            yield return null;
            var gm = GameManager.Instance;
            Assert.IsNotNull(gm);

            foreach (var level in new[] { QualityPresetLevel.Low, QualityPresetLevel.Medium, QualityPresetLevel.High })
            {
                gm.CurrentSave.settings.ApplyPresetDefaults(level);
                gm.GraphicsAndAudio.ApplySettings(gm.CurrentSave.settings);
                yield return null;
                Assert.AreEqual((int)level, QualitySettings.GetQualityLevel());
            }

            gm.CurrentSave.settings.ApplyPresetDefaults(QualityPresetLevel.Low);
            gm.GraphicsAndAudio.ApplySettings(gm.CurrentSave.settings);
        }

        [UnityTest]
        public IEnumerator RacingArena_ActivatesSelectedTrackAndSpawnsRacers()
        {
            var gm = GameManager.Instance;
            gm.SelectedTrackIndex = 1;
            gm.SelectedRaceMode = RaceModeType.Sprint;
            var op = SceneManager.LoadSceneAsync("RacingArena");
            while (!op.isDone) yield return null;
            yield return null;

            var rm = Object.FindFirstObjectByType<RaceManager>();
            Assert.IsNotNull(rm);
            Assert.IsNotNull(rm.ActiveTrack);
            Assert.AreEqual("track_highwaysprint", rm.ActiveTrack.trackId);
            Assert.AreEqual(1, Object.FindObjectsByType<TrackDefinition>(FindObjectsSortMode.None).Length);
            Assert.IsNotNull(rm.Tracker);
        }

        [UnityTest]
        public IEnumerator CombatArena_StartsMatchCleanly()
        {
            var gm = GameManager.Instance;
            gm.SelectedCombatMode = CombatModeType.Survival;
            gm.SelectedDifficulty = DifficultyLevel.Easy;
            var op = SceneManager.LoadSceneAsync("CombatArena");
            while (!op.isDone) yield return null;
            yield return null;

            var cm = Object.FindFirstObjectByType<CombatArenaManager>();
            Assert.IsNotNull(cm);
            Assert.AreEqual(CombatModeType.Survival, cm.ActiveMode);
            Assert.Greater(cm.AliveBotsCount, 0);
        }

        [UnityTest]
        public IEnumerator SaveService_UnityJsonRoundTripAndBackupRecovery()
        {
            yield return null;
            string dir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "pf_pm_" + System.Guid.NewGuid().ToString("N"));
            System.IO.Directory.CreateDirectory(dir);
            try
            {
                var svc = new ProjectFreedom.Persistence.SaveService(dir);
                var data = SaveData.CreateDefault();
                data.progression.credits = 777;
                Assert.IsTrue(svc.Save(data));

                data.progression.credits = 999;
                Assert.IsTrue(svc.Save(data));

                System.IO.File.WriteAllText(svc.SaveFilePath, "{corrupt_json");
                var loaded = svc.LoadOrCreate();
                Assert.IsTrue(svc.LastLoadRecoveredFromBackup);
                Assert.AreEqual(777, loaded.progression.credits);
            }
            finally
            {
                if (System.IO.Directory.Exists(dir)) System.IO.Directory.Delete(dir, true);
            }
        }

        [UnityTest]
        public IEnumerator OpenWorld_MissionLifecycleAndGarageSceneLoad()
        {
            var op = SceneManager.LoadSceneAsync("OpenWorld");
            while (!op.isDone) yield return null;
            yield return null;

            var mm = Object.FindFirstObjectByType<MissionManager>();
            Assert.IsNotNull(mm);
            int startCredits = GameManager.Instance.CurrentSave.progression.credits;
            Assert.IsTrue(mm.StartMission("mis_01_drive_tutorial"));
            for (int i = 0; i < 4; i++) mm.AdvanceActiveObjective(1);
            Assert.AreEqual(MissionStatus.Completed, mm.ActiveMission.Status);
            Assert.Greater(GameManager.Instance.CurrentSave.progression.credits, startCredits);

            var opGarage = SceneManager.LoadSceneAsync("Garage");
            while (!opGarage.isDone) yield return null;
            yield return null;
            Assert.IsNotNull(Object.FindFirstObjectByType<GarageUI>());
        }
    }
}
