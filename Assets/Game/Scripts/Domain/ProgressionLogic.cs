using System;
using System.Collections.Generic;

namespace ProjectFreedom.Domain
{
    [Serializable]
    public class ProgressionState
    {
        public int level = 1;
        public int xp = 0;
        public int credits = 250;

        public List<string> unlockedVehicles = new List<string> { "veh_sedan" };
        public List<string> unlockedWeapons = new List<string> { "wpn_standard" };
        public List<string> unlockedColors = new List<string> { "col_azure", "col_crimson", "col_lime" };
        public List<string> unlockedOutfits = new List<string> { "outfit_ranger" };
        public List<string> completedMissions = new List<string>();
        public List<string> claimedRewardEvents = new List<string>();
        public List<string> achievements = new List<string>();
        public List<StringFloatRecord> personalBestTimes = new List<StringFloatRecord>();
        public List<StringIntRecord> vehicleUpgradeTiers = new List<StringIntRecord>();

        public int totalRacesCompleted = 0;
        public int totalRacesWon = 0;
        public int totalBotsDefeated = 0;
        public int totalTargetsHit = 0;
        public int highestSurvivalWave = 0;
        public int collectiblesFound = 0;
        public float totalDistanceKm = 0f;
    }

    [Serializable]
    public struct StringFloatRecord
    {
        public string key;
        public float value;
    }

    [Serializable]
    public struct StringIntRecord
    {
        public string key;
        public int value;
    }

    public static class ProgressionCalculator
    {
        public const int MaxLevel = 50;

        public static int GetRequiredXpForNextLevel(int currentLevel)
        {
            int clamped = currentLevel < 1 ? 1 : currentLevel;
            return 100 + (clamped - 1) * 75;
        }

        public static int AddExperience(ProgressionState state, int xpAmount)
        {
            if (state == null || xpAmount <= 0) return 0;
            state.xp += xpAmount;
            int levelsGained = 0;
            while (state.level < MaxLevel)
            {
                int needed = GetRequiredXpForNextLevel(state.level);
                if (state.xp < needed) break;
                state.xp -= needed;
                state.level++;
                levelsGained++;
            }
            if (state.level >= MaxLevel)
            {
                state.xp = 0;
            }
            return levelsGained;
        }

        // Keep ownership and debit in one operation. Unknown ids cannot buy the fallback sedan.
        public static bool TryEquipVehicle(SaveData save, string id)
        {
            if (save?.progression == null) return false;
            var spec = GameCatalog.GetVehicleById(id);
            if (spec.id != id) return false;
            var progress = save.progression;
            if (!progress.unlockedVehicles.Contains(id))
            {
                if (!TrySpendCredits(progress, spec.creditCost)) return false;
                progress.unlockedVehicles.Add(id);
            }
            save.selectedVehicleId = id;
            return true;
        }

        public static bool TrySpendCredits(ProgressionState state, int cost)
        {
            if (state == null || cost < 0 || state.credits < cost) return false;
            state.credits -= cost;
            return true;
        }

        /// <summary>
        /// Grants rewards idempotently by eventKey. First-time events grant full credits/XP/unlocks.
        /// Subsequent calls for the same eventKey never duplicate unlocks or achievements, and only grant
        /// optional reduced replay credits when allowReplayReward is true.
        /// </summary>
        public static bool GrantEventReward(
            ProgressionState state,
            string eventKey,
            RewardGrant reward,
            bool allowReplayReward = false,
            float replayMultiplier = 0.25f)
        {
            if (state == null || string.IsNullOrWhiteSpace(eventKey)) return false;

            bool firstTime = !state.claimedRewardEvents.Contains(eventKey);
            if (firstTime)
            {
                state.claimedRewardEvents.Add(eventKey);
                if (reward.credits > 0) state.credits += reward.credits;
                if (reward.xp > 0) AddExperience(state, reward.xp);
                UnlockItem(state, reward.unlockId);
                UnlockAchievement(state, reward.achievementId);
                return true;
            }

            if (!allowReplayReward) return false;

            int replayCredits = (int)Math.Floor(Math.Max(0, reward.credits) * DomainMath.Clamp(replayMultiplier, 0f, 1f));
            int replayXp = (int)Math.Floor(Math.Max(0, reward.xp) * DomainMath.Clamp(replayMultiplier, 0f, 1f));
            if (replayCredits > 0) state.credits += replayCredits;
            if (replayXp > 0) AddExperience(state, replayXp);
            return replayCredits > 0 || replayXp > 0;
        }

        public static bool UnlockItem(ProgressionState state, string unlockId)
        {
            if (state == null || string.IsNullOrWhiteSpace(unlockId)) return false;
            List<string> target = null;
            if (unlockId.StartsWith("veh_", StringComparison.Ordinal)) target = state.unlockedVehicles;
            else if (unlockId.StartsWith("wpn_", StringComparison.Ordinal)) target = state.unlockedWeapons;
            else if (unlockId.StartsWith("col_", StringComparison.Ordinal)) target = state.unlockedColors;
            else if (unlockId.StartsWith("outfit_", StringComparison.Ordinal)) target = state.unlockedOutfits;

            if (target == null || target.Contains(unlockId)) return false;
            target.Add(unlockId);
            return true;
        }

        public static bool IsUnlocked(ProgressionState state, string unlockId)
        {
            if (state == null || string.IsNullOrWhiteSpace(unlockId)) return false;
            return state.unlockedVehicles.Contains(unlockId)
                || state.unlockedWeapons.Contains(unlockId)
                || state.unlockedColors.Contains(unlockId)
                || state.unlockedOutfits.Contains(unlockId);
        }

        public static bool UnlockAchievement(ProgressionState state, string achievementId)
        {
            if (state == null || string.IsNullOrWhiteSpace(achievementId)) return false;
            if (state.achievements.Contains(achievementId)) return false;
            state.achievements.Add(achievementId);
            return true;
        }

        public static bool UpdatePersonalBestTime(ProgressionState state, string trackId, float timeSeconds)
        {
            if (state == null || string.IsNullOrWhiteSpace(trackId) || timeSeconds <= 0f) return false;
            for (int i = 0; i < state.personalBestTimes.Count; i++)
            {
                if (state.personalBestTimes[i].key == trackId)
                {
                    if (timeSeconds < state.personalBestTimes[i].value)
                    {
                        state.personalBestTimes[i] = new StringFloatRecord { key = trackId, value = timeSeconds };
                        return true;
                    }
                    return false;
                }
            }
            state.personalBestTimes.Add(new StringFloatRecord { key = trackId, value = timeSeconds });
            return true;
        }

        public static float GetPersonalBestTime(ProgressionState state, string trackId)
        {
            if (state == null || string.IsNullOrWhiteSpace(trackId)) return -1f;
            for (int i = 0; i < state.personalBestTimes.Count; i++)
            {
                if (state.personalBestTimes[i].key == trackId) return state.personalBestTimes[i].value;
            }
            return -1f;
        }

        public static int GetUpgradeTier(ProgressionState state, string vehicleId)
        {
            if (state == null || string.IsNullOrWhiteSpace(vehicleId)) return 0;
            for (int i = 0; i < state.vehicleUpgradeTiers.Count; i++)
            {
                if (state.vehicleUpgradeTiers[i].key == vehicleId) return state.vehicleUpgradeTiers[i].value;
            }
            return 0;
        }

        public static bool TryUpgradeVehicle(ProgressionState state, string vehicleId, int maxTier = 3, int baseCost = 200)
        {
            if (state == null || !state.unlockedVehicles.Contains(vehicleId)) return false;
            int current = GetUpgradeTier(state, vehicleId);
            if (current >= maxTier) return false;
            int cost = baseCost * (current + 1);
            if (!TrySpendCredits(state, cost)) return false;

            for (int i = 0; i < state.vehicleUpgradeTiers.Count; i++)
            {
                if (state.vehicleUpgradeTiers[i].key == vehicleId)
                {
                    state.vehicleUpgradeTiers[i] = new StringIntRecord { key = vehicleId, value = current + 1 };
                    return true;
                }
            }
            state.vehicleUpgradeTiers.Add(new StringIntRecord { key = vehicleId, value = current + 1 });
            return true;
        }

        public static void EvaluateMilestoneAchievements(ProgressionState state)
        {
            if (state == null) return;
            if (state.totalRacesWon >= 1) UnlockAchievement(state, "ach_first_win");
            if (state.totalRacesCompleted >= 3) UnlockAchievement(state, "ach_racer_3");
            if (state.totalBotsDefeated >= 10) UnlockAchievement(state, "ach_bot_buster_10");
            if (state.highestSurvivalWave >= 3) UnlockAchievement(state, "ach_survivor_3");
            if (state.completedMissions.Count >= 5) UnlockAchievement(state, "ach_adventurer_5");
            if (state.completedMissions.Count >= 12) UnlockAchievement(state, "ach_master_12");
            if (state.unlockedVehicles.Count >= 3) UnlockAchievement(state, "ach_garage_collector");
        }
    }
}
