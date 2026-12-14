using System.Collections;
using System.Collections.Generic;
using ProjectFreedom.AI;
using ProjectFreedom.CameraSystem;
using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Input;
using ProjectFreedom.Vehicles;
using UnityEngine;

namespace ProjectFreedom.Racing
{
    public class RaceManager : MonoBehaviour
    {
        [Header("Track & Racers")]
        [SerializeField] private TrackDefinition[] tracks;
        [SerializeField] private GameObject vehiclePrefab;
        [SerializeField] private int aiCount = 4;

        public RaceProgressTracker Tracker { get; private set; }
        public TrackDefinition ActiveTrack { get; private set; }
        public float RaceElapsedSeconds { get; private set; }
        public bool IsCountdownActive { get; private set; }
        public bool IsRaceRunning { get; private set; }
        public bool IsRaceFinished { get; private set; }
        public string CountdownText { get; private set; } = "";
        public bool WrongDirectionAlert { get; private set; }
        public MedalTier LastMedal { get; private set; } = MedalTier.None;
        public int LastPlayerPosition { get; private set; } = 1;

        private readonly Dictionary<VehicleController, string> _racerIds = new Dictionary<VehicleController, string>();
        private readonly List<VehicleController> _spawnedVehicles = new List<VehicleController>();
        private VehicleController _playerVehicle;
        public VehicleController PlayerVehicle => _playerVehicle;
        public MissionInstanceState Challenge { get; private set; }
        public float SecondsLeft => Challenge == null ? 0f :
            Mathf.Max(0f, Challenge.Definition.timeLimitSeconds - Challenge.ElapsedSeconds);

        private void Start()
        {
            StartConfiguredRace();
        }

        public void StartConfiguredRace()
        {
            StopAllCoroutines();
            CleanupRace();
            LastMedal = MedalTier.None;
            LastPlayerPosition = 0;
            WrongDirectionAlert = false;
            var gm = GameManager.Instance;
            if (gm != null && gm.State != GameState.Playing) gm.SetState(GameState.Playing);
            Challenge = gm?.BeginArenaAttempt();
            int trackIdx = gm != null ? Mathf.Clamp(gm.SelectedTrackIndex, 0, tracks.Length - 1) : 0;
            for (int i = 0; i < tracks.Length; i++)
            {
                if (tracks[i] != null) tracks[i].gameObject.SetActive(i == trackIdx);
            }
            ActiveTrack = tracks[trackIdx];
            // ArenaGround is continuous. Raised decorative road boxes create a
            // vertical lip across each start lane and at every segment seam.
            foreach (Transform child in ActiveTrack.transform)
                if (child.name.StartsWith("RoadSeg_", System.StringComparison.Ordinal) &&
                    child.TryGetComponent<BoxCollider>(out var road)) road.enabled = false;
            RaceModeType mode = gm != null ? gm.SelectedRaceMode : ActiveTrack.defaultMode;
            DifficultyLevel diff = gm != null ? gm.SelectedDifficulty : DifficultyLevel.Medium;

            bool isCircuit = mode == RaceModeType.Circuit;
            int laps = isCircuit ? Mathf.Max(1, ActiveTrack.totalLaps) : 1;
            int racers = mode == RaceModeType.TimeTrial ? 0 : aiCount;

            Tracker = new RaceProgressTracker(ActiveTrack.checkpoints.Length, laps, isCircuit);
            for (int i = 0; i < ActiveTrack.checkpoints.Length; i++)
            {
                ActiveTrack.checkpoints[i].Bind(this, i);
            }

            // Spawn player
            Transform pSpawn = ActiveTrack.gridSpawns[0];
            _playerVehicle = SpawnRacerVehicle("player", "You", true, pSpawn.position, pSpawn.rotation, diff);
            _playerVehicle.CanDrive = false;

            if (gm != null && gm.CurrentSave != null)
            {
                int tier = ProgressionCalculator.GetUpgradeTier(gm.CurrentSave.progression, gm.CurrentSave.selectedVehicleId);
                _playerVehicle.LoadSpec(gm.CurrentSave.selectedVehicleId, tier);
                var col = GameCatalog.GetColorById(gm.CurrentSave.selectedVehicleColorId);
                _playerVehicle.ApplyPaintColor(new Color(col.r, col.g, col.b));
            }
            _playerVehicle.SetPlayerDriven(true);

            if (InputManager.Instance != null) InputManager.Instance.SetActionMap(InputActionMapMode.Vehicle);
            var cam = FindFirstObjectByType<CameraController>();
            if (cam != null) cam.SetTarget(_playerVehicle.transform, true);

            // Spawn AI opponents
            for (int i = 0; i < racers; i++)
            {
                int spawnIndex = Mathf.Min(i + 1, ActiveTrack.gridSpawns.Length - 1);
                Transform s = ActiveTrack.gridSpawns[spawnIndex];
                string aiId = $"ai_{i + 1}";
                var aiVeh = SpawnRacerVehicle(aiId, $"Rival {i + 1}", false,
                    s.position + (spawnIndex % 2 == 0 ? s.right * 3.1f : Vector3.zero), s.rotation, diff);
                aiVeh.IsAiControlled = true;
                aiVeh.CanDrive = false;
                var aiCtrl = aiVeh.gameObject.AddComponent<RacingAIController>();
                aiCtrl.Initialize(aiVeh, ActiveTrack.aiWaypoints, diff, (AiPersonality)(i % 5), Tracker, Tracker.GetRacer(aiId));
            }

            StartCoroutine(CountdownRoutine());
        }

        private VehicleController SpawnRacerVehicle(string id, string displayName, bool isPlayer, Vector3 pos, Quaternion rot, DifficultyLevel diff)
        {
            GameObject go = vehiclePrefab != null
                ? Instantiate(vehiclePrefab, pos, rot)
                : GameObject.CreatePrimitive(PrimitiveType.Cube);

            var vc = go.GetComponent<VehicleController>() ?? go.AddComponent<VehicleController>();
            if (!isPlayer)
            {
                string[] ids = { "veh_sedan", "veh_sports", "veh_buggy" };
                vc.LoadSpec(ids[Mathf.Abs(id.GetHashCode()) % ids.Length], diff == DifficultyLevel.Hard ? 2 : 0);
                vc.ApplyPaintColor(Color.HSVToRGB((Mathf.Abs(id.GetHashCode()) % 10) / 10f, 0.75f, 0.85f));
            }
            Tracker.RegisterRacer(id, displayName, isPlayer);
            _racerIds[vc] = id;
            _spawnedVehicles.Add(vc);
            return vc;
        }

        private IEnumerator CountdownRoutine()
        {
            IsCountdownActive = true;
            IsRaceRunning = false;
            IsRaceFinished = false;
            RaceElapsedSeconds = 0f;

            string[] steps = { "3", "2", "1", "GO!" };
            for (int i = 0; i < steps.Length; i++)
            {
                CountdownText = steps[i];
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.GraphicsAndAudio.PlaySfx(i == 3 ? "countdown_go" : "countdown");
                }
                if (i == 3)
                {
                    for (int v = 0; v < _spawnedVehicles.Count; v++)
                    {
                        if (_spawnedVehicles[v] != null) _spawnedVehicles[v].CanDrive = true;
                    }
                    IsCountdownActive = false;
                    IsRaceRunning = true;
                }
                yield return new WaitForSeconds(1f);
            }
            CountdownText = "";
        }

        private void Update()
        {
            if (!IsRaceRunning || IsRaceFinished) return;
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;

            if (Challenge?.Status == MissionStatus.Abandoned) return;
            RaceElapsedSeconds += Time.deltaTime;
            Challenge?.Tick(Time.deltaTime);
            if (Challenge?.Status == MissionStatus.Failed)
            {
                FinishDriving();
                GameManager.Instance.ShowResultsState();
                return;
            }

            foreach (var kv in _racerIds)
            {
                var veh = kv.Key;
                var racer = Tracker.GetRacer(kv.Value);
                if (veh == null || racer == null || racer.Finished) continue;

                int nextIdx = Mathf.Clamp(racer.NextCheckpointIndex, 0, ActiveTrack.checkpoints.Length - 1);
                Vector3 nextPos = ActiveTrack.checkpoints[nextIdx].transform.position;
                Tracker.UpdateDistanceToNext(kv.Value, Vector3.Distance(veh.transform.position, nextPos));

                if (racer.IsPlayer)
                {
                    Vector3 toNext = (nextPos - veh.transform.position).normalized;
                    WrongDirectionAlert = Vector3.Dot(veh.transform.forward, toNext) < -0.35f && veh.CurrentSpeedKmh > 12f;
                }
            }
        }

        public void HandleCheckpointEntered(VehicleController vehicle, int checkpointIndex)
        {
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;
            if (Challenge != null && Challenge.Status != MissionStatus.Active) return;
            if (!IsRaceRunning || !_racerIds.TryGetValue(vehicle, out string racerId)) return;

            var result = Tracker.PassCheckpoint(racerId, checkpointIndex, RaceElapsedSeconds);
            bool isPlayer = racerId == "player";

            if (isPlayer && (result == CheckpointValidationResult.ValidCheckpoint || result == CheckpointValidationResult.LapCompleted))
            {
                GameManager.Instance?.GraphicsAndAudio.PlaySfx("checkpoint");
            }
            else if (result == CheckpointValidationResult.RaceFinished && isPlayer)
            {
                CompleteRaceForPlayer();
            }
        }

        private void FinishDriving()
        {
            IsRaceFinished = true;
            IsRaceRunning = false;
            WrongDirectionAlert = false;

            CountdownText = "";
            foreach (var vehicle in _spawnedVehicles)
                if (vehicle != null) vehicle.CanDrive = false;
        }

        private void CompleteRaceForPlayer()
        {
            FinishDriving();
            var playerRacer = Tracker.GetRacer("player");
            LastPlayerPosition = playerRacer != null ? playerRacer.FinalRank : 1;
            if (GameManager.Instance?.SelectedRaceMode == RaceModeType.TimeTrial)
                LastMedal = TimeTrialEvaluator.Evaluate(
                    RaceElapsedSeconds,
                    ActiveTrack.goldTimeSeconds,
                    ActiveTrack.silverTimeSeconds,
                    ActiveTrack.bronzeTimeSeconds);

            var gm = GameManager.Instance;
            if (gm != null && gm.CurrentSave != null)
            {
                var prog = gm.CurrentSave.progression;
                prog.totalRacesCompleted++;
                if (LastPlayerPosition == 1) prog.totalRacesWon++;
                ProgressionCalculator.UpdatePersonalBestTime(prog, ActiveTrack.trackId, RaceElapsedSeconds);

                if (Challenge != null)
                {
                    Challenge.AdvanceProgress();
                    Challenge.TryClaimReward(prog);
                }
                else
                {
                    int baseCredits = LastPlayerPosition == 1 ? 300 : (LastPlayerPosition == 2 ? 200 : 120);
                    int baseXp = LastPlayerPosition == 1 ? 180 : 110;
                    ProgressionCalculator.GrantEventReward(
                        prog,
                        $"race_first_{ActiveTrack.trackId}",
                        new RewardGrant(baseCredits, baseXp),
                        allowReplayReward: true,
                        replayMultiplier: 0.6f);
                }

                gm.NotifyProgressionChanged();
                gm.GraphicsAndAudio.PlaySfx("victory");
                gm.ShowResultsState();
            }
        }

        public void RestartRace()
        {
            if (Challenge?.Status == MissionStatus.Abandoned) return;
            StartConfiguredRace();
        }

        private void CleanupRace()
        {
            for (int i = 0; i < _spawnedVehicles.Count; i++)
            {
                if (_spawnedVehicles[i] == null) continue;
                _spawnedVehicles[i].gameObject.SetActive(false);
                Destroy(_spawnedVehicles[i].gameObject);
            }
            _spawnedVehicles.Clear();
            _racerIds.Clear();
        }
    }
}
