using System.Collections.Generic;
using ProjectFreedom.AI;
using ProjectFreedom.CameraSystem;
using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Input;
using ProjectFreedom.Player;
using UnityEngine;

namespace ProjectFreedom.Combat
{
    public class CombatArenaManager : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private PlayerController player;
        [SerializeField] private CombatActor playerCombat;
        [SerializeField] private Transform playerSpawn;
        [SerializeField] private Transform[] botSpawns;
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField] private TargetDummy[] targetDummies;
        [SerializeField] private GameObject botPrefab;

        public CombatModeType ActiveMode { get; private set; }
        public int Score { get; private set; }
        public int TargetGoal { get; private set; } = 10;
        public int CurrentWave { get; private set; } = 1;
        public int MaxWaves { get; private set; } = 3;
        public int AliveBotsCount { get; private set; }
        public float TimeRemaining { get; private set; }
        public bool MatchEnded { get; private set; }
        public bool PlayerWon { get; private set; }

        private readonly List<CombatActor> _bots = new List<CombatActor>();
        private float _respawnTimer;
        public MissionInstanceState Challenge { get; private set; }
        private bool CanScore => !MatchEnded && (Challenge == null || Challenge.Status == MissionStatus.Active)
            && (GameManager.Instance == null || GameManager.Instance.State == GameState.Playing);

        private void Start()
        {
            StartConfiguredCombat();
        }

        public void StartConfiguredCombat()
        {
            CleanupBots();
            var gm = GameManager.Instance;
            if (gm != null && gm.State != GameState.Playing) gm.SetState(GameState.Playing);
            ActiveMode = gm != null ? gm.SelectedCombatMode : CombatModeType.TargetChallenge;
            DifficultyLevel diff = gm != null ? gm.SelectedDifficulty : DifficultyLevel.Medium;

            Challenge = gm?.BeginArenaAttempt();
            _respawnTimer = 0f;
            Score = 0;
            CurrentWave = 1;
            MatchEnded = false;
            PlayerWon = false;

            if (player != null && playerSpawn != null)
            {
                player.SetSafeSpawn(playerSpawn.position);
                player.ControlsEnabled = true;
            }
            if (playerCombat != null)
            {
                playerCombat.TeamId = ActiveMode == CombatModeType.FreeForAll ? -1 : 0;
                playerCombat.ResetForMatch();
                playerCombat.OnDefeated -= HandlePlayerDefeated;
                playerCombat.OnDefeated += HandlePlayerDefeated;
            }

            if (InputManager.Instance != null) InputManager.Instance.SetActionMap(InputActionMapMode.OnFoot);
            var cam = FindFirstObjectByType<CameraController>();
            if (cam != null && player != null) cam.SetTarget(player.transform, false);

            ConfigureTargets(ActiveMode == CombatModeType.TargetChallenge);

            if (ActiveMode == CombatModeType.TargetChallenge)
            {
                TargetGoal = 12;
                TimeRemaining = 75f;
            }
            else if (ActiveMode == CombatModeType.FreeForAll)
            {
                TargetGoal = 8;
                TimeRemaining = 120f;
                SpawnBotGroup(diff == DifficultyLevel.Easy ? 3 : 4, diff);
            }
            else if (ActiveMode == CombatModeType.Survival)
            {
                MaxWaves = Challenge?.Definition.targetCount ?? 3;
                TimeRemaining = Challenge?.Definition.timeLimitSeconds ?? 240f;
                SpawnBotGroup(3, diff);
            }
            else
            {
                TargetGoal = Challenge?.Definition.targetCount ?? (diff == DifficultyLevel.Easy ? 4 : 6);
                TimeRemaining = Challenge?.Definition.timeLimitSeconds ?? 150f;
                SpawnBotGroup(TargetGoal, diff);
            }
        }

        private void ConfigureTargets(bool enableTargets)
        {
            if (targetDummies == null) return;
            for (int i = 0; i < targetDummies.Length; i++)
            {
                if (targetDummies[i] == null) continue;
                targetDummies[i].gameObject.SetActive(enableTargets);
                targetDummies[i].OnTargetHit -= HandleDummyHit;
                if (enableTargets)
                {
                    targetDummies[i].OnTargetHit += HandleDummyHit;
                    targetDummies[i].ConfigureMoving(i % 2 == 1, 3.5f, 1.5f);
                }
            }
        }

        private void HandleDummyHit(TargetDummy dummy)
        {
            if (!CanScore || ActiveMode != CombatModeType.TargetChallenge) return;
            Score++;
            if (GameManager.Instance != null) GameManager.Instance.CurrentSave.progression.totalTargetsHit++;
            if (Score >= TargetGoal)
            {
                EndCombat(won: true);
            }
        }

        private void SpawnBotGroup(int count, DifficultyLevel diff)
        {
            if (botSpawns == null || botSpawns.Length == 0) return;
            for (int i = 0; i < count; i++)
            {
                Transform sp = botSpawns[i % botSpawns.Length];
                Vector3 spawn = sp.position + Vector3.back * (4f * (i / botSpawns.Length));
                GameObject go = botPrefab != null
                    ? Instantiate(botPrefab, spawn, sp.rotation)
                    : GameObject.CreatePrimitive(PrimitiveType.Capsule);

                var actor = go.GetComponent<CombatActor>() ?? go.AddComponent<CombatActor>();
                var ai = go.GetComponent<EnemyAIController>() ?? go.AddComponent<EnemyAIController>();
                ai.Initialize(diff, patrolPoints, i);
                actor.TeamId = ActiveMode == CombatModeType.FreeForAll ? -1 : 1;
                actor.OnDefeated += HandleBotDefeated;
                _bots.Add(actor);
            }
            AliveBotsCount = _bots.Count;
        }

        private void HandleBotDefeated(CombatActor bot, CombatActor attacker)
        {
            if (!CanScore) return;
            if (!_bots.Contains(bot)) return;
            AliveBotsCount = Mathf.Max(0, AliveBotsCount - 1);
            if (attacker == playerCombat)
            {
                Score++;
                if (ActiveMode == CombatModeType.ArenaChallenge) Challenge?.AdvanceProgress();
                if (GameManager.Instance != null) GameManager.Instance.CurrentSave.progression.totalBotsDefeated++;
            }

            if (ActiveMode == CombatModeType.FreeForAll)
            {
                if (Score >= TargetGoal)
                {
                    EndCombat(won: true);
                    return;
                }
                bot.RespawnAt(botSpawns[UnityEngine.Random.Range(0, botSpawns.Length)].position);
                AliveBotsCount++;
            }
            else if (ActiveMode == CombatModeType.Survival)
            {
                bot.gameObject.SetActive(false);
                if (AliveBotsCount == 0)
                {
                    Challenge?.AdvanceProgress();
                    if (GameManager.Instance != null)
                    {
                        var progress = GameManager.Instance.CurrentSave.progression;
                        progress.highestSurvivalWave = Mathf.Max(progress.highestSurvivalWave, CurrentWave);
                    }
                    if (CurrentWave >= MaxWaves)
                    {
                        EndCombat(won: true);
                    }
                    else
                    {
                        CurrentWave++;
                        playerCombat?.Health.Heal(40f);
                        playerCombat?.Health.RechargeShield(50f);
                        CleanupBots();
                        DifficultyLevel diff = GameManager.Instance != null ? GameManager.Instance.SelectedDifficulty : DifficultyLevel.Medium;
                        SpawnBotGroup(2 + CurrentWave, diff);
                    }
                }
            }
            else if (ActiveMode == CombatModeType.ArenaChallenge)
            {
                bot.gameObject.SetActive(false);
                if (AliveBotsCount == 0 || Score >= TargetGoal)
                {
                    EndCombat(Score >= TargetGoal);
                }
            }
        }

        private void HandlePlayerDefeated(CombatActor actor, CombatActor attacker)
        {
            if (!CanScore) return;
            if (ActiveMode == CombatModeType.FreeForAll)
            {
                _respawnTimer = 2.0f;
                if (player != null) player.ControlsEnabled = false;
            }
            else
            {
                EndCombat(won: false);
            }
        }

        private void Update()
        {
            if (MatchEnded || Challenge?.Status == MissionStatus.Abandoned) return;
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;

            if (_respawnTimer > 0f)
            {
                _respawnTimer -= Time.deltaTime;
                if (_respawnTimer <= 0f && player != null && playerCombat != null)
                {
                    playerCombat.RespawnAt(playerSpawn != null ? playerSpawn.position : Vector3.up);
                    player.ControlsEnabled = true;
                }
            }

            if (Challenge != null)
            {
                Challenge.Tick(Time.deltaTime);
                TimeRemaining = Mathf.Max(0f, Challenge.Definition.timeLimitSeconds - Challenge.ElapsedSeconds);
                if (Challenge.Status == MissionStatus.Failed) EndCombat(false);
            }
            else if (TimeRemaining > 0f)
            {
                TimeRemaining -= Time.deltaTime;
                if (TimeRemaining <= 0f)
                {
                    TimeRemaining = 0f;
                    bool won = ActiveMode == CombatModeType.FreeForAll && Score > 0;
                    EndCombat(won);
                }
            }
        }

        private void EndCombat(bool won)
        {
            if (MatchEnded || Challenge?.Status == MissionStatus.Abandoned) return;
            if (Challenge != null)
            {
                won = won && Challenge.Status == MissionStatus.Completed;
                if (!won) Challenge.Fail();
            }
            MatchEnded = true;
            PlayerWon = won;
            var gm = GameManager.Instance;
            if (gm != null && gm.CurrentSave != null)
            {
                if (won)
                {
                    if (Challenge != null) Challenge.TryClaimReward(gm.CurrentSave.progression);
                    else
                    {
                        int credits = ActiveMode == CombatModeType.Survival ? 450 : 250;
                        int xp = ActiveMode == CombatModeType.Survival ? 280 : 150;
                        ProgressionCalculator.GrantEventReward(
                            gm.CurrentSave.progression,
                            $"combat_{ActiveMode}_{gm.SelectedDifficulty}",
                            new RewardGrant(credits, xp),
                            allowReplayReward: true,
                            replayMultiplier: 0.5f);
                    }
                    gm.GraphicsAndAudio.PlaySfx("victory");
                }
                gm.NotifyProgressionChanged();
                gm.ShowResultsState();
            }
        }

        public void RestartCombat()
        {
            if (Challenge?.Status == MissionStatus.Abandoned) return;
            StartConfiguredCombat();
        }

        private void CleanupBots()
        {
            for (int i = 0; i < _bots.Count; i++)
            {
                if (_bots[i] == null) continue;
                _bots[i].OnDefeated -= HandleBotDefeated;
                _bots[i].gameObject.SetActive(false);
                Destroy(_bots[i].gameObject);
            }
            _bots.Clear();
            AliveBotsCount = 0;
        }
    }
}
