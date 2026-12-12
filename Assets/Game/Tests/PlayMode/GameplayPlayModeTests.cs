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
using ProjectFreedom.World;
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
            if (Object.FindFirstObjectByType<AudioListener>() == null) camGo.AddComponent<AudioListener>();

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
            if (Object.FindFirstObjectByType<AudioListener>() == null) camGo.AddComponent<AudioListener>();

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

        private static Rigidbody CreateTriggerProbe()
        {
            var probe = new GameObject("Mission trigger probe");
            probe.transform.position = Vector3.up * 100f;
            probe.tag = "Player";
            probe.AddComponent<SphereCollider>().radius = 0.3f;
            var body = probe.AddComponent<Rigidbody>();
            body.isKinematic = true;
            return body;
        }

        private static IEnumerator Visit(Rigidbody probe, Component objective)
        {
            probe.position = objective.transform.position;
            yield return new WaitForFixedUpdate();
            yield return null;
            probe.position = Vector3.up * 100f;
            yield return new WaitForFixedUpdate();
            yield return null;
        }

        [UnityTest]
        public IEnumerator OpenWorld_GatesResetOnRestartTimeoutAndReplay()
        {
            var gm = GameManager.Instance;
            gm.SetState(GameState.Playing);
            yield return SceneManager.LoadSceneAsync("OpenWorld");
            yield return null;
            var mm = MissionManager.Instance;
            const string id = "mis_01_drive_tutorial";
            var gates = System.Array.FindAll(Object.FindObjectsByType<ObjectiveGate>(FindObjectsSortMode.None),
                gate => gate.targetMissionId == id);
            Assert.AreEqual(4, gates.Length);
            var probe = CreateTriggerProbe();
            Assert.IsTrue(mm.StartMission(id));
            yield return null;
            yield return Visit(probe, gates[0]);
            Assert.AreEqual(0, mm.ActiveMission.CurrentCount, "Walking through a driving gate should not count.");
            probe.tag = "Untagged";
            var vehicle = probe.gameObject.AddComponent<VehicleController>();
            vehicle.enabled = false;
            vehicle.SetPlayerDriven(true);
            yield return Visit(probe, gates[0]);
            yield return Visit(probe, gates[0]);
            Assert.AreEqual(1, mm.ActiveMission.CurrentCount);

            gm.PauseGame();
            mm.RetryActiveMission();
            gm.ResumeGame();
            yield return null;
            Assert.AreEqual(0, mm.ActiveMission.CurrentCount);
            yield return Visit(probe, gates[0]);
            Assert.AreEqual(1, mm.ActiveMission.CurrentCount);
            mm.ActiveMission.Tick(mm.ActiveMission.Definition.timeLimitSeconds);
            Assert.AreEqual(MissionStatus.Failed, mm.ActiveMission.Status);
            mm.RetryActiveMission();
            yield return null;
            foreach (var gate in gates) yield return Visit(probe, gate);
            Assert.AreEqual(MissionStatus.Completed, mm.ActiveMission.Status);
            Assert.IsTrue(mm.StartMission(id));
            yield return null;
            yield return Visit(probe, gates[0]);
            Assert.AreEqual(1, mm.ActiveMission.CurrentCount);
            Object.Destroy(probe.gameObject);
        }

        [UnityTest]
        public IEnumerator OpenWorld_DrivingAndAgilityGatesRequireCorrectTravelMode()
        {
            GameManager.Instance.SetState(GameState.Playing);
            yield return SceneManager.LoadSceneAsync("OpenWorld");
            yield return null;
            var mm = MissionManager.Instance;
            var allGates = Object.FindObjectsByType<ObjectiveGate>(FindObjectsSortMode.None);
            var walker = CreateTriggerProbe();
            var car = CreateTriggerProbe();
            car.tag = "Untagged";
            var driver = car.gameObject.AddComponent<VehicleController>();
            driver.enabled = false;
            driver.SetPlayerDriven(true);

            foreach (var definition in mm.Catalog)
            {
                bool driving = definition.category == MissionCategory.DrivingChallenge;
                if (!driving && definition.id != "mis_13_obstacle_course") continue;
                var gates = System.Array.FindAll(allGates, gate => gate.targetMissionId == definition.id);
                Assert.AreEqual(definition.targetCount, gates.Length, definition.id);
                Assert.IsTrue(mm.StartMission(definition.id));
                yield return null;
                yield return Visit(driving ? walker : car, gates[0]);
                Assert.AreEqual(0, mm.ActiveMission.CurrentCount, definition.id);
                foreach (var gate in gates) yield return Visit(driving ? car : walker, gate);
                Assert.AreEqual(MissionStatus.Completed, mm.ActiveMission.Status, definition.id);
                Assert.Contains(definition.id, GameManager.Instance.SaveService.LoadOrCreate().progression.completedMissions);
            }
            Object.Destroy(walker.gameObject);
            Object.Destroy(car.gameObject);
        }

        [UnityTest]
        public IEnumerator OpenWorld_ShardChallengeRestoresPickupsWithoutDuplicatingRewards()
        {
            var gm = GameManager.Instance;
            gm.SetState(GameState.Playing);
            yield return SceneManager.LoadSceneAsync("OpenWorld");
            yield return null;
            var mm = MissionManager.Instance;
            var shards = Object.FindObjectsByType<CollectibleShard>(FindObjectsSortMode.None);
            Assert.AreEqual(6, shards.Length);
            var probe = CreateTriggerProbe();
            var progress = gm.CurrentSave.progression;
            int before = progress.collectiblesFound;
            int credits = progress.credits;
            yield return Visit(probe, shards[0]);
            Assert.AreEqual(before + 1, progress.collectiblesFound);
            Assert.AreEqual(credits + 60, progress.credits);

            Assert.IsTrue(mm.StartMission("mis_12_hidden_beacons"));
            yield return null;
            yield return Visit(probe, shards[0]);
            yield return Visit(probe, shards[0]);
            Assert.AreEqual(1, mm.ActiveMission.CurrentCount);
            Assert.AreEqual(credits + 60, progress.credits);
            mm.RetryActiveMission();
            yield return null;
            foreach (var shard in shards) yield return Visit(probe, shard);
            Assert.AreEqual(MissionStatus.Completed, mm.ActiveMission.Status);
            Assert.AreEqual(before + 6, progress.collectiblesFound);
            Assert.AreEqual(credits + 6 * 60 + mm.ActiveMission.Definition.rewardCredits, progress.credits);
            Object.Destroy(probe.gameObject);

            yield return SceneManager.LoadSceneAsync("OpenWorld");
            yield return null;
            foreach (var shard in Object.FindObjectsByType<CollectibleShard>(FindObjectsSortMode.None))
                Assert.IsFalse(shard.GetComponent<Collider>().enabled, "Claimed shards should stay hidden in free roam.");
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
