using System;
using ProjectFreedom.Domain;
using ProjectFreedom.Persistence;
using ProjectFreedom.Missions;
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

            string[] args = Environment.GetCommandLineArgs();
            int audit = Array.IndexOf(args, "-pf-smoke-audit");
            bool smoke = audit >= 0 && audit + 1 < args.Length && !string.IsNullOrWhiteSpace(args[audit + 1]);
            string saveDirectory = smoke
                ? System.IO.Path.Combine(Application.temporaryCachePath, "SmokeAudit", Guid.NewGuid().ToString("N"))
                : null;
#if UNITY_EDITOR
            // PlayMode tests exercise autosave and mission rewards. Isolate each CLI run.
            if (Array.Exists(args, arg =>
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
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneReady;
            if (smoke) gameObject.AddComponent<RuntimeSmokeAuditor>().Begin(args[audit + 1]);
        }

        private static void OnSceneReady(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
        {
            if (mode == UnityEngine.SceneManagement.LoadSceneMode.Single) World.Valley.Create(scene.name);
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
            bool restoreDisplay=false;
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            restoreDisplay=!Array.Exists(Environment.GetCommandLineArgs(),arg=>
                arg.StartsWith("-screen-",StringComparison.OrdinalIgnoreCase) || arg=="-pf-smoke-audit");
#elif UNITY_ANDROID && !UNITY_EDITOR
            Screen.fullScreen=true;
#endif
            GraphicsAndAudio.ApplySettings(CurrentSave.settings,restoreDisplay);
        }

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        // Unity owns Alt+Enter. Read back the actual mode once the window has settled.
        private float _displayCheck;
        private void Update()
        {
            var kb=UnityEngine.InputSystem.Keyboard.current;
            if (kb!=null && kb.altKey.isPressed && kb.enterKey.wasPressedThisFrame)
                _displayCheck=Time.unscaledTime+.75f;
            if (_displayCheck<=0 || Time.unscaledTime<_displayCheck) return;
            _displayCheck=0;
            var settings=CurrentSave.settings;
            settings.fullscreenMode=Screen.fullScreenMode==FullScreenMode.Windowed ? 0 :
                Screen.fullScreenMode==FullScreenMode.ExclusiveFullScreen ? 1 : 2;
            settings.resolutionWidth=Screen.width;
            settings.resolutionHeight=Screen.height;
            SaveNow();
        }
#elif UNITY_ANDROID && !UNITY_EDITOR
        private void OnApplicationFocus(bool focused)
        {
            if (focused) Screen.fullScreen=true;
        }
#endif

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

        private MissionDefinition _pendingArena;
        public MissionInstanceState ArenaMission { get; private set; }

        // Both menu buttons and physical beacons use the catalog's rules.
        public void EnterChallenge(string id)
        {
            if (SceneLoader.IsLoading) return;
            var def = MissionCatalog.CreateDefaultMissions().Find(m => m.id == id);
            if (def == null) return;

            switch (id)
            {
                case "mis_02_city_circuit": LoadRace(RaceModeType.Circuit, 0, def.difficulty, def); break;
                case "mis_03_highway_sprint": LoadRace(RaceModeType.Sprint, 1, def.difficulty, def); break;
                case "mis_04_offroad_rally": LoadRace(RaceModeType.OffRoad, 2, def.difficulty, def); break;
                case "mis_10_combat_arena": LoadCombat(CombatModeType.ArenaChallenge, def.difficulty, def); break;
                case "mis_11_robot_survival": LoadCombat(CombatModeType.Survival, def.difficulty, def); break;
                default:
                    if (MissionManager.Instance != null)
                    {
                        MissionManager.Instance.StartMission(id);
                        ActiveMode = GameMode.Mission;
                    }
                    else LoadActivity(SceneOpenWorld, GameMode.Mission, def);
                    break;
            }
        }

        private void LoadActivity(string scene, GameMode mode, MissionDefinition mission = null)
        {
            if (SceneLoader.IsLoading) return;
            if (MissionManager.Instance != null) MissionManager.Instance.AbandonActiveMission();
            ArenaMission?.Abandon();
            ArenaMission = null;
            _pendingArena = scene == SceneOpenWorld ? null : mission;
            PendingMissionId = scene == SceneOpenWorld ? mission?.id ?? string.Empty : string.Empty;
            ActiveMode = mission == null ? mode : GameMode.Mission;
            SetState(scene == SceneMainMenu ? GameState.MainMenu : GameState.Playing);
            SceneLoader.LoadSceneAsync(scene);
        }

        public MissionInstanceState BeginArenaAttempt()
        {
            var definition = _pendingArena ?? ArenaMission?.Definition;
            if (definition == null) return null;
            _pendingArena = null;
            ArenaMission?.Abandon();
            ArenaMission = new MissionInstanceState(definition);
            ArenaMission.Start();
            return ArenaMission;
        }

        public void EnterMainMenu() => LoadActivity(SceneMainMenu, GameMode.FreeRoam);

        public void EnterFreeRoam(string missionId = "")
        {
            if (string.IsNullOrEmpty(missionId)) LoadActivity(SceneOpenWorld, GameMode.FreeRoam);
            else EnterChallenge(missionId);
        }

        public void EnterRacing(RaceModeType mode, int trackIndex, DifficultyLevel difficulty)
            => LoadRace(mode, trackIndex, difficulty, null);

        private void LoadRace(RaceModeType mode, int trackIndex, DifficultyLevel difficulty, MissionDefinition mission)
        {
            if (SceneLoader.IsLoading) return;
            SelectedRaceMode = mode;
            SelectedTrackIndex = Mathf.Max(0, trackIndex);
            SelectedDifficulty = difficulty;
            LoadActivity(SceneRacingArena, GameMode.Race, mission);
        }

        public void EnterCombat(CombatModeType mode, DifficultyLevel difficulty)
            => LoadCombat(mode, difficulty, null);

        private void LoadCombat(CombatModeType mode, DifficultyLevel difficulty, MissionDefinition mission)
        {
            if (SceneLoader.IsLoading) return;
            SelectedCombatMode = mode;
            SelectedDifficulty = difficulty;
            LoadActivity(SceneCombatArena, GameMode.Combat, mission);
        }

        public void EnterGarage() => LoadActivity(SceneGarage, GameMode.Garage);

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

        private void OnDestroy()
        {
            if (Instance != this) return;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneReady;
            Instance = null;
        }

        private void OnApplicationQuit()
        {
            SaveNow();
        }
    }
}
