using System;

namespace ProjectFreedom.Domain
{
    public enum GameState
    {
        Bootstrap,
        MainMenu,
        Playing,
        Paused,
        Results
    }

    public enum GameMode
    {
        FreeRoam,
        Race,
        Combat,
        Mission,
        TrainingRange,
        Garage
    }

    public enum DifficultyLevel
    {
        Easy = 0,
        Medium = 1,
        Hard = 2
    }

    public enum QualityPresetLevel
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    public enum WeaponCategory
    {
        StandardBlaster = 0,
        RapidBlaster = 1,
        PrecisionBlaster = 2
    }

    public enum VehicleArchetype
    {
        Sedan = 0,
        SportsCoupe = 1,
        OffroadBuggy = 2, Hatch, SUV, Pickup, Muscle, Luxury, Exotic
    }

    public enum RaceModeType
    {
        Circuit = 0,
        Sprint = 1,
        TimeTrial = 2,
        OffRoad = 3
    }

    public enum CombatModeType
    {
        TargetChallenge = 0,
        FreeForAll = 1,
        Survival = 2,
        ArenaChallenge = 3
    }

    public enum MissionCategory
    {
        Tutorial,
        Racing,
        DrivingChallenge,
        Combat,
        Exploration,
        Combined
    }

    public enum MissionStatus
    {
        NotStarted,
        Active,
        Completed,
        Failed,
        Abandoned
    }

    public enum AiPersonality
    {
        Beginner,
        Balanced,
        Aggressive,
        Defensive,
        Speedster
    }

    public enum MedalTier
    {
        None = 0,
        Bronze = 1,
        Silver = 2,
        Gold = 3
    }

    [Serializable]
    public struct RewardGrant
    {
        public int credits;
        public int xp;
        public string unlockId;
        public string achievementId;

        public RewardGrant(int credits, int xp, string unlockId = "", string achievementId = "")
        {
            this.credits = credits;
            this.xp = xp;
            this.unlockId = unlockId ?? string.Empty;
            this.achievementId = achievementId ?? string.Empty;
        }
    }
}
