using System;
using ProjectFreedom.Domain;
using ProjectFreedom.Persistence;
using ProjectFreedom.Settings;
using UnityEngine;

namespace ProjectFreedom.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public const string SceneBootstrap = "Bootstrap";
        public const string SceneMainMenu = "MainMenu";
        public const string SceneOpenWorld = "OpenWorld";
        public const string SceneRacingArena = "RacingArena";
        public const string SceneCombatArena = "CombatArena";
        public const string SceneGarage = "Garage";

        public SaveService SaveService { get; private set; }
        public SceneLoader SceneLoader { get; private set; }
        public GraphicsAndAudioManager GraphicsAndAudio { get; private set; }

        public SaveData CurrentSave { get; private set; }
        public GameState State { get; private set; } = GameState.Bootstrap;
        public GameMode ActiveMode { get; private set; } = GameMode.FreeRoam;
        public DifficultyLevel SelectedDifficulty { get; set; } = DifficultyLevel.Medium;
        public RaceModeType SelectedRaceMode { get; set; } = RaceModeType.Circuit;
        public int SelectedTrackIndex { get; set; } = 0;
        public CombatModeType SelectedCombatMode { get; set; } = CombatModeType.TargetChallenge;
        public string PendingMissionId { get; set; } = string.Empty;

        public event Action<GameState> OnGameStateChanged;
        public event Action OnSaveDataUpdated;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoBootstrapIfNeeded()
        {
            if (Instance != null) return;
            var go = new GameObject("ProjectFreedom_GameManager");
            go.AddComponent<GameManager>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            string saveDirectory = null;
#if UNITY_EDITOR
            // PlayMode tests exercise autosave and mission rewards. Isolate each CLI run.
            if (Array.Exists(Environment.GetCommandLineArgs(), arg =>
                string.Equals(arg, "-runTests", StringComparison.OrdinalIgnoreCase)))
            {
                saveDirectory = System.IO.Path.Combine(Application.temporaryCachePath, "PlayMode", Guid.NewGuid().ToString("N"));
            }
#endif
            SaveService = new SaveService(saveDirectory);
            SceneLoader = gameObject.AddComponent<SceneLoader>();
            GraphicsAndAudio = gameObject.AddComponent<GraphicsAndAudioManager>();
            GraphicsAndAudio.Initialize();

            LoadProfile();

            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "-pf-smoke-audit" && !string.IsNullOrWhiteSpace(args[i + 1]))
                {
                    gameObject.AddComponent<RuntimeSmokeAuditor>().Begin(args[i + 1]);
                    break;
                }
            }
        }

        private void LoadProfile()
        {
            bool hadSave = SaveService.HasValidSaveFile();
            CurrentSave = SaveService.LoadOrCreate();
            if (!hadSave)
            {
                var recommended = QualityRecommendation.RecommendPreset(SystemInfo.graphicsDeviceName, SystemInfo.systemMemorySize);
                CurrentSave.settings.ApplyPresetDefaults(recommended);
            }
            GraphicsAndAudio.ApplySettings(CurrentSave.settings, applyResolution: false);
        }

        public bool HasSavedProgress() => SaveService != null && SaveService.HasValidSaveFile();

        public void StartNewGame()
        {
            var preservedSettings = CurrentSave != null ? CurrentSave.settings : new GameSettingsData();
            SaveService.DeleteSave();
            CurrentSave = SaveData.CreateDefault();
            CurrentSave.settings = preservedSettings ?? new GameSettingsData();
            SaveNow();
            EnterFreeRoam();
        }

        public void ContinueGame()
        {
            CurrentSave = SaveService.LoadOrCreate();
            GraphicsAndAudio.ApplySettings(CurrentSave.settings, applyResolution: false);
            EnterFreeRoam();
        }

        public void EnterMainMenu()
        {
            SetState(GameState.MainMenu);
            PendingMissionId = string.Empty;
            SceneLoader.LoadSceneAsync(SceneMainMenu);
        }

        public void EnterFreeRoam(string missionId = "")
        {
            ActiveMode = string.IsNullOrEmpty(missionId) ? GameMode.FreeRoam : GameMode.Mission;
            PendingMissionId = missionId ?? string.Empty;
            SetState(GameState.Playing);
            SceneLoader.LoadSceneAsync(SceneOpenWorld);
        }

        public void EnterRacing(RaceModeType mode, int trackIndex, DifficultyLevel difficulty)
        {
            SelectedRaceMode = mode;
            SelectedTrackIndex = Mathf.Max(0, trackIndex);
            SelectedDifficulty = difficulty;
            ActiveMode = GameMode.Race;
            SetState(GameState.Playing);
            SceneLoader.LoadSceneAsync(SceneRacingArena);
        }

        public void EnterCombat(CombatModeType mode, DifficultyLevel difficulty)
        {
            SelectedCombatMode = mode;
            SelectedDifficulty = difficulty;
            ActiveMode = GameMode.Combat;
            SetState(GameState.Playing);
            SceneLoader.LoadSceneAsync(SceneCombatArena);
        }

        public void EnterGarage()
        {
            ActiveMode = GameMode.Garage;
            SetState(GameState.Playing);
            SceneLoader.LoadSceneAsync(SceneGarage);
        }

        public void PauseGame()
        {
            if (State != GameState.Playing) return;
            SetState(GameState.Paused);
            Time.timeScale = 0f;
        }

        public void ResumeGame()
        {
            if (State != GameState.Paused) return;
            Time.timeScale = 1f;
            SetState(GameState.Playing);
        }

        public void ShowResultsState()
        {
            SetState(GameState.Results);
        }

        public void SetState(GameState newState)
        {
            State = newState;
            if (newState != GameState.Paused)
            {
                Time.timeScale = 1f;
            }
            OnGameStateChanged?.Invoke(State);
        }

        public void SaveNow()
        {
            if (CurrentSave == null) return;
            SaveService.Save(CurrentSave);
            OnSaveDataUpdated?.Invoke();
        }

        public void NotifyProgressionChanged()
        {
            ProgressionCalculator.EvaluateMilestoneAchievements(CurrentSave.progression);
            SaveNow();
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                SaveNow();
            }
        }

        private void OnApplicationQuit()
        {
            SaveNow();
        }
    }
}
