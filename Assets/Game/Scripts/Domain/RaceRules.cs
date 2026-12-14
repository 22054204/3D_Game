using System;
using System.Collections.Generic;

namespace ProjectFreedom.Domain
{
    public class RacerProgress
    {
        public string RacerId { get; }
        public string DisplayName { get; }
        public bool IsPlayer { get; }
        public int CurrentLap { get; set; } = 1;
        public int NextCheckpointIndex { get; set; } = 0;
        public int ValidatedCheckpointsTotal { get; set; } = 0;
        public float DistanceToNextCheckpoint { get; set; } = float.MaxValue;
        public bool Finished { get; set; } = false;
        public float FinishTimeSeconds { get; set; } = -1f;
        public int FinalRank { get; set; } = 0;

        public RacerProgress(string racerId, string displayName, bool isPlayer)
        {
            RacerId = racerId;
            DisplayName = displayName;
            IsPlayer = isPlayer;
        }
    }

    public enum CheckpointValidationResult
    {
        Ignored,
        ValidCheckpoint,
        LapCompleted,
        RaceFinished,
        WrongOrder
    }

    public class RaceProgressTracker
    {
        public int CheckpointCount { get; }
        public int TotalLaps { get; }
        public bool IsCircuit { get; }
        private readonly Dictionary<string, RacerProgress> _racers = new Dictionary<string, RacerProgress>();
        private readonly List<RacerProgress> _standings = new List<RacerProgress>();
        private int _finishedCount = 0;

        public RaceProgressTracker(int checkpointCount, int totalLaps, bool isCircuit)
        {
            CheckpointCount = Math.Max(2, checkpointCount);
            TotalLaps = Math.Max(1, totalLaps);
            IsCircuit = isCircuit;
        }

        // Look beyond the target gate, wrapping only if there is another lap to drive.
        public int? FollowingCheckpoint(RacerProgress racer)
        {
            if (racer == null || racer.Finished) return null;
            int following = racer.NextCheckpointIndex + 1;
            if (following < CheckpointCount) return following;
            if (IsCircuit && racer.CurrentLap < TotalLaps) return 0;
            return null;
        }

        public RacerProgress RegisterRacer(string id, string displayName, bool isPlayer)
        {
            var racer = new RacerProgress(id, displayName, isPlayer);
            _racers[id] = racer;
            _standings.Add(racer);
            return racer;
        }

        public RacerProgress GetRacer(string id)
        {
            return _racers.TryGetValue(id, out var r) ? r : null;
        }

        public CheckpointValidationResult PassCheckpoint(string racerId, int checkpointIndex, float raceElapsedTime)
        {
            if (!_racers.TryGetValue(racerId, out var racer) || racer.Finished)
            {
                return CheckpointValidationResult.Ignored;
            }

            if (checkpointIndex != racer.NextCheckpointIndex)
            {
                return CheckpointValidationResult.WrongOrder;
            }

            racer.ValidatedCheckpointsTotal++;

            if (IsCircuit)
            {
                if (checkpointIndex == CheckpointCount - 1)
                {
                    if (racer.CurrentLap >= TotalLaps)
                    {
                        MarkFinished(racer, raceElapsedTime);
                        return CheckpointValidationResult.RaceFinished;
                    }
                    racer.CurrentLap++;
                    racer.NextCheckpointIndex = 0;
                    return CheckpointValidationResult.LapCompleted;
                }
                racer.NextCheckpointIndex++;
                return CheckpointValidationResult.ValidCheckpoint;
            }
            else
            {
                if (checkpointIndex == CheckpointCount - 1)
                {
                    MarkFinished(racer, raceElapsedTime);
                    return CheckpointValidationResult.RaceFinished;
                }
                racer.NextCheckpointIndex++;
                return CheckpointValidationResult.ValidCheckpoint;
            }
        }

        private void MarkFinished(RacerProgress racer, float elapsed)
        {
            racer.Finished = true;
            racer.FinishTimeSeconds = Math.Max(0.01f, elapsed);
            _finishedCount++;
            racer.FinalRank = _finishedCount;
        }

        public void UpdateDistanceToNext(string racerId, float distance)
        {
            if (_racers.TryGetValue(racerId, out var racer))
            {
                racer.DistanceToNextCheckpoint = Math.Max(0f, distance);
            }
        }

        public IReadOnlyList<RacerProgress> GetSortedStandings()
        {
            _standings.Sort((a, b) =>
            {
                if (a.Finished != b.Finished) return a.Finished ? -1 : 1;
                if (a.Finished && b.Finished) return a.FinalRank.CompareTo(b.FinalRank);

                int cpCmp = b.ValidatedCheckpointsTotal.CompareTo(a.ValidatedCheckpointsTotal);
                if (cpCmp != 0) return cpCmp;

                return a.DistanceToNextCheckpoint.CompareTo(b.DistanceToNextCheckpoint);
            });
            return _standings;
        }

        public int GetRacerPosition(string racerId)
        {
            var sorted = GetSortedStandings();
            for (int i = 0; i < sorted.Count; i++)
            {
                if (sorted[i].RacerId == racerId) return i + 1;
            }
            return sorted.Count;
        }

        public bool AllRacersFinished()
        {
            for (int i = 0; i < _standings.Count; i++)
            {
                if (!_standings[i].Finished) return false;
            }
            return _standings.Count > 0;
        }
    }

    public static class TimeTrialEvaluator
    {
        public static MedalTier Evaluate(float timeSeconds, float goldTarget, float silverTarget, float bronzeTarget)
        {
            if (timeSeconds <= 0f) return MedalTier.None;
            if (timeSeconds <= goldTarget) return MedalTier.Gold;
            if (timeSeconds <= silverTarget) return MedalTier.Silver;
            if (timeSeconds <= bronzeTarget) return MedalTier.Bronze;
            return MedalTier.None;
        }
    }
}
