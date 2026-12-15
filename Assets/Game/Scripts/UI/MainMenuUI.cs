using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Input;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace ProjectFreedom.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        private RectTransform _activeSubPanel;
        private Text _profileBannerText;
        private GameObject _confirmOverwriteDialog;
        private CanvasGroup _menu;
        private Button _newGame;
        private ScrollRect _challenges;
        private GameObject _lastSelection;

        private void LateUpdate()
        {
            if (_saveAfter > 0 && Time.unscaledTime >= _saveAfter) FlushLevels();
            // uGUI moves keyboard focus to clipped rows without scrolling the viewport.
            if (_challenges == null || EventSystem.current == null) return;
            var selected = EventSystem.current.currentSelectedGameObject;
            if (selected == _lastSelection) return;
            _lastSelection = selected;
            if (selected == null || selected.transform.parent != _challenges.content) return;
            var viewport = _challenges.viewport;
            var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, selected.transform);
            float shift = Mathf.Max(0, viewport.rect.yMin - bounds.min.y)
                        + Mathf.Min(0, viewport.rect.yMax - bounds.max.y);
            if (Mathf.Abs(shift) < 0.1f) return;
            _challenges.StopMovement();
            _challenges.content.anchoredPosition += Vector2.up * shift;
        }

        private RaceModeType _raceMode = RaceModeType.Circuit;
        private int _raceTrack = 0;
        private DifficultyLevel _raceDiff = DifficultyLevel.Medium;

        private CombatModeType _combatMode = CombatModeType.TargetChallenge;
        private DifficultyLevel _combatDiff = DifficultyLevel.Medium;

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.MainMenu);
            }
            if (InputManager.Instance != null)
            {
                InputManager.Instance.SetActionMap(InputActionMapMode.UI);
            }
            BuildUI();
        }

        private void BuildUI()
        {
            var canvas = UIBuilderHelper.CreateOverlayCanvas("MainMenuCanvas", 10);
            var root = UIBuilderHelper.CreateFullStretchPanel(canvas.transform, "Root", new Color(.035f,.05f,.075f));
            root.gameObject.AddComponent<SafeAreaFitter>();

            var menu = UIBuilderHelper.CreateFullStretchPanel(root, "Menu", Color.clear);
            _menu = menu.gameObject.AddComponent<CanvasGroup>();
            // Left navigation column
            var nav = UIBuilderHelper.CreatePanel(menu, "NavColumn", new Color(.043f,.073f,.112f),
                new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0, 0), new Vector2(340f, 0));
            UIBuilderHelper.AddVerticalLayout(nav, 6f, 18);

            UIBuilderHelper.CreateText(nav, "Logo", "PROJECT FREEDOM", 26, TextAnchor.MiddleCenter,
                new Color(0.25f, 0.78f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero)
                .gameObject.AddComponent<LayoutElement>().preferredHeight = 42f;

            _profileBannerText = UIBuilderHelper.CreateText(nav, "ProfileInfo", "", 14, TextAnchor.MiddleCenter,
                new Color(0.82f, 0.90f, 0.96f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            _profileBannerText.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;
            RefreshProfileBanner();

            var gm = GameManager.Instance;
            if (gm != null && gm.HasSavedProgress())
            {
                UIBuilderHelper.CreateButton(nav, "BtnContinue", "Continue Game", new Color(0.14f, 0.56f, 0.34f),
                    () => { FlushLevels(); gm.ContinueGame(); }, 46f, 18);
            }

            _newGame = UIBuilderHelper.CreateButton(nav, "BtnNewGame", "New Game", new Color(0.18f, 0.42f, 0.72f),
                OnNewGameClicked, 46f, 18);
            UIBuilderHelper.CreateButton(nav, "BtnFreeRoam", "Free Roam", new Color(0.18f, 0.42f, 0.72f),
                () => gm?.EnterFreeRoam(), 46f, 18);
            UIBuilderHelper.CreateButton(nav, "BtnRacing", "Racing Modes", new Color(0.20f, 0.36f, 0.62f),
                () => ShowRacingPanel(menu), 46f, 18);
            UIBuilderHelper.CreateButton(nav, "BtnCombat", "Combat Modes", new Color(0.58f, 0.24f, 0.22f),
                () => ShowCombatPanel(menu), 46f, 18);
            UIBuilderHelper.CreateButton(nav, "BtnChallenges", "Challenges (14)", new Color(0.32f, 0.38f, 0.62f),
                () => ShowChallengesPanel(menu), 46f, 18);
            UIBuilderHelper.CreateButton(nav, "BtnGarage", "Garage & Customize", new Color(0.52f, 0.38f, 0.16f),
                () => gm?.EnterGarage(), 46f, 18);
            UIBuilderHelper.CreateButton(nav, "BtnSettings", "Settings", new Color(0.24f, 0.28f, 0.35f),
                () => ShowSettingsPanel(menu), 46f, 18);
            UIBuilderHelper.CreateButton(nav, "BtnStats", "Achievements & Stats", new Color(0.24f, 0.28f, 0.35f),
                () => ShowStatsPanel(menu), 46f, 18);
            UIBuilderHelper.CreateButton(nav, "BtnHelp", "How to Play & Credits", new Color(0.24f, 0.28f, 0.35f),
                () => ShowHelpPanel(menu), 46f, 18);

            if (!Application.isMobilePlatform)
            {
                UIBuilderHelper.CreateButton(nav, "BtnExit", "Exit", new Color(0.38f, 0.16f, 0.16f),
                    Application.Quit, 46f, 18);
            }

            foreach (var btn in nav.GetComponentsInChildren<Button>())
            {
                btn.image.color = btn.name == "BtnFreeRoam" ? new Color(.03f,.46f,.57f) : new Color(.09f,.154f,.215f);
                Sign.Add(btn.transform,btn.name,28);
                var text = btn.GetComponentInChildren<Text>();
                text.alignment = TextAnchor.MiddleLeft;
                text.rectTransform.offsetMin = new Vector2(58,2);
            }
            ShowWelcomePanel(menu);
            BuildOverwriteDialog(root);
            UIBuilderHelper.Focus(nav);
        }

        private void RefreshProfileBanner()
        {
            var prog = GameManager.Instance?.CurrentSave?.progression;
            if (prog != null && _profileBannerText != null)
            {
                _profileBannerText.text = $"Lvl {prog.level} | {prog.credits} CR | Missions: {prog.completedMissions.Count}/14";
            }
        }

        private RectTransform CreateRightPanel(Transform root, string title)
        {
            if (_activeSubPanel != null) { _activeSubPanel.gameObject.SetActive(false); Destroy(_activeSubPanel.gameObject); }
            _activeSubPanel = UIBuilderHelper.CreatePanel(root, "RightPanel", new Color(0.10f, 0.14f, 0.21f, 0.95f),
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(340f, 20f), new Vector2(-20f, -20f));
            UIBuilderHelper.AddVerticalLayout(_activeSubPanel, 10f, 20);

            var hdr = UIBuilderHelper.CreateText(_activeSubPanel, "Title", title, 24, TextAnchor.MiddleLeft,
                new Color(0.95f, 0.85f, 0.35f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            hdr.gameObject.AddComponent<LayoutElement>().preferredHeight = 38f;
            return _activeSubPanel;
        }

        private void ShowWelcomePanel(Transform root)
        {
            var p = UIBuilderHelper.CreatePanel(root,"Home",new Color(.035f,.05f,.075f),
                Vector2.zero,Vector2.one,new Vector2(340,0),Vector2.zero);
            _activeSubPanel = p;
            var art = UIBuilderHelper.CreatePanel(p,"Vista",Color.clear,Vector2.zero,Vector2.one,new Vector2(0,202),Vector2.zero);
            SunsetIntro.Landscape(art,true);
            var strip = UIBuilderHelper.CreatePanel(p,"Footer",new Color(.055f,.093f,.141f),Vector2.zero,new Vector2(1,0),Vector2.zero,new Vector2(0,202));
            UIBuilderHelper.CreatePanel(strip,"Line",new Color(.97f,.59f,.29f),new Vector2(0,1),Vector2.one,new Vector2(0,-3),Vector2.zero);
            UIBuilderHelper.CreateText(strip,"Overline","FREE ROAM     /     05 DISTRICTS",16,TextAnchor.MiddleLeft,new Color(1,.71f,.43f),Vector2.zero,Vector2.one,new Vector2(36,123),new Vector2(-270,-32));
            UIBuilderHelper.CreateText(strip,"Heading","Explore the valley",34,TextAnchor.MiddleLeft,Color.white,Vector2.zero,Vector2.one,new Vector2(36,63),new Vector2(-270,-68));
            UIBuilderHelper.CreateText(strip,"Audio","Electric Dreams   /   Scott Buckley",16,TextAnchor.MiddleLeft,new Color(.64f,.77f,.85f),Vector2.zero,Vector2.one,new Vector2(36,16),new Vector2(-270,-135));
            var play = UIBuilderHelper.CreateButton(strip,"PlayNow","PLAY   >",new Color(.04f,.48f,.61f),()=>GameManager.Instance.EnterFreeRoam(),68,24);
            var rt = (RectTransform)play.transform;
            rt.anchorMax = rt.anchorMin = new Vector2(1,.5f);
            rt.anchoredPosition = new Vector2(-150,0);
        }

        private void ShowMixer(Transform root)
        {
            var panel = CreateRightPanel(root,"Sound levels");
            var game = GameManager.Instance;
            var s = game.CurrentSave.settings;
            var teal = new Color(.06f,.55f,.67f);
            void Row(string name, float current, System.Action<float> assign)
            {
                var row = UIBuilderHelper.CreateFullStretchPanel(panel,name+"Row",new Color(.066f,.105f,.16f));
                Sign.Add(row,name);
                row.gameObject.AddComponent<LayoutElement>().preferredHeight = 63;
                UIBuilderHelper.CreateText(row,"Channel",name,19,TextAnchor.MiddleLeft,Color.white,Vector2.zero,new Vector2(0,1),new Vector2(47,0),new Vector2(173,0));
                var label = UIBuilderHelper.CreateText(row,"Value",Mathf.RoundToInt(current*100)+"%",19,TextAnchor.MiddleRight,Color.white,new Vector2(1,0),Vector2.one,new Vector2(-90,0),new Vector2(-20,0));
                var hit = UIBuilderHelper.CreatePanel(row,"Gain"+name,Color.clear,Vector2.zero,Vector2.one,new Vector2(175,0),new Vector2(-97,0));
                var track = UIBuilderHelper.CreatePanel(hit,"Track",new Color(.16f,.25f,.34f),new Vector2(0,.5f),new Vector2(1,.5f),new Vector2(16,-6),new Vector2(-16,6));
                var fill = UIBuilderHelper.CreateFullStretchPanel(track,"Level",teal);
                var thumb = UIBuilderHelper.CreatePanel(track,"Thumb",Color.white,Vector2.zero,new Vector2(0,1),new Vector2(-14,-12),new Vector2(14,12));
                var slider = hit.gameObject.AddComponent<Slider>();
                slider.handleRect = thumb;
                slider.fillRect = fill;
                slider.targetGraphic = thumb.GetComponent<Image>();
                slider.wholeNumbers = true;
                slider.maxValue = 100;
                slider.SetValueWithoutNotify(current*100);
                slider.onValueChanged.AddListener(value =>
                {
                    assign(value*.01f);
                    label.text = value+"%";
                    game.GraphicsAndAudio.MixVolumes(s);
                    _saveAfter = Time.unscaledTime + .25f;
                });
            }
            Row("Master",s.masterVolume,v=>s.masterVolume=v);
            Row("Music",s.musicVolume,v=>s.musicVolume=v);
            Row("Effects",s.sfxVolume,v=>s.sfxVolume=v);
            Row("Vehicle",s.vehicleVolume,v=>s.vehicleVolume=v);
            Row("Environment",s.ambienceVolume,v=>s.ambienceVolume=v);
            Row("Combat",s.combatVolume,v=>s.combatVolume=v);
            void Refresh()
            {
                game.GraphicsAndAudio.MixVolumes(s);
                game.SaveNow();
                ShowMixer(root);
            }
            UIBuilderHelper.CreateButton(panel,"Silence",s.muted ? "Unmute" : "Mute all",teal,()=>{s.muted=!s.muted;Refresh();},46);
            UIBuilderHelper.CreateButton(panel,"DefaultAudio","Restore audio defaults",new Color(.19f,.26f,.38f),()=>{s.ResetAudio();Refresh();},46);
            UIBuilderHelper.CreateButton(panel,"ReturnSettings","Back to settings",new Color(.19f,.26f,.38f),()=>ShowSettingsPanel(root),46);
        }

        private float _saveAfter;
        private void OnDisable() => FlushLevels();
        private void FlushLevels()
        {
            if (_saveAfter > 0) GameManager.Instance?.SaveNow();
            _saveAfter = 0;
        }

        private void ShowRacingPanel(Transform root)
        {
            var p = CreateRightPanel(root, "Racing Setup");
            var info = UIBuilderHelper.CreateText(p, "Sel", "", 18, TextAnchor.MiddleLeft, Color.cyan, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            info.gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;

            string[] names={"Metro Circuit","Coastal Highway","Redrock Rally"};
            void UpdateLabel() => info.text = $"{_raceMode}   /   {names[_raceTrack]}   /   {(_raceMode==RaceModeType.TimeTrial?"Solo":_raceDiff.ToString())}";
            UpdateLabel();

            UIBuilderHelper.CreateButton(p, "CycleMode", "Change race type", new Color(0.22f, 0.38f, 0.62f), () =>
            {
                _raceMode = (RaceModeType)(((int)_raceMode + 1) % 4);
                if(_raceMode==RaceModeType.Sprint) _raceTrack=1;
                if(_raceMode==RaceModeType.OffRoad) _raceTrack=2;
                if(_raceMode==RaceModeType.Circuit) _raceTrack=0;
                UpdateLabel();
            });
            UIBuilderHelper.CreateButton(p, "CycleTrack", "Change course", new Color(0.22f, 0.38f, 0.62f), () =>
            {
                _raceTrack = (_raceTrack + 1) % 3;
                if(_raceMode!=RaceModeType.TimeTrial)
                    _raceMode=_raceTrack==0?RaceModeType.Circuit:_raceTrack==1?RaceModeType.Sprint:RaceModeType.OffRoad;
                UpdateLabel();
            });
            UIBuilderHelper.CreateButton(p, "CycleDiff", "Cycle AI Difficulty (Easy / Medium / Hard)", new Color(0.22f, 0.38f, 0.62f), () =>
            {
                _raceDiff = (DifficultyLevel)(((int)_raceDiff + 1) % 3);
                UpdateLabel();
            });
            UIBuilderHelper.CreateButton(p, "StartRace", "START RACE", new Color(0.14f, 0.62f, 0.34f), () =>
            {
                GameManager.Instance?.EnterRacing(_raceMode, _raceTrack, _raceDiff);
            }, 52f, 20);
        }

        private void ShowCombatPanel(Transform root)
        {
            var p = CreateRightPanel(root, "Combat Arena Setup");
            var info = UIBuilderHelper.CreateText(p, "Sel", "", 18, TextAnchor.MiddleLeft, new Color(1f, 0.6f, 0.4f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            info.gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;

            void UpdateLabel() => info.text = $"Mode: {_combatMode}   |   Bot Difficulty: {_combatDiff}";
            UpdateLabel();

            UIBuilderHelper.CreateButton(p, "CycleMode", "Cycle Mode (Target / FreeForAll / Survival / Arena)", new Color(0.55f, 0.26f, 0.24f), () =>
            {
                _combatMode = (CombatModeType)(((int)_combatMode + 1) % 4);
                UpdateLabel();
            });
            UIBuilderHelper.CreateButton(p, "CycleDiff", "Cycle Bot Difficulty (Easy / Medium / Hard)", new Color(0.55f, 0.26f, 0.24f), () =>
            {
                _combatDiff = (DifficultyLevel)(((int)_combatDiff + 1) % 3);
                UpdateLabel();
            });
            UIBuilderHelper.CreateButton(p, "StartCombat", "DEPLOY TO ARENA", new Color(0.14f, 0.62f, 0.34f), () =>
            {
                GameManager.Instance?.EnterCombat(_combatMode, _combatDiff);
            }, 52f, 20);
        }

        private void ShowChallengesPanel(Transform root)
        {
            var p = CreateRightPanel(root, "Challenges & Missions");
            var missions = MissionCatalog.CreateDefaultMissions();
            var completed = GameManager.Instance?.CurrentSave?.progression?.completedMissions;

            // Scrollable list container
            var scrollGo = new GameObject("Scroll");
            scrollGo.transform.SetParent(p, false);
            scrollGo.AddComponent<LayoutElement>().preferredHeight = 520f;
            var sr = scrollGo.AddComponent<ScrollRect>();
            _challenges = sr;
            sr.horizontal = false;
            sr.scrollSensitivity = 36f;

            var viewport = UIBuilderHelper.CreateFullStretchPanel(scrollGo.transform, "Viewport", new Color(0f, 0f, 0f, 0.2f));
            viewport.gameObject.AddComponent<Mask>().showMaskGraphic = true;

            var content = UIBuilderHelper.CreatePanel(viewport, "Content", Color.clear,
                new Vector2(0f, 1f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            content.pivot = new Vector2(0.5f, 1f);
            UIBuilderHelper.AddVerticalLayout(content, 6f, 6);
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            sr.viewport = viewport;
            sr.content = content;

            foreach (var m in missions)
            {
                bool done = completed != null && completed.Contains(m.id);
                string tag = done ? "[DONE] " : "";
                Color btnCol = done ? new Color(0.18f, 0.45f, 0.30f) : new Color(0.22f, 0.30f, 0.46f);
                string missionId = m.id;
                float rate = done ? MissionInstanceState.ReplayRate : 1f;
                UIBuilderHelper.CreateButton(content, m.id,
                    $"{tag}{m.title} ({m.districtName}) / {(int)(m.rewardCredits * rate)} CR / {(int)(m.rewardXp * rate)} XP",
                    btnCol,
                    () => GameManager.Instance?.EnterChallenge(missionId), 40f, 14);
            }
        }

        private void ShowSettingsPanel(Transform root)
        {
            var p = CreateRightPanel(root, "Graphics, Audio & Controls Settings");
            var s = GameManager.Instance?.CurrentSave?.settings;
            if (s == null) return;

            var status = UIBuilderHelper.CreateText(p, "Status", "", 16, TextAnchor.MiddleLeft, Color.cyan, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            status.gameObject.AddComponent<LayoutElement>().preferredHeight = 64f;

            p.GetComponent<VerticalLayoutGroup>().spacing=6;
            void RefreshText()
            {
                status.text = $"Preset: {s.qualityPreset} | Scale: {s.renderScale:F2} | FPS Cap: {s.targetFps} | Shadows: {s.shadowsEnabled} | AA: {s.antiAliasing}\n" +
                              $"Audio: {(s.muted ? "MUTED" : $"{Mathf.RoundToInt(s.masterVolume * 100)}%")} | Sens: {s.cameraSensitivity:F1} | Reduced Motion: {s.reducedMotion}\n" +
                              $"Touch {s.touchControlScale:P0}   |   Aim assist {s.aimAssistEnabled}   |   Gyro {s.gyroAimEnabled}   |   Tilt {s.tiltSteerEnabled}";
            }
            RefreshText();

            UIBuilderHelper.CreateButton(p, "PresetLow", "Preset: LOW (Recommended for Intel Iris Xe / Budget Mobile)", new Color(0.24f, 0.42f, 0.56f), () =>
            {
                s.ApplyPresetDefaults(QualityPresetLevel.Low);
                GameManager.Instance.GraphicsAndAudio.ApplySettings(s);
                GameManager.Instance.SaveNow();
                RefreshText();
            });
            UIBuilderHelper.CreateButton(p, "PresetMed", "Preset: MEDIUM", new Color(0.24f, 0.42f, 0.56f), () =>
            {
                s.ApplyPresetDefaults(QualityPresetLevel.Medium);
                GameManager.Instance.GraphicsAndAudio.ApplySettings(s);
                GameManager.Instance.SaveNow();
                RefreshText();
            });
            UIBuilderHelper.CreateButton(p, "PresetHigh", "Preset: HIGH", new Color(0.24f, 0.42f, 0.56f), () =>
            {
                s.ApplyPresetDefaults(QualityPresetLevel.High);
                GameManager.Instance.GraphicsAndAudio.ApplySettings(s);
                GameManager.Instance.SaveNow();
                RefreshText();
            });
            UIBuilderHelper.CreateButton(p, "ToggleFps", "Toggle Target FPS (30 / 60)", new Color(0.25f, 0.32f, 0.44f), () =>
            {
                s.targetFps = s.targetFps == 30 ? 60 : 30;
                GameManager.Instance.GraphicsAndAudio.ApplySettings(s);
                GameManager.Instance.SaveNow();
                RefreshText();
            });
            UIBuilderHelper.CreateButton(p, "Mixer", "Audio levels", new Color(.05f,.44f,.55f), () => ShowMixer(root));
            UIBuilderHelper.CreateButton(p, "ToggleMute", "Toggle Audio Mute", new Color(0.25f, 0.32f, 0.44f), () =>
            {
                s.muted = !s.muted;
                GameManager.Instance.GraphicsAndAudio.ApplySettings(s);
                GameManager.Instance.SaveNow();
                RefreshText();
            });
            UIBuilderHelper.CreateButton(p, "ToggleReducedMotion", "Toggle Reduced Motion & Screen Shake", new Color(0.25f, 0.32f, 0.44f), () =>
            {
                s.reducedMotion = !s.reducedMotion;
                s.cameraShakeStrength = s.reducedMotion ? 0f : 0.6f;
                GameManager.Instance.SaveNow();
                RefreshText();
            });
            UIBuilderHelper.CreateButton(p,"Controls","Controls and display",new Color(.06f,.42f,.54f),()=>ShowControls(root));
            UIBuilderHelper.CreateButton(p, "TouchSize", "Touch buttons   /   Compact, regular or bold", new Color(.21f,.31f,.41f), () =>
            {
                s.touchControlScale = s.touchControlScale<1 ? 1 : s.touchControlScale>1 ? .86f : 1.03f;
                GameManager.Instance.SaveNow();
                RefreshText();
            });
            UIBuilderHelper.CreateButton(p, "ToggleSensors", "Toggle Tilt Steer / Gyro Aim (Sensors w/ Touch Fallback)", new Color(0.25f, 0.32f, 0.44f), () =>
            {
                s.tiltSteerEnabled = !s.tiltSteerEnabled;
                s.gyroAimEnabled = s.tiltSteerEnabled;
                InputManager.Instance?.CalibrateTiltNeutral();
                GameManager.Instance.SaveNow();
                RefreshText();
            });
        }

        private void ShowControls(Transform root)
        {
            var p=CreateRightPanel(root,"Controls and display");
            var gm=GameManager.Instance;
            var s=gm.CurrentSave.settings;
            var teal=new Color(.06f,.4f,.54f);
            void Option(string id,System.Func<string> label,System.Action change)
            {
                Button button=null;
                button=UIBuilderHelper.CreateButton(p,id,label(),teal,()=>
                {
                    change();
                    gm.SaveNow();
                    button.GetComponentInChildren<Text>().text=label();
                },40);
            }
            string[] times={"Cycle","Noon","Sunset","Night"};
            string[] skies={"Changing","Clear","Rain","Fog"};
            Option("CityTime",()=>"Valley time   /   "+times[s.cityTime],()=>s.cityTime=(s.cityTime+1)%4);
            Option("CityWeather",()=>"Weather   /   "+skies[s.cityWeather],()=>s.cityWeather=(s.cityWeather+1)%4);
            Option("Sensitivity",()=>$"Look speed   /   {s.cameraSensitivity:0.##}x",()=>
                s.cameraSensitivity=s.cameraSensitivity>=2 ? .5f : s.cameraSensitivity+.25f);
            Option("Flip",()=>"Vertical look   /   "+(s.invertY?"Inverted":"Normal"),()=>s.invertY=!s.invertY);
            Option("AimHelp",()=>"Aim help   /   "+(s.aimAssistEnabled?"On":"Off"),()=>s.aimAssistEnabled=!s.aimAssistEnabled);
            Option("DriveHelp",()=>"Cornering help   /   "+(s.cornerAssist?"On":"Off"),()=>s.cornerAssist=!s.cornerAssist);
            Option("Opacity",()=>$"Touch opacity   /   {s.touchOpacity:P0}",()=>
                s.touchOpacity=s.touchOpacity>.8f ? .4f : s.touchOpacity<.6f ? .72f : .95f);
            Option("Handedness",()=>"Steering and joystick   /   "+(s.leftHandedTouch?"Right":"Left"),
                ()=>s.leftHandedTouch=!s.leftHandedTouch);
            if (!Application.isMobilePlatform)
                UIBuilderHelper.CreateButton(p,"DisplayKeys","Display and driving keys",teal,()=>ShowDisplay(root),40);
            UIBuilderHelper.CreateButton(p,"ControlsBack","Back",new Color(.2f,.27f,.39f),()=>ShowSettingsPanel(root));
        }

        private void ShowDisplay(Transform root)
        {
            var p=CreateRightPanel(root,"Display and driving keys");
            var gm=GameManager.Instance;
            var settings=gm.CurrentSave.settings;
            Color tone=new Color(.08f,.36f,.48f);
            string[] modes={"Windowed","Fullscreen","Borderless"};
            int width=settings.resolutionWidth, height=settings.resolutionHeight, mode=settings.fullscreenMode;
            Button resolution=null, window=null;
            string Size() => $"Resolution   /   {width} x {height}";
            window=UIBuilderHelper.CreateButton(p,"Window","Mode   /   "+modes[mode],tone,()=>
            {
                mode=(mode+1)%modes.Length;
                window.GetComponentInChildren<Text>().text="Mode   /   "+modes[mode];
            },38);
            resolution=UIBuilderHelper.CreateButton(p,"Resolution",Size(),tone,()=>
            {
                var sizes=new System.Collections.Generic.List<Vector2Int>{new Vector2Int(1280,720)};
                foreach (var res in Screen.resolutions)
                {
                    var size=new Vector2Int(res.width,res.height);
                    if (size.x>=1024 && size.y>=600 && !sizes.Contains(size)) sizes.Add(size);
                }
                if (sizes.Count==1) sizes.Add(new Vector2Int(1600,900));
                var next=sizes[(sizes.IndexOf(new Vector2Int(width,height))+1)%sizes.Count];
                width=next.x;
                height=next.y;
                resolution.GetComponentInChildren<Text>().text=Size();
            },38);
            UIBuilderHelper.CreateButton(p,"ApplyDisplay","Apply display",new Color(.1f,.48f,.39f),()=>
            {
                settings.fullscreenMode=mode;
                settings.resolutionWidth=width;
                settings.resolutionHeight=height;
                gm.GraphicsAndAudio.ApplySettings(settings,true);
                gm.SaveNow();
            },38);
            string[] actions={"Accelerate","Brake / reverse","Steer left","Steer right"};
            int waiting=-1;
            for(int slot=0;slot<actions.Length;slot++)
            {
                int index=slot;
                Button key=null;
                string Label() => actions[index]+"   /   "+InputManager.DriveKey(settings,index);
                key=UIBuilderHelper.CreateButton(p,"Bind"+slot,Label(),tone,()=>
                {
                    if (waiting!=-1) return;
                    waiting=index;
                    StartCoroutine(Capture());
                },38);
                System.Collections.IEnumerator Capture()
                {
                    Text label=key.GetComponentInChildren<Text>();
                    label.text="Press a letter   /   Esc cancels";
                    yield return null;
                    while (p && p.gameObject.activeInHierarchy)
                    {
                        var kb=UnityEngine.InputSystem.Keyboard.current;
                        if (kb!=null && kb.escapeKey.wasPressedThisFrame) break;
                        if (kb!=null && kb.anyKey.wasPressedThisFrame)
                        {
                            foreach(var control in kb.allKeys)
                            {
                                if (!control.wasPressedThisFrame) continue;
                                if (!InputManager.BindDriveKey(settings,index,control.keyCode))
                                {
                                    label.text="Choose an unused letter   /   Esc cancels";
                                    continue;
                                }
                                gm.SaveNow();
                                waiting=-1;
                                label.text=Label();
                                yield break;
                            }
                        }
                        yield return null;
                    }
                    waiting=-1;
                    if (label) label.text=Label();
                }
            }
            UIBuilderHelper.CreateButton(p,"ResetDriving","Restore WASD",tone,()=>
            {
                settings.drivingKeys="WASD";
                gm.SaveNow();
                ShowDisplay(root);
            },38);
            UIBuilderHelper.CreateButton(p,"DisplayBack","Back",tone,()=>ShowControls(root),38);
        }

        private void ShowStatsPanel(Transform root)
        {
            var p = CreateRightPanel(root, "Achievements & Career Statistics");
            var prog = GameManager.Instance?.CurrentSave?.progression;
            if (prog == null) return;

            string achList = prog.achievements.Count > 0 ? string.Join(", ", prog.achievements) : "None unlocked yet";
            var txt = UIBuilderHelper.CreateText(p, "StatsBody",
                $"Player Level: {prog.level} (XP: {prog.xp}/{ProgressionCalculator.GetRequiredXpForNextLevel(prog.level)})\n" +
                $"Credits: {prog.credits} CR\n" +
                $"Missions Completed: {prog.completedMissions.Count} / 14\n" +
                $"Races Completed / Won: {prog.totalRacesCompleted} / {prog.totalRacesWon}\n" +
                $"Combat Bots Defeated: {prog.totalBotsDefeated}\n" +
                $"Training Targets Hit: {prog.totalTargetsHit}\n" +
                $"Highest Survival Wave: {prog.highestSurvivalWave}\n" +
                $"Data Shards Collected: {prog.collectiblesFound}\n\n" +
                $"Unlocked Achievements ({prog.achievements.Count}):\n{achList}",
                16, TextAnchor.UpperLeft, Color.white, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            txt.gameObject.AddComponent<LayoutElement>().preferredHeight = 380f;
        }

        private void ShowHelpPanel(Transform root)
        {
            var p = CreateRightPanel(root, "Controls, How to Play & Credits");
            var txt = UIBuilderHelper.CreateText(p, "HelpBody",
                "DESKTOP CONTROLS:\n" +
                "  On Foot: WASD Move | Mouse Look | Shift Sprint | Space Jump | Ctrl/C Crouch\n" +
                "           LMB Shoot | RMB Aim | R Reload | 1/2/3 Blasters | E Enter Vehicle | M Map | Esc or Middle Click Pause\n" +
                "  Vehicle: W Throttle | S Brake/Reverse | A/D Steer | Space Handbrake | Shift Boost\n" +
                "           H Horn | V Cycle Camera (Chase/Hood/First-Person) | R Reset Upright | E Exit\n\n" +
                "MOBILE CONTROLS:\n" +
                "  Left Virtual Joystick, Right Drag-Look Pad, Dedicated Fire/Aim/Reload/Jump/Interact buttons.\n" +
                "  Optional Gyro Aim & Tilt Steering with touch fallback in Settings.\n\n" +
                "CREDITS:\n" +
                "  Project Freedom / Original Offline 3D Action & Racing Sandbox (Unity 6 LTS / URP).\n" +
                "  Electric Dreams and Twilight Echo by Scott Buckley - released under CC BY 4.0.\n  www.scottbuckley.com.au   /   https://creativecommons.org/licenses/by/4.0/\n  Streaming conversion, looping and fades. Sunset artwork supplied by the project owner.",
                15, TextAnchor.UpperLeft, Color.white, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            txt.gameObject.AddComponent<LayoutElement>().preferredHeight = 420f;
        }

        private void BuildOverwriteDialog(Transform root)
        {
            var dlg = UIBuilderHelper.CreateFullStretchPanel(root, "ConfirmOverwrite", new Color(0f, 0f, 0f, 0.78f));
            var box = UIBuilderHelper.CreatePanel(dlg, "Box", new Color(0.12f, 0.16f, 0.24f, 1f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-220f, -110f), new Vector2(220f, 110f));
            UIBuilderHelper.AddVerticalLayout(box, 12f, 18);

            UIBuilderHelper.CreateText(box, "Msg", "Start New Game?\nExisting saved progress will be overwritten.", 18,
                TextAnchor.MiddleCenter, Color.white, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero)
                .gameObject.AddComponent<LayoutElement>().preferredHeight = 70f;

            UIBuilderHelper.CreateButton(box, "ConfirmYes", "Overwrite & Start New Game", new Color(0.75f, 0.22f, 0.22f), () =>
            {
                dlg.gameObject.SetActive(false);
                _menu.interactable = true;
                GameManager.Instance?.StartNewGame();
            });
            UIBuilderHelper.CreateButton(box, "ConfirmNo", "Cancel", new Color(0.28f, 0.34f, 0.42f), () =>
            {
                dlg.gameObject.SetActive(false);
                _menu.interactable = true;
                _newGame.Select();
            });
            dlg.gameObject.SetActive(false);
            _confirmOverwriteDialog = dlg.gameObject;
        }

        private void OnNewGameClicked()
        {
            if (GameManager.Instance != null && GameManager.Instance.HasSavedProgress() && _confirmOverwriteDialog != null)
            {
                _menu.interactable = false;
                _confirmOverwriteDialog.SetActive(true);
                _confirmOverwriteDialog.transform.Find("Box/ConfirmNo").GetComponent<Button>().Select();
            }
            else
            {
                GameManager.Instance?.StartNewGame();
            }
        }
    }
}
