using System;
using System.Collections.Generic;

namespace ProjectFreedom.Domain
{
    [Serializable]
    public class MissionDefinition
    {
        public string id;
        public string title;
        public string description;
        public MissionCategory category;
        public DifficultyLevel difficulty;
        public string prerequisiteMissionId;
        public int targetCount;
        public float timeLimitSeconds;
        public int rewardCredits;
        public int rewardXp;
        public string unlockItemId;
        public string districtName;
    }

    public class MissionInstanceState
    {
        public const float ReplayRate = 0.35f;
        public MissionDefinition Definition { get; }
        public MissionStatus Status { get; private set; } = MissionStatus.NotStarted;
        public int CurrentCount { get; private set; } = 0;
        public float ElapsedSeconds { get; private set; } = 0f;
        public bool RewardGranted { get; private set; } = false;

        public MissionInstanceState(MissionDefinition def)
        {
            Definition = def ?? throw new ArgumentNullException(nameof(def));
        }

        public bool Start()
        {
            if (Status == MissionStatus.Active) return false;
            Status = MissionStatus.Active;
            CurrentCount = 0;
            ElapsedSeconds = 0f;
            RewardGranted = false;
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (Status != MissionStatus.Active || deltaTime <= 0f) return;
            ElapsedSeconds += deltaTime;
            if (Definition.timeLimitSeconds > 0f && ElapsedSeconds >= Definition.timeLimitSeconds)
            {
                Fail();
            }
        }

        public bool AdvanceProgress(int delta = 1)
        {
            if (Status != MissionStatus.Active || delta <= 0) return false;
            CurrentCount = Math.Min(Definition.targetCount, CurrentCount + delta);
            if (CurrentCount >= Definition.targetCount)
            {
                Status = MissionStatus.Completed;
            }
            return true;
        }

        public bool Fail()
        {
            if (Status != MissionStatus.Active) return false;
            Status = MissionStatus.Failed;
            return true;
        }

        public bool Abandon()
        {
            if (Status != MissionStatus.Active) return false;
            Status = MissionStatus.Abandoned;
            return true;
        }

        public bool TryClaimReward(ProgressionState progression)
        {
            if (Status != MissionStatus.Completed || RewardGranted || progression == null) return false;
            RewardGranted = true;
            if (!progression.completedMissions.Contains(Definition.id))
            {
                progression.completedMissions.Add(Definition.id);
            }
            var grant = new RewardGrant(
                Definition.rewardCredits,
                Definition.rewardXp,
                Definition.unlockItemId,
                string.Empty);
            ProgressionCalculator.GrantEventReward(progression, $"mission_{Definition.id}", grant, allowReplayReward: true, replayMultiplier: ReplayRate);
            ProgressionCalculator.EvaluateMilestoneAchievements(progression);
            return true;
        }
    }

    public static class MissionCatalog
    {
        public static List<MissionDefinition> CreateDefaultMissions()
        {
            return new List<MissionDefinition>
            {
                new MissionDefinition { id = "mis_01_drive_tutorial", title = "Horizon License Run", description = "Enter a vehicle and drive through 4 training gates.", category = MissionCategory.Tutorial, difficulty = DifficultyLevel.Easy, targetCount = 4, timeLimitSeconds = 120f, rewardCredits = 150, rewardXp = 100, unlockItemId = "col_amber", districtName = "Recreational Zone" },
                new MissionDefinition { id = "mis_02_city_circuit", title = "Metro District Circuit", description = "Complete 2 laps around the Urban District circuit against AI rivals.", category = MissionCategory.Racing, difficulty = DifficultyLevel.Easy, targetCount = 1, timeLimitSeconds = 240f, rewardCredits = 300, rewardXp = 180, unlockItemId = "veh_sports", districtName = "Urban District" },
                new MissionDefinition { id = "mis_03_highway_sprint", title = "Coastal Highway Sprint", description = "Race point-to-point from Urban Plaza to Rocky Canyon.", category = MissionCategory.Racing, difficulty = DifficultyLevel.Medium, targetCount = 1, timeLimitSeconds = 180f, rewardCredits = 350, rewardXp = 220, unlockItemId = "col_cobalt", districtName = "Countryside" },
                new MissionDefinition { id = "mis_04_offroad_rally", title = "Redrock Off-Road Rally", description = "Navigate the desert dunes and bridges against rally AI.", category = MissionCategory.Racing, difficulty = DifficultyLevel.Medium, targetCount = 1, timeLimitSeconds = 210f, rewardCredits = 400, rewardXp = 250, unlockItemId = "veh_buggy", districtName = "Rocky Desert" },
                new MissionDefinition { id = "mis_05_timed_delivery", title = "Express Cargo Drop", description = "Deliver supply crate from Industrial Yard to Urban Hub before timer expires.", category = MissionCategory.DrivingChallenge, difficulty = DifficultyLevel.Easy, targetCount = 1, timeLimitSeconds = 95f, rewardCredits = 220, rewardXp = 140, unlockItemId = "", districtName = "Industrial District" },
                new MissionDefinition { id = "mis_06_precision_park", title = "Dockyard Precision Park", description = "Park inside 3 marked dock bays cleanly without exceeding time.", category = MissionCategory.DrivingChallenge, difficulty = DifficultyLevel.Medium, targetCount = 3, timeLimitSeconds = 110f, rewardCredits = 250, rewardXp = 160, unlockItemId = "col_emerald", districtName = "Industrial District" },
                new MissionDefinition { id = "mis_07_stunt_ramps", title = "Canyon Ramp Airtime", description = "Clear 4 desert stunt ramps at speed.", category = MissionCategory.DrivingChallenge, difficulty = DifficultyLevel.Medium, targetCount = 4, timeLimitSeconds = 120f, rewardCredits = 275, rewardXp = 175, unlockItemId = "", districtName = "Rocky Desert" },
                new MissionDefinition { id = "mis_08_checkpoint_rush", title = "Rural Checkpoint Rush", description = "Clear 8 scattered countryside beacons within the clock.", category = MissionCategory.DrivingChallenge, difficulty = DifficultyLevel.Medium, targetCount = 8, timeLimitSeconds = 100f, rewardCredits = 300, rewardXp = 190, unlockItemId = "", districtName = "Countryside" },
                new MissionDefinition { id = "mis_09_target_practice", title = "Range Calibration", description = "Hit 12 targets at the Recreational Shooting Range.", category = MissionCategory.Combat, difficulty = DifficultyLevel.Easy, targetCount = 12, timeLimitSeconds = 75f, rewardCredits = 200, rewardXp = 130, unlockItemId = "wpn_rapid", districtName = "Recreational Zone" },
                new MissionDefinition { id = "mis_10_combat_arena", title = "Warehouse Bot Skirmish", description = "Defeat 6 patrol bots in the Industrial Combat Arena.", category = MissionCategory.Combat, difficulty = DifficultyLevel.Medium, targetCount = 6, timeLimitSeconds = 180f, rewardCredits = 350, rewardXp = 220, unlockItemId = "outfit_tactical", districtName = "Industrial District" },
                new MissionDefinition { id = "mis_11_robot_survival", title = "Steel Wave Survival", description = "Survive 3 escalating waves of security drones.", category = MissionCategory.Combat, difficulty = DifficultyLevel.Hard, targetCount = 3, timeLimitSeconds = 300f, rewardCredits = 500, rewardXp = 320, unlockItemId = "wpn_precision", districtName = "Industrial District" },
                new MissionDefinition { id = "mis_12_hidden_beacons", title = "Valley Data Shards", description = "Locate and collect 6 hidden energy beacons across districts.", category = MissionCategory.Exploration, difficulty = DifficultyLevel.Easy, targetCount = 6, timeLimitSeconds = 0f, rewardCredits = 280, rewardXp = 180, unlockItemId = "outfit_pilot", districtName = "Open World" },
                new MissionDefinition { id = "mis_13_obstacle_course", title = "Proving Grounds Agility", description = "Complete the 6-gate rooftop and container agility course on foot.", category = MissionCategory.Exploration, difficulty = DifficultyLevel.Medium, targetCount = 6, timeLimitSeconds = 90f, rewardCredits = 260, rewardXp = 170, unlockItemId = "col_titanium", districtName = "Recreational Zone" },
                new MissionDefinition { id = "mis_14_combined_ops", title = "Operation Horizon Relay", description = "Drive to Industrial Yard, clear 4 target bots, recover the core, and return to Safe Hub.", category = MissionCategory.Combined, difficulty = DifficultyLevel.Hard, targetCount = 3, timeLimitSeconds = 210f, rewardCredits = 550, rewardXp = 350, unlockItemId = "col_gold", districtName = "Cross-District" }
            };
        }
    }
}
