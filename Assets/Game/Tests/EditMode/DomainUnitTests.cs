using System;
using System.IO;
using NUnit.Framework;
using ProjectFreedom.Domain;

namespace ProjectFreedom.Tests.EditMode
{
    public class DomainUnitTests
    {
        [Test]
        public void Progression_XpLevelUpAndIdempotentRewards()
        {
            var prog = new ProgressionState();
            int startCredits = prog.credits;

            var reward = new RewardGrant(200, 150, "veh_sports", "ach_test");
            Assert.IsTrue(ProgressionCalculator.GrantEventReward(prog, "evt_1", reward, allowReplayReward: false));
            Assert.AreEqual(startCredits + 200, prog.credits);
            Assert.AreEqual(2, prog.level);
            Assert.IsTrue(prog.unlockedVehicles.Contains("veh_sports"));
            Assert.IsTrue(prog.achievements.Contains("ach_test"));

            // Duplicate event without replay must grant nothing
            int creditsAfterFirst = prog.credits;
            Assert.IsFalse(ProgressionCalculator.GrantEventReward(prog, "evt_1", reward, allowReplayReward: false));
            Assert.AreEqual(creditsAfterFirst, prog.credits);

            // Replay event grants reduced credits only, never duplicates unlocks
            Assert.IsTrue(ProgressionCalculator.GrantEventReward(prog, "evt_1", reward, allowReplayReward: true, replayMultiplier: 0.25f));
            Assert.AreEqual(creditsAfterFirst + 50, prog.credits);
        }

        [Test]
        public void Combat_HealthShieldAndWeaponReload()
        {
            var health = new HealthModel(100f, 50f);
            float dealt = health.ApplyDamage(30f);
            Assert.AreEqual(30f, dealt, 0.01f);
            Assert.AreEqual(20f, health.CurrentShield, 0.01f);
            Assert.AreEqual(100f, health.CurrentHealth, 0.01f);

            health.ApplyDamage(120f);
            Assert.AreEqual(0f, health.CurrentShield, 0.01f);
            Assert.AreEqual(0f, health.CurrentHealth, 0.01f);
            Assert.IsTrue(health.IsDefeated);

            var weapon = new WeaponState(WeaponStats.CreateDefault(WeaponCategory.PrecisionBlaster));
            Assert.AreEqual(8, weapon.AmmoInClip);
            for (int i = 0; i < 8; i++)
            {
                Assert.IsTrue(weapon.TryFire(out float dmg));
                Assert.AreEqual(55f, dmg, 0.01f);
                weapon.Tick(weapon.Stats.fireInterval + 0.01f);
            }
            Assert.IsTrue(weapon.IsReloading);
            weapon.Tick(weapon.Stats.reloadDuration + 0.05f);
            Assert.IsFalse(weapon.IsReloading);
            Assert.AreEqual(8, weapon.AmmoInClip);
        }

        [Test]
        public void Racing_LookAheadEndsAtTheFinish()
        {
            foreach (bool circuit in new[] { false, true })
            {
                var race = new RaceProgressTracker(3, circuit ? 2 : 1, circuit);
                var driver = race.RegisterRacer("ai", "Rival", false);
                for (int lap = 1; lap <= race.TotalLaps; lap++)
                {
                    Assert.AreEqual(1, race.FollowingCheckpoint(driver).Value);
                    race.PassCheckpoint("ai", 0, 10f * lap);
                    Assert.AreEqual(2, race.FollowingCheckpoint(driver).Value);
                    race.PassCheckpoint("ai", 1, 10f * lap + 1f);
                    if (lap < race.TotalLaps) Assert.AreEqual(0, race.FollowingCheckpoint(driver).Value);
                    else Assert.IsFalse(race.FollowingCheckpoint(driver).HasValue);
                    race.PassCheckpoint("ai", 2, 10f * lap + 2f);
                }
                Assert.IsTrue(driver.Finished);
                Assert.IsFalse(race.FollowingCheckpoint(driver).HasValue);
            }
        }

        [Test]
        public void Racing_OrderedCheckpointsRejectsSkipAndRanksCorrectly()
        {
            var tracker = new RaceProgressTracker(checkpointCount: 3, totalLaps: 2, isCircuit: true);
            tracker.RegisterRacer("player", "Player", true);
            tracker.RegisterRacer("ai1", "Rival 1", false);

            // Skipping checkpoint 0 -> must return WrongOrder
            Assert.AreEqual(CheckpointValidationResult.WrongOrder, tracker.PassCheckpoint("player", 1, 5f));

            // AI completes lap 1 before player
            Assert.AreEqual(CheckpointValidationResult.ValidCheckpoint, tracker.PassCheckpoint("ai1", 0, 4f));
            Assert.AreEqual(CheckpointValidationResult.ValidCheckpoint, tracker.PassCheckpoint("ai1", 1, 8f));
            Assert.AreEqual(CheckpointValidationResult.LapCompleted, tracker.PassCheckpoint("ai1", 2, 12f));

            Assert.AreEqual(1, tracker.GetRacerPosition("ai1"));
            Assert.AreEqual(2, tracker.GetRacerPosition("player"));

            // AI finishes lap 2
            tracker.PassCheckpoint("ai1", 0, 16f);
            tracker.PassCheckpoint("ai1", 1, 20f);
            Assert.AreEqual(CheckpointValidationResult.RaceFinished, tracker.PassCheckpoint("ai1", 2, 24f));
            Assert.AreEqual(1, tracker.GetRacer("ai1").FinalRank);

            // Player finishes after AI
            tracker.PassCheckpoint("player", 0, 10f);
            tracker.PassCheckpoint("player", 1, 15f);
            tracker.PassCheckpoint("player", 2, 21f);
            tracker.PassCheckpoint("player", 0, 26f);
            tracker.PassCheckpoint("player", 1, 30f);
            Assert.AreEqual(CheckpointValidationResult.RaceFinished, tracker.PassCheckpoint("player", 2, 35f));
            Assert.AreEqual(2, tracker.GetRacer("player").FinalRank);
            Assert.IsTrue(tracker.AllRacersFinished());
        }

        [Test]
        public void Missions_LifecycleAndNoDuplicateRewards()
        {
            var catalog = MissionCatalog.CreateDefaultMissions();
            Assert.GreaterOrEqual(catalog.Count, 12);

            var prog = new ProgressionState();
            var mission = new MissionInstanceState(catalog[0]);
            Assert.IsTrue(mission.Start());
            for (int i = 0; i < catalog[0].targetCount; i++)
            {
                mission.AdvanceProgress(1);
            }
            Assert.AreEqual(MissionStatus.Completed, mission.Status);
            int before = prog.credits;
            Assert.IsTrue(mission.TryClaimReward(prog));
            Assert.IsFalse(mission.TryClaimReward(prog));
            Assert.AreEqual(before + catalog[0].rewardCredits, prog.credits);
        }

        [Test]
        public void Persistence_AtomicSaveBackupAndCorruptRecovery()
        {
            string dir = Path.Combine(Path.GetTempPath(), "pf_test_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            try
            {
                string path = Path.Combine(dir, "save.json");
                Assert.IsTrue(AtomicSaveStorage.SaveRawAtomic(path, "{\"v\":1}"));
                Assert.IsTrue(AtomicSaveStorage.SaveRawAtomic(path, "{\"v\":2}"));

                // Corrupt main file
                File.WriteAllText(path, "{corrupt_json");

                bool ok = AtomicSaveStorage.TryLoadWithFallback(
                    path,
                    raw => raw.Contains("\"v\":1") ? "backup_v1" : throw new Exception("bad"),
                    out string loaded,
                    out bool fromBackup);

                Assert.IsTrue(ok);
                Assert.IsTrue(fromBackup);
                Assert.AreEqual("backup_v1", loaded);
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void Quality_IrisXeDefaultsToLowAndSanitizesSettings()
        {
            Assert.AreEqual(QualityPresetLevel.Low, QualityRecommendation.RecommendPreset("Intel(R) Iris(R) Xe Graphics", 16000));
            Assert.AreEqual(QualityPresetLevel.High, QualityRecommendation.RecommendPreset("NVIDIA GeForce RTX 4060", 16000));

            var settings = new GameSettingsData
            {
                renderScale = 99f,
                targetFps = 999,
                reducedMotion = true,
                cameraShakeStrength = 0.8f
            };
            settings.Sanitize();
            Assert.AreEqual(1.0f, settings.renderScale, 0.001f);
            Assert.AreEqual(30, settings.targetFps);
            Assert.AreEqual(0f, settings.cameraShakeStrength, 0.001f);
        }

        [Test]
        public void Garage_PurchaseIsAtomicAndKeepsLegacyWallet()
        {
            var save = SaveData.CreateDefault();
            var p = save.progression;
            p.credits = 510;
            p.claimedRewardEvents.Add("mission_mis_01_drive_tutorial");
            SaveMigrationAndValidation.MigrateAndSanitize(save);
            Assert.IsFalse(ProgressionCalculator.TryEquipVehicle(save, "veh_badkey"));
            Assert.IsFalse(ProgressionCalculator.TryEquipVehicle(save, "veh_zenith"));
            Assert.AreEqual(510,p.credits);
            Assert.AreEqual("veh_sedan",save.selectedVehicleId);
            Assert.IsTrue(ProgressionCalculator.TryEquipVehicle(save, "veh_sports"));
            Assert.IsTrue(ProgressionCalculator.TryEquipVehicle(save, "veh_sports"));
            Assert.AreEqual(10,p.credits);
            Assert.AreEqual(2,p.unlockedVehicles.Count);
            Assert.AreEqual("veh_sports",save.selectedVehicleId);
            Assert.AreEqual(1,p.claimedRewardEvents.Count);
            var ids = new System.Collections.Generic.HashSet<string>();
            var types = new System.Collections.Generic.HashSet<VehicleArchetype>();
            foreach(var v in GameCatalog.GetVehicles())
            {
                Assert.IsTrue(ids.Add(v.id));
                types.Add(v.archetype);
                Assert.IsTrue(v.creditCost>=0 && v.offroadGripMultiplier>0 && v.Toughness>0);
                Assert.IsTrue(v.HalfLength>1.5f && v.BodyHeight>1);
            }
            Assert.AreEqual(18,ids.Count);
            Assert.AreEqual(9,types.Count);
        }

        [Test]
        public void Catalog_ContainsRequiredVehiclesWeaponsAndMissions()
        {
            var vehicles = GameCatalog.GetVehicles();
            Assert.GreaterOrEqual(vehicles.Count, 3);

            var missions = MissionCatalog.CreateDefaultMissions();
            Assert.GreaterOrEqual(missions.Count, 14);

            var ids = new System.Collections.Generic.HashSet<string>();
            for (int i = 0; i < missions.Count; i++)
            {
                Assert.IsTrue(ids.Add(missions[i].id));
                Assert.GreaterOrEqual(missions[i].targetCount, 1);
            }

            Assert.GreaterOrEqual(GameCatalog.GetColors().Count, 6);
            Assert.GreaterOrEqual(GameCatalog.GetOutfits().Count, 3);
        }
    }
}
