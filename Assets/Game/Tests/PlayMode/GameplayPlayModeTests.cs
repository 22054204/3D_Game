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
            floor.transform.position = new Vector3(500f, -0.5f, 0f);
            floor.transform.localScale = new Vector3(120f, 1f, 120f);

            var vehGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            vehGo.transform.position = new Vector3(500f, 1.0f, 0f);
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
        public IEnumerator CombatArena_SidestepFacesPlayerThenResumesPatrol()
        {
            var gm = GameManager.Instance;
            gm.EnterCombat(CombatModeType.Survival, DifficultyLevel.Easy);
            yield return WaitForActivity("CombatArena");
            var bot = Object.FindFirstObjectByType<ProjectFreedom.AI.EnemyAIController>();
            var agent = bot.GetComponent<UnityEngine.AI.NavMeshAgent>();
            var walker = Object.FindFirstObjectByType<PlayerController>();
            var start = walker.transform.position;
            var actor = bot.GetComponent<CombatActor>();
            int initial = actor.ActiveWeapon.AmmoInClip;
            walker.TeleportTo(bot.transform.position + Vector3.back * 8f);
            float deadline = Time.time + 1f;
            while (bot.State != ProjectFreedom.AI.BotFsmState.Attack && Time.time < deadline) yield return null;
            Assert.AreEqual(ProjectFreedom.AI.BotFsmState.Attack, bot.State);
            Assert.IsFalse(agent.updateRotation);
            Vector3 origin = bot.transform.position;
            yield return new WaitForSeconds(.32f);
            Assert.AreEqual(initial, actor.ActiveWeapon.AmmoInClip, "Easy reaction window");
            yield return new WaitForSeconds(.6f);
            var direction = Vector3.ProjectOnPlane(walker.transform.position - bot.transform.position, Vector3.up);
            float angle = Vector3.Angle(bot.transform.forward, direction);
            float travel = Vector3.Distance(origin, bot.transform.position);
            Debug.Log($"[Sidestep] nav={agent.isOnNavMesh} angle={angle:F1} distance={travel:F2}");
            Assert.Less(angle, 25f);
            Assert.Greater(travel, .35f);
            Assert.Less(actor.ActiveWeapon.AmmoInClip, initial);
            walker.TeleportTo(start);
            yield return new WaitForSeconds(.35f);
            Assert.AreEqual(ProjectFreedom.AI.BotFsmState.Patrol, bot.State);
            Assert.IsTrue(agent.updateRotation);
            gm.EnterMainMenu();
            yield return WaitForActivity("MainMenu");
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

        private static IEnumerator WaitForActivity(string scene)
        {
            var gm = GameManager.Instance;
            float deadline = Time.realtimeSinceStartup + 25f;
            while (gm.SceneLoader.IsLoading && Time.realtimeSinceStartup < deadline) yield return null;
            yield return null;
            Assert.IsFalse(gm.SceneLoader.IsLoading);
            Assert.AreEqual(scene, SceneManager.GetActiveScene().name);
        }

        private static void Click(string name)
        {
            var go = GameObject.Find(name);
            Assert.IsNotNull(go, name);
            go.GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        }

        private static IEnumerator StartRace(RaceManager race)
        {
            Assert.IsTrue(race.IsCountdownActive);
            Assert.IsFalse(race.PlayerVehicle.CanDrive);
            float deadline = Time.realtimeSinceStartup + 12f;
            try
            {
                Time.timeScale = 5f;
                while (!race.IsRaceRunning && Time.realtimeSinceStartup < deadline) yield return null;
            }
            finally { Time.timeScale = 1f; }
            Assert.IsTrue(race.IsRaceRunning);
        }

        private static void FinishTrack(RaceManager race)
        {
            var racer = race.Tracker.GetRacer("player");
            int count = race.Tracker.TotalLaps * race.Tracker.CheckpointCount;
            for (int i = 0; i < count && !racer.Finished; i++)
                race.HandleCheckpointEntered(race.PlayerVehicle, racer.NextCheckpointIndex);
            Assert.IsTrue(race.IsRaceFinished);
            race.HandleCheckpointEntered(race.PlayerVehicle, 0);
        }

        private static CombatActor PlayerActor()
        {
            return System.Array.Find(Object.FindObjectsByType<CombatActor>(FindObjectsSortMode.None), a => a.IsPlayer);
        }

        private static void ClearGroup(CombatArenaManager arena)
        {
            var player = PlayerActor();
            Assert.IsNotNull(player);
            var bots = System.Array.FindAll(Object.FindObjectsByType<CombatActor>(FindObjectsSortMode.None), a => !a.IsPlayer);
            Assert.AreEqual(arena.AliveBotsCount, bots.Length);
            foreach (var bot in bots) bot.ReceiveDamage(1000f, player);
        }

        [UnityTest]
        public IEnumerator ArenaChallenges_MenuAndBeaconPayOnlyCatalogRewardAndPersist()
        {
            var gm = GameManager.Instance;
            string[] ids = { "mis_02_city_circuit", "mis_03_highway_sprint", "mis_04_offroad_rally",
                "mis_10_combat_arena", "mis_11_robot_survival" };
            var modes = new[] { RaceModeType.Circuit, RaceModeType.Sprint, RaceModeType.OffRoad };
            for (int index = 0; index < ids.Length; index++)
            {
                string id = ids[index];
                var def = MissionCatalog.CreateDefaultMissions().Find(m => m.id == id);
                for (int pass = 0; pass < 2; pass++)
                {
                    if (pass == 0)
                    {
                        gm.EnterMainMenu();
                        yield return WaitForActivity("MainMenu");
                        Click("BtnChallenges");
                        Click(id);
                    }
                    else
                    {
                        gm.EnterFreeRoam();
                        yield return WaitForActivity("OpenWorld");
                        var beacon = GameObject.Find("MissionBeacon_" + id).transform.position;
                        var walker = Object.FindFirstObjectByType<PlayerController>();
                        walker.TeleportTo(Vector3.MoveTowards(beacon, Vector3.zero, 5f));
                        yield return new WaitForSeconds(.2f);
                        string preview = GameObject.Find("Obj").GetComponent<UnityEngine.UI.Text>().text;
                        StringAssert.Contains(def.title, preview);
                        StringAssert.Contains("Enter to replay", preview);
                        StringAssert.Contains($"{(int)(def.rewardCredits * MissionInstanceState.ReplayRate)} CR", preview);
                        Assert.AreEqual("OpenWorld", SceneManager.GetActiveScene().name);
                        var probe = CreateTriggerProbe();
                        probe.position = beacon;
                        yield return new WaitForFixedUpdate();
                        yield return null;
                    }

                    yield return WaitForActivity(index < 3 ? "RacingArena" : "CombatArena");
                    var attempt = gm.ArenaMission;
                    Assert.IsNotNull(attempt, id);
                    Assert.AreEqual(id, attempt.Definition.id);
                    Assert.AreEqual(MissionStatus.Active, attempt.Status);
                    Assert.AreEqual(def.difficulty, gm.SelectedDifficulty);
                    var progress = gm.CurrentSave.progression;
                    int credits = progress.credits;
                    var expected = new ProgressionState { level = progress.level, xp = progress.xp };
                    float rate = progress.completedMissions.Contains(id) ? 0.35f : 1f;
                    ProgressionCalculator.AddExperience(expected, (int)(def.rewardXp * rate));
                    if (index < 3)
                    {
                        var race = Object.FindFirstObjectByType<RaceManager>();
                        Assert.AreSame(attempt, race.Challenge);
                        Assert.AreEqual(index, gm.SelectedTrackIndex);
                        Assert.AreEqual(modes[index], race.ActiveTrack.defaultMode);
                        Assert.AreEqual(modes[index], gm.SelectedRaceMode);
                        Assert.AreEqual(index == 0 ? 2 : 1, race.Tracker.TotalLaps);
                        yield return StartRace(race);
                        if (pass == 0)
                        {
                            var driver = race.Tracker.GetRacer("player");
                            var gates = race.ActiveTrack.checkpoints;
                            for (int lap = 1; lap <= race.Tracker.TotalLaps; lap++)
                            {
                                for (int gate = driver.NextCheckpointIndex; gate < gates.Length - 1; gate++)
                                    race.HandleCheckpointEntered(race.PlayerVehicle, driver.NextCheckpointIndex);
                                var end = gates[gates.Length - 1].transform.position;
                                var heading = (end - gates[gates.Length - 2].transform.position).normalized;
                                var body = race.PlayerVehicle.GetComponent<Rigidbody>();
                                body.position = end - heading * 11f;
                                body.rotation = Quaternion.LookRotation(heading);
                                yield return new WaitForSeconds(.15f);
                                string cue = GameObject.Find("CenterPrompt").GetComponent<UnityEngine.UI.Text>().text;
                                if (lap == race.Tracker.TotalLaps) Assert.AreEqual("Finish ahead", cue, id);
                                else
                                {
                                    StringAssert.Contains("after gate", cue);
                                    race.HandleCheckpointEntered(race.PlayerVehicle, driver.NextCheckpointIndex);
                                }
                            }
                        }
                        FinishTrack(race);
                    }
                    else
                    {
                        var arena = Object.FindFirstObjectByType<CombatArenaManager>();
                        Assert.AreSame(attempt, arena.Challenge);
                        Assert.AreEqual(index == 3 ? CombatModeType.ArenaChallenge : CombatModeType.Survival, arena.ActiveMode);
                        Assert.AreEqual(def.timeLimitSeconds, arena.TimeRemaining, 2f);
                        for (int wave = 0; wave < (index == 3 ? 1 : 3); wave++)
                        {
                            if (index == 4) Assert.AreEqual(wave, attempt.CurrentCount);
                            ClearGroup(arena);
                        }
                        Assert.IsTrue(arena.PlayerWon);
                    }
                    Assert.AreEqual(MissionStatus.Completed, attempt.Status);
                    Assert.AreEqual(GameState.Results, gm.State);
                    Assert.IsTrue(attempt.RewardGranted);
                    Assert.IsFalse(attempt.TryClaimReward(progress));
                    var saved = gm.SaveService.LoadOrCreate().progression;
                    Assert.AreEqual(credits + (int)(def.rewardCredits * rate), saved.credits, id);
                    Assert.AreEqual(expected.xp, saved.xp);
                    Assert.AreEqual(expected.level, saved.level);
                    Assert.AreEqual(1, saved.completedMissions.FindAll(x => x == id).Count);
                    Assert.AreEqual(1, saved.claimedRewardEvents.FindAll(x => x == "mission_" + id).Count);
                    Assert.IsTrue(ProgressionCalculator.IsUnlocked(saved, def.unlockItemId), def.unlockItemId);
                }
            }
            gm.EnterMainMenu();
            yield return WaitForActivity("MainMenu");
        }

        [UnityTest]
        public IEnumerator ArenaChallenges_FailureRestartAbandonAndStandaloneIsolation()
        {
            var gm = GameManager.Instance;
            int credits = gm.CurrentSave.progression.credits;
            gm.EnterChallenge("mis_03_highway_sprint");
            yield return WaitForActivity("RacingArena");
            var race = Object.FindFirstObjectByType<RaceManager>();
            var attempt = race.Challenge;
            yield return StartRace(race);
            attempt.Tick(attempt.Definition.timeLimitSeconds);
            yield return null;
            Assert.IsTrue(race.IsRaceFinished);
            Assert.AreEqual(MissionStatus.Failed, attempt.Status);
            Click("Retry");
            Assert.AreEqual(0, race.Challenge.CurrentCount);
            Assert.AreEqual(0f, race.Challenge.ElapsedSeconds);
            Assert.IsTrue(race.IsCountdownActive);
            attempt = race.Challenge;
            gm.PauseGame();
            Click("Restart");
            Assert.AreEqual(MissionStatus.Abandoned, attempt.Status);
            attempt = race.Challenge;
            gm.PauseGame();
            Click("FreeRoam");
            Assert.AreEqual(MissionStatus.Abandoned, attempt.Status);
            yield return WaitForActivity("OpenWorld");
            Assert.IsNull(gm.ArenaMission);
            Assert.IsNull(MissionManager.Instance.ActiveMission);

            gm.EnterChallenge("mis_10_combat_arena");
            yield return WaitForActivity("CombatArena");
            var arena = Object.FindFirstObjectByType<CombatArenaManager>();
            attempt = arena.Challenge;
            PlayerActor().ReceiveDamage(1000f, null);
            Assert.AreEqual(MissionStatus.Failed, attempt.Status);
            Assert.IsFalse(arena.PlayerWon);
            Click("Retry");
            Assert.IsFalse(PlayerActor().Health.IsDefeated);
            Assert.AreEqual(6, arena.AliveBotsCount);
            attempt = arena.Challenge;
            attempt.Tick(attempt.Definition.timeLimitSeconds);
            yield return null;
            Assert.AreEqual(GameState.Results, gm.State);
            Click("Retry");
            attempt = arena.Challenge;
            gm.EnterMainMenu();
            Assert.AreEqual(MissionStatus.Abandoned, attempt.Status);
            yield return WaitForActivity("MainMenu");
            Assert.AreEqual(credits, gm.CurrentSave.progression.credits);

            int completed = gm.CurrentSave.progression.completedMissions.Count;
            gm.EnterCombat(CombatModeType.ArenaChallenge, DifficultyLevel.Easy);
            yield return WaitForActivity("CombatArena");
            arena = Object.FindFirstObjectByType<CombatArenaManager>();
            Assert.IsNull(arena.Challenge);
            ClearGroup(arena);
            Assert.IsTrue(arena.PlayerWon);
            gm.EnterRacing(RaceModeType.TimeTrial, 1, DifficultyLevel.Medium);
            yield return WaitForActivity("RacingArena");
            race = Object.FindFirstObjectByType<RaceManager>();
            Assert.IsNull(race.Challenge);
            yield return StartRace(race);
            FinishTrack(race);
            Assert.AreEqual(completed, gm.SaveService.LoadOrCreate().progression.completedMissions.Count);
            Assert.Greater(gm.CurrentSave.progression.credits, credits);
            gm.EnterMainMenu();
            yield return WaitForActivity("MainMenu");
        }

        [UnityTest]
        public IEnumerator OpenWorld_RangeAndRelayRequireEachStageAndPersist()
        {
            var gm = GameManager.Instance;
            gm.EnterChallenge("mis_09_target_practice");
            yield return WaitForActivity("OpenWorld");
            var mm = MissionManager.Instance;
            var range = Object.FindObjectsByType<TargetDummy>(FindObjectsSortMode.None);
            Assert.AreEqual(4, range.Length);
            for (int round = 0; round < 3; round++)
            {
                foreach (var target in range)
                {
                    target.RegisterHit(1f);
                    target.RegisterHit(1f);
                }
                Assert.AreEqual((round + 1) * 4, mm.ActiveMission.CurrentCount);
                yield return new WaitForSeconds(0.4f);
            }
            Assert.AreEqual(MissionStatus.Completed, mm.ActiveMission.Status);
            Assert.Contains("wpn_rapid", gm.SaveService.LoadOrCreate().progression.unlockedWeapons);
            // Do not leave a second player inside the final hub gate during this test.
            Object.FindFirstObjectByType<PlayerController>().TeleportTo(new Vector3(0f, 1.2f, 12f));
            var walker = CreateTriggerProbe();
            var car = CreateTriggerProbe();
            car.tag = "Untagged";
            var driver = car.gameObject.AddComponent<VehicleController>();
            driver.enabled = false;
            driver.SetPlayerDriven(true);
            var gates = System.Array.FindAll(Object.FindObjectsByType<ObjectiveGate>(FindObjectsSortMode.None),
                g => g.targetMissionId == MissionManager.RelayId);
            System.Array.Sort(gates, (a, b) => string.CompareOrdinal(a.name, b.name));
            Assert.IsTrue(mm.StartMission(MissionManager.RelayId));
            yield return null;
            yield return Visit(walker, gates[0]);
            yield return Visit(car, gates[2]);
            Assert.AreEqual(0, mm.ActiveMission.CurrentCount);
            yield return Visit(car, gates[0]);
            Assert.AreEqual(4, mm.TargetsRemaining);
            mm.RetryActiveMission();
            Assert.AreEqual(0, mm.TargetsRemaining);
            yield return null;
            yield return Visit(car, gates[0]);
            yield return Visit(walker, gates[1]);
            Assert.AreEqual(1, mm.ActiveMission.CurrentCount);
            var drones = System.Array.FindAll(Object.FindObjectsByType<TargetDummy>(FindObjectsSortMode.None), d => d.SingleUse);
            Assert.AreEqual(4, drones.Length);
            foreach (var drone in drones) drone.RegisterHit(1f);
            yield return null;
            Assert.AreEqual(2, mm.ActiveMission.CurrentCount);
            yield return Visit(car, gates[1]);
            Assert.AreEqual(2, mm.ActiveMission.CurrentCount);
            yield return Visit(walker, gates[1]);
            Assert.AreEqual(3, mm.ActiveMission.CurrentCount);
            yield return Visit(car, gates[2]);
            Assert.AreEqual(MissionStatus.Completed, mm.ActiveMission.Status);
            var saved = gm.SaveService.LoadOrCreate().progression;
            Assert.Contains(MissionManager.RelayId, saved.completedMissions);
            Assert.Contains("col_gold", saved.unlockedColors);
            Object.Destroy(walker.gameObject);
            Object.Destroy(car.gameObject);
        }

        [UnityTest]
        public IEnumerator RacingArena_GridHoldsAndRivalsFinishEachTrackThroughPhysics()
        {
            var gm = GameManager.Instance;
            var modes = new[] { RaceModeType.Circuit, RaceModeType.Sprint, RaceModeType.OffRoad };
            int totalFinished = 0;
            for (int i = 0; i < modes.Length; i++)
            {
                gm.EnterRacing(modes[i], i, DifficultyLevel.Medium);
                yield return WaitForActivity("RacingArena");
                var race = Object.FindFirstObjectByType<RaceManager>();
                Vector3 start = race.PlayerVehicle.transform.position;
                yield return new WaitForSeconds(0.7f);
                Assert.Less(Vector3.ProjectOnPlane(race.PlayerVehicle.transform.position - start, Vector3.up).magnitude, 0.35f);
                yield return StartRace(race);
                var map = Object.FindFirstObjectByType<ProjectFreedom.Map.MinimapController>();
                var racer = race.Tracker.GetRacer("player");
                Assert.AreSame(race.ActiveTrack.checkpoints[racer.NextCheckpointIndex].transform, map.Objective);
                try
                {
                    Time.timeScale = 8f;
                    float deadline = Time.realtimeSinceStartup + 45f;
                    while (race.RaceElapsedSeconds < 105f && Time.realtimeSinceStartup < deadline)
                    {
                        int finished = 0;
                        for (int n = 1; n <= 4; n++)
                            if (race.Tracker.GetRacer("ai_" + n).Finished) finished++;
                        if (finished == 4) break;
                        yield return new WaitForSeconds(1f);
                    }
                }
                finally { Time.timeScale = 1f; }
                int finishers = 0;
                for (int n = 1; n <= 4; n++)
                {
                    var rival = race.Tracker.GetRacer("ai_" + n);
                    Debug.Log($"[RivalAudit] {modes[i]} {n} gates={rival.ValidatedCheckpointsTotal} time={rival.FinishTimeSeconds:F2}");
                    if (rival.Finished) finishers++;
                }
                totalFinished += finishers;
                if (finishers != 4)
                    foreach (var ai in Object.FindObjectsByType<ProjectFreedom.AI.RacingAIController>(FindObjectsSortMode.None))
                        Debug.Log($"[RivalPosition] {modes[i]} {ai.transform.position} speed={ai.GetComponent<VehicleController>().CurrentSpeedKmh}");
            }
            gm.EnterMainMenu();
            yield return WaitForActivity("MainMenu");
            Assert.AreEqual(12, totalFinished);
        }

        [UnityTest]
        public IEnumerator TouchControls_PauseAndMapSwitchReleaseHeldInputs()
        {
            GameManager.Instance.EnterFreeRoam();
            yield return WaitForActivity("OpenWorld");
            var input = InputManager.Instance;
            input.SetTouchSprint(true);
            input.SetTouchFire(true);
            input.SetTouchMove(Vector2.up);
            yield return null;
            Assert.IsTrue(input.SprintHeld);
            Assert.IsTrue(input.FireHeld);
            GameManager.Instance.PauseGame();
            GameManager.Instance.ResumeGame();
            yield return null;
            Assert.IsFalse(input.FireHeld);
            Assert.IsFalse(input.SprintHeld);
            Assert.AreEqual(Vector2.zero, input.MoveInput);
            input.SetActionMap(InputActionMapMode.Vehicle);
            input.TriggerTouchCamera();
            input.TriggerTouchReset();
            input.SetTouchVehicleControls(1f, 0, 0, false, true);
            yield return null;
            Assert.IsTrue(input.CameraSwitchPressed && input.VehicleResetPressed);
            yield return null;
            Assert.IsFalse(input.CameraSwitchPressed || input.VehicleResetPressed);
            input.SetActionMap(InputActionMapMode.OnFoot);
            input.SetActionMap(InputActionMapMode.Vehicle);
            yield return null;
            Assert.AreEqual(0f, input.VehicleThrottle);
            Assert.IsFalse(input.VehicleBoost);
            input.SetActionMap(InputActionMapMode.OnFoot);
            GameManager.Instance.EnterMainMenu();
            yield return WaitForActivity("MainMenu");
        }

        [UnityTest]
        public IEnumerator Garage_UpgradesAndSelectionsSurviveSceneChanges()
        {
            var gm = GameManager.Instance;
            var save = gm.CurrentSave;
            save.progression.credits = Mathf.Max(save.progression.credits, 1500);
            save.selectedVehicleId = "veh_sedan";
            save.selectedVehicleColorId = "col_azure";
            save.selectedWeaponId = "wpn_standard";
            save.selectedOutfitId = "outfit_ranger";
            gm.EnterGarage();
            yield return WaitForActivity("Garage");
            Click("UpgradeVeh");
            Click("CycleColor");
            Click("CycleOutfit");
            Click("CycleWeapon");
            var saved = gm.SaveService.LoadOrCreate();
            Assert.AreEqual(1, ProgressionCalculator.GetUpgradeTier(saved.progression, "veh_sedan"));
            Assert.AreEqual("col_crimson", saved.selectedVehicleColorId);
            Assert.AreEqual("outfit_tactical", saved.selectedOutfitId);
            Assert.AreEqual("wpn_rapid", saved.selectedWeaponId);
            Click("ToFreeRoam");
            yield return WaitForActivity("OpenWorld");
            Assert.AreEqual(saved.selectedWeaponId, PlayerActor().ActiveWeapon.Stats.id);
            gm.EnterGarage();
            yield return WaitForActivity("Garage");
            Click("CycleColor");
            Assert.AreEqual("col_lime", gm.SaveService.LoadOrCreate().selectedVehicleColorId);
            Click("BackMenu");
            yield return WaitForActivity("MainMenu");
        }

        [UnityTest]
        public IEnumerator Standalone_TargetAndFreeForAllFinishWithoutCampaignCredit()
        {
            var gm = GameManager.Instance;
            int completed = gm.CurrentSave.progression.completedMissions.Count;
            gm.EnterCombat(CombatModeType.TargetChallenge, DifficultyLevel.Medium);
            yield return WaitForActivity("CombatArena");
            var arena = Object.FindFirstObjectByType<CombatArenaManager>();
            var targets = Object.FindObjectsByType<TargetDummy>(FindObjectsSortMode.None);
            Assert.AreEqual(6, targets.Length);
            foreach (var target in targets) target.RegisterHit(1f);
            yield return new WaitForSeconds(0.4f);
            foreach (var target in targets) target.RegisterHit(1f);
            Assert.IsTrue(arena.PlayerWon);
            Assert.AreEqual(12, arena.Score);
            gm.EnterCombat(CombatModeType.FreeForAll, DifficultyLevel.Medium);
            yield return WaitForActivity("CombatArena");
            arena = Object.FindFirstObjectByType<CombatArenaManager>();
            ClearGroup(arena);
            Assert.AreEqual(4, arena.AliveBotsCount);
            ClearGroup(arena);
            Assert.IsTrue(arena.PlayerWon);
            Assert.AreEqual(8, arena.Score);
            Assert.AreEqual(completed, gm.SaveService.LoadOrCreate().progression.completedMissions.Count);
            gm.EnterMainMenu();
            yield return WaitForActivity("MainMenu");
        }

        [UnityTest]
        public IEnumerator OpenWorld_TutorialDriverReachesGatesAndMapFollowsVehicle()
        {
            var gm = GameManager.Instance;
            gm.EnterChallenge("mis_01_drive_tutorial");
            yield return WaitForActivity("OpenWorld");
            yield return new WaitForSeconds(0.3f);
            var map = Object.FindFirstObjectByType<ProjectFreedom.Map.MinimapController>();
            Assert.AreEqual("veh_sedan", map.Objective.GetComponent<VehicleController>().VehicleId);
            yield return RuntimeSmokeAuditor.DriveTutorial();
            Assert.GreaterOrEqual(MissionManager.Instance.ActiveMission.CurrentCount, 2);
            Assert.IsNotNull(map.Objective.GetComponent<ObjectiveGate>());
            Assert.AreEqual("Recreational Hub", map.LocationLabel);
            gm.EnterCombat(CombatModeType.TargetChallenge, DifficultyLevel.Easy);
            yield return WaitForActivity("CombatArena");
            yield return null;
            map = Object.FindFirstObjectByType<ProjectFreedom.Map.MinimapController>();
            Assert.AreEqual("Industrial Arena", map.LocationLabel);
            gm.EnterMainMenu();
            yield return WaitForActivity("MainMenu");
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
            if (!probe.isKinematic) probe.WakeUp();
            yield return new WaitForFixedUpdate();
            yield return null;
            // A moving vehicle must not collide with the parked pedestrian probe.
            probe.position = probe.CompareTag("Player") ? Vector3.up * 100f : Vector3.up * 150f;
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
                Assert.IsTrue(mm.StartMission(definition.id));
                var gates = System.Array.FindAll(Object.FindObjectsByType<ObjectiveGate>(FindObjectsSortMode.None),
                    gate => gate.targetMissionId == definition.id);
                Assert.AreEqual(definition.targetCount, gates.Length, definition.id);
                yield return null;
                if (definition.id == MissionManager.DeliveryId)
                {
                    System.Array.Sort(gates, (a, b) => mm.IsDeliveryStop(b).CompareTo(mm.IsDeliveryStop(a)));
                    yield return Visit(car, gates[1]);
                    Assert.AreEqual(0, mm.ActiveMission.CurrentCount);
                }
                if (definition.id == MissionManager.ParkingId || definition.id == MissionManager.RampsId)
                {
                    car.isKinematic = false;
                    car.useGravity = false;
                    car.linearVelocity = definition.id == MissionManager.ParkingId ? Vector3.forward * 9f : Vector3.zero;
                    yield return Visit(car, gates[0]);
                    Assert.AreEqual(0, mm.ActiveMission.CurrentCount);
                    car.linearVelocity = definition.id == MissionManager.RampsId ? Vector3.forward * 10f : Vector3.zero;
                }
                yield return Visit(driving ? walker : car, gates[0]);
                Assert.AreEqual(0, mm.ActiveMission.CurrentCount, definition.id);
                int visited = 0;
                foreach (var gate in gates)
                {
                    if (definition.id == MissionManager.ParkingId)
                    {
                        car.position = gate.transform.position;
                        car.linearVelocity = Vector3.forward * 8f;
                        yield return new WaitForFixedUpdate();
                        Assert.AreEqual(visited, mm.ActiveMission.CurrentCount, "A drive-through cannot count as parking");
                        car.position = gate.transform.position;
                        car.linearVelocity = Vector3.zero;
                    }
                    if (definition.id == MissionManager.RampsId) car.linearVelocity = Vector3.forward * 10f;
                    yield return Visit(driving ? car : walker, gate);
                    Assert.AreEqual(++visited, mm.ActiveMission.CurrentCount, gate.name);
                }
                car.isKinematic = true;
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
