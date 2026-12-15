using ProjectFreedom.Combat;
using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Input;
using ProjectFreedom.Map;
using ProjectFreedom.Missions;
using ProjectFreedom.Player;
using ProjectFreedom.Racing;
using ProjectFreedom.Vehicles;
using ProjectFreedom.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectFreedom.UI
{
    public class GameplayHUD : MonoBehaviour
    {
        private Text _topLeftStatus;
        private int _startingCredits, _wallet, _lastGain;
        private float _gainUntil;
        private Text _objectiveText;
        private Text _contextCenterText;
        private Text _bottomRightStats;
        private Text _countdownBanner;
        private Text _fpsText, _wanted;
        private ProjectFreedom.World.ValleyPatrol _patrol;
        private float _fpsTimer;
        private int _fpsFrames;
        private string _fpsDisplay = "FPS: --";
        private GameObject _crosshair;
        private Button _pauseButton;
        private Button _mapButton;
        private GameObject _pausePanel;
        private GameObject _resultsPanel;
        private Text _resultsTitle;
        private Text _resultsBody;
        private GameObject _fullMapPanel;
        private GameObject _fix, _use;
        private GameObject _touchRoot;
        private GameObject _touchFootGroup;
        private GameObject _touchVehicleGroup;
        private MinimapController _minimap;

        private CombatActor _playerCombat;
        private VehicleInteraction _vehInteraction;
        private MissionBeacon[] _beacons;
        private Transform _walker;
        private float _nextPreview;
        private string _preview;
        private RaceManager _raceManager;
        private CombatArenaManager _combatManager;

        // Touch driving flags
        private bool _touchEnabled;
        private FirstDrive _lesson;
        private bool _tGas, _tBrake, _tLeft, _tRight, _tHandbrake, _tBoost;

        private void Start()
        {
            _playerCombat = FindFirstObjectByType<CombatActor>();
            if (_playerCombat != null && !_playerCombat.IsPlayer)
            {
                var actors = FindObjectsByType<CombatActor>(FindObjectsSortMode.None);
                foreach (var a in actors)
                {
                    if (a.IsPlayer) { _playerCombat = a; break; }
                }
            }
            _vehInteraction = FindFirstObjectByType<VehicleInteraction>();
            if (_vehInteraction != null)
            {
                _walker = FindFirstObjectByType<PlayerController>()?.transform;
                _beacons = FindObjectsByType<MissionBeacon>(FindObjectsSortMode.None);
            }
            _raceManager = FindFirstObjectByType<RaceManager>();
            _combatManager = FindFirstObjectByType<CombatArenaManager>();

            _startingCredits = _wallet = GameManager.Instance?.CurrentSave?.progression?.credits ?? 0;
            BuildHud();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged += HandleStateChanged;
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged -= HandleStateChanged;
            }
        }

        private void BuildHud()
        {
            var canvas = UIBuilderHelper.CreateOverlayCanvas("GameplayHUDCanvas", 20);
            var safeRoot = UIBuilderHelper.CreateFullStretchPanel(canvas.transform, "SafeRoot", Color.clear);
            safeRoot.gameObject.AddComponent<SafeAreaFitter>();

            _patrol=FindFirstObjectByType<ProjectFreedom.World.ValleyPatrol>();
            if (_patrol)
            {
                _wanted=UIBuilderHelper.CreateText(safeRoot,"PatrolStatus","",17,TextAnchor.UpperLeft,
                    new Color(1,.73f,.29f),Vector2.up,Vector2.up,new Vector2(17,-212),new Vector2(358,-149));
                _wanted.gameObject.AddComponent<Outline>().effectColor=new Color(.01f,.025f,.045f,1);
                _wanted.raycastTarget=false;
            }

            // Top-left Player & Mission status
            var tl = UIBuilderHelper.CreatePanel(safeRoot, "TopLeft", new Color(0.06f, 0.09f, 0.14f, 0.72f),
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -124f), new Vector2(360f, -14f));
            _topLeftStatus = UIBuilderHelper.CreateText(tl, "Stats", "HP: 100 | Shield: 50", 16, TextAnchor.UpperLeft,
                Color.white, Vector2.zero, Vector2.one, new Vector2(10f, 52f), new Vector2(-10f, -8f));
            _objectiveText = UIBuilderHelper.CreateText(tl, "Obj", "Free Roam — Explore Horizon Valley", 14, TextAnchor.UpperLeft,
                new Color(0.95f, 0.85f, 0.35f), Vector2.zero, Vector2.one, new Vector2(10f, 8f), new Vector2(-10f, -54f));
            _fpsText = UIBuilderHelper.CreateText(safeRoot, "FpsLabel", "FPS: --", 12, TextAnchor.UpperLeft,
                new Color(0.75f, 0.95f, 0.75f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -148f), new Vector2(180f, -126f));

            _fpsText.gameObject.AddComponent<Outline>().effectColor=Color.black;
            // Top-right Minimap + Pause/Map Buttons
            var mapPanel = UIBuilderHelper.CreatePanel(safeRoot, "MinimapBox", new Color(0.08f, 0.14f, 0.18f, 0.82f),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-180f, -180f), new Vector2(-14f, -14f));
            var arrow = UIBuilderHelper.CreatePanel(mapPanel, "PlayerArrow", Color.cyan,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-6f, -6f), new Vector2(6f, 6f));
            var wp = UIBuilderHelper.CreatePanel(mapPanel, "Waypoint", Color.yellow,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-5f, -5f), new Vector2(5f, 5f));
            wp.gameObject.SetActive(false);
            var distTxt = UIBuilderHelper.CreateText(mapPanel, "District", "Recreational Hub", 12, TextAnchor.LowerCenter,
                Color.white, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(4f, 4f), new Vector2(-4f, 24f));

            _minimap = mapPanel.gameObject.AddComponent<MinimapController>();
            _minimap.Configure(mapPanel, arrow, wp, distTxt);
            _pauseButton = UIBuilderHelper.CreateButton(safeRoot, "BtnPause", "Pause", new Color(0.22f, 0.28f, 0.38f, 0.85f), TogglePause, 32f, 13);
            _pauseButton.GetComponent<RectTransform>().SetAnchorAndOffset(new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-299f, -60f), new Vector2(-188f, -14f));
            if (_raceManager == null && _combatManager == null)
            {
                _mapButton = UIBuilderHelper.CreateButton(safeRoot, "BtnMap", "Map", new Color(0.22f, 0.34f, 0.44f, 0.85f), ToggleFullMap, 32f, 13);
                _mapButton.GetComponent<RectTransform>().SetAnchorAndOffset(new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-299f, -112f), new Vector2(-188f, -66f));

            }

            // Center Crosshair & Prompt & Countdown
            _crosshair = UIBuilderHelper.CreatePanel(safeRoot, "Crosshair", new Color(0.3f, 0.95f, 1f, 0.85f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-3f, -3f), new Vector2(3f, 3f)).gameObject;

            _contextCenterText = UIBuilderHelper.CreateText(safeRoot, "CenterPrompt", "", 18, TextAnchor.MiddleCenter,
                Color.yellow, new Vector2(0.5f, 0.28f), new Vector2(0.5f, 0.28f), new Vector2(-240f, -24f), new Vector2(240f, 24f));

            if (_raceManager)
            {
                _contextCenterText.rectTransform.anchorMin = _contextCenterText.rectTransform.anchorMax = new Vector2(.5f,.82f);
                _contextCenterText.fontSize=23;
                _contextCenterText.gameObject.AddComponent<Outline>().effectColor=Color.black;
            }
            _countdownBanner = UIBuilderHelper.CreateText(safeRoot, "Countdown", "", 48, TextAnchor.MiddleCenter,
                new Color(1f, 0.85f, 0.2f), new Vector2(0.5f, 0.65f), new Vector2(0.5f, 0.65f), new Vector2(-200f, -45f), new Vector2(200f, 45f));

            // Bottom-right Weapon / Speedometer stats
            var br = UIBuilderHelper.CreatePanel(safeRoot, "BottomRight", new Color(0.06f, 0.09f, 0.14f, 0.72f),
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-280f, 14f), new Vector2(-14f, 96f));
            _bottomRightStats = UIBuilderHelper.CreateText(br, "Info", "", 16, TextAnchor.MiddleRight,
                Color.white, Vector2.zero, Vector2.one, new Vector2(10f, 6f), new Vector2(-10f, -6f));

            // Keep background buttons out of keyboard navigation when a modal is active.
            foreach (var button in safeRoot.GetComponentsInChildren<Button>())
                button.navigation = new Navigation { mode = Navigation.Mode.None };
            BuildTouchControls(safeRoot);
            BuildFullMapPanel(safeRoot);
            BuildPausePanel(safeRoot);
            BuildResultsPanel(safeRoot);
        }

        private void BuildTouchControls(Transform root)
        {
            var touchGo = new GameObject("MobileTouchRoot");
            touchGo.transform.SetParent(root, false);
            var rt = touchGo.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            _touchRoot = touchGo;

            // Right drag-look zone (behind buttons)
            var lookPad = UIBuilderHelper.CreatePanel(rt, "LookPad", new Color(1f, 1f, 1f, 0.01f),
                new Vector2(0.35f, 0.15f), new Vector2(1f, 0.85f), Vector2.zero, Vector2.zero);
            var prefs=GameManager.Instance.CurrentSave.settings;
            if (prefs.leftHandedTouch)
                lookPad.SetAnchorAndOffset(new Vector2(0,.15f),new Vector2(.65f,.85f),Vector2.zero,Vector2.zero);
            lookPad.gameObject.AddComponent<TouchLookPad>();

            // On-Foot Touch Group
            var footGo = new GameObject("FootTouch");
            footGo.transform.SetParent(rt, false);
            var fRt = footGo.AddComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero; fRt.anchorMax = Vector2.one; fRt.offsetMin = Vector2.zero; fRt.offsetMax = Vector2.zero;
            _touchFootGroup = footGo;

            var joyBg = UIBuilderHelper.CreatePanel(fRt, "JoystickBG", new Color(1f, 1f, 1f, 0.18f),
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(30f, 30f), new Vector2(160f, 160f));
            if (prefs.leftHandedTouch)
                joyBg.SetAnchorAndOffset(Vector2.right,Vector2.right,new Vector2(-160,30),new Vector2(-30,160));
            joyBg.localScale=Vector3.one*Mathf.Clamp(prefs.touchControlScale,.8f,1.03f);
            joyBg.GetComponent<Image>().color=new Color(.15f,.31f,.42f,prefs.touchOpacity*.53f);
            var joyHandle = UIBuilderHelper.CreatePanel(joyBg, "Handle", new Color(0.2f, 0.85f, 1f, 0.65f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-24f, -24f), new Vector2(24f, 24f));
            var vj = joyBg.gameObject.AddComponent<VirtualJoystick>();
            vj.Configure(joyHandle, 52f);
            vj.OnValueChanged += v => InputManager.Instance?.SetTouchMove(v);

            CreateHoldTouchButton(fRt, "FIRE", new Vector2(1f, 0f), new Vector2(-140f, 110f), new Vector2(-40f, 180f),
                new Color(0.85f, 0.25f, 0.25f, 0.72f), pressed => InputManager.Instance?.SetTouchFire(pressed));
            CreateHoldTouchButton(fRt, "AIM", new Vector2(1f, 0f), new Vector2(-245f, 110f), new Vector2(-155f, 170f),
                new Color(0.25f, 0.55f, 0.85f, 0.72f), pressed => InputManager.Instance?.SetTouchAim(pressed));
            CreateHoldTouchButton(fRt, "JUMP", new Vector2(1f, 0f), new Vector2(-140f, 28f), new Vector2(-40f, 96f),
                new Color(0.25f, 0.75f, 0.45f, 0.72f), pressed => { if (pressed) InputManager.Instance?.TriggerTouchJump(); });
            CreateHoldTouchButton(fRt, "RELOAD", new Vector2(1f, 0f), new Vector2(-245f, 28f), new Vector2(-155f, 96f),
                new Color(0.45f, 0.45f, 0.55f, 0.72f), pressed => { if (pressed) InputManager.Instance?.TriggerTouchReload(); });
            CreateHoldTouchButton(fRt, "USE", new Vector2(1f, 0f), new Vector2(-140f, 195f), new Vector2(-40f, 248f),
                new Color(0.85f, 0.65f, 0.20f, 0.78f), pressed => { if (pressed) InputManager.Instance?.TriggerTouchInteract(); });

            CreateHoldTouchButton(fRt, "SPRINT", Vector2.zero, new Vector2(38f, 174f), new Vector2(148f, 232f),
                new Color(0.18f, 0.48f, 0.72f, 0.8f), p => InputManager.Instance?.SetTouchSprint(p));
            CreateHoldTouchButton(fRt, "CROUCH", new Vector2(1f, 0f), new Vector2(-245f, 185f), new Vector2(-155f, 245f),
                new Color(0.23f, 0.46f, 0.5f, 0.8f), p => InputManager.Instance?.SetTouchCrouch(p));
            if (_vehInteraction == null) fRt.Find("Touch_USE").gameObject.SetActive(false);

            // Vehicle Touch Group
            var vehGo = new GameObject("VehicleTouch");
            vehGo.transform.SetParent(rt, false);
            var vRt = vehGo.AddComponent<RectTransform>();
            vRt.anchorMin = Vector2.zero; vRt.anchorMax = Vector2.one; vRt.offsetMin = Vector2.zero; vRt.offsetMax = Vector2.zero;
            _touchVehicleGroup = vehGo;

            CreateHoldTouchButton(vRt, "LEFT", new Vector2(0f, 0f), new Vector2(24f, 28f), new Vector2(114f, 108f),
                new Color(0.2f, 0.5f, 0.8f, 0.72f), p => _tLeft = p);
            CreateHoldTouchButton(vRt, "RIGHT", new Vector2(0f, 0f), new Vector2(128f, 28f), new Vector2(218f, 108f),
                new Color(0.2f, 0.5f, 0.8f, 0.72f), p => _tRight = p);
            CreateHoldTouchButton(vRt, "GAS", new Vector2(1f, 0f), new Vector2(-120f, 28f), new Vector2(-24f, 128f),
                new Color(0.18f, 0.72f, 0.35f, 0.75f), p => _tGas = p);
            CreateHoldTouchButton(vRt, "BRAKE", new Vector2(1f, 0f), new Vector2(-228f, 28f), new Vector2(-132f, 108f),
                new Color(0.82f, 0.24f, 0.24f, 0.75f), p => _tBrake = p);
            CreateHoldTouchButton(vRt, "BOOST", new Vector2(1f, 0f), new Vector2(-120f, 140f), new Vector2(-24f, 200f),
                new Color(0.92f, 0.68f, 0.15f, 0.78f), p => _tBoost = p);
            CreateHoldTouchButton(vRt, "DRIFT", new Vector2(1f, 0f), new Vector2(-228f, 120f), new Vector2(-132f, 180f),
                new Color(0.42f, 0.42f, 0.55f, 0.72f), p => _tHandbrake = p);
            CreateHoldTouchButton(vRt, "VIEW", Vector2.zero, new Vector2(24f, 122f), new Vector2(114f, 178f),
                new Color(0.22f, 0.42f, 0.61f, 0.78f), p => { if (p) InputManager.Instance?.TriggerTouchCamera(); });
            CreateHoldTouchButton(vRt, "RESET", Vector2.zero, new Vector2(128f, 122f), new Vector2(218f, 178f),
                new Color(0.64f, 0.37f, 0.21f, 0.78f), p => { if (p) InputManager.Instance?.TriggerTouchReset(); });
            if (_vehInteraction != null)
                CreateHoldTouchButton(vRt, "EXIT", new Vector2(1f, 0f), new Vector2(-120f, 210f), new Vector2(-24f, 260f),
                new Color(0.75f, 0.45f, 0.18f, 0.78f), p => { if (p) InputManager.Instance?.TriggerTouchInteract(); });

            void Accessory(string id,float x,float y,System.Action<bool> press)
            {
                var side=x<0 ? Vector2.right : Vector2.zero;
                CreateHoldTouchButton(vRt,id,side,new Vector2(x,y),new Vector2(x+90,y+54),
                    new Color(.15f,.59f,.63f),press);
            }
            Accessory("HORN",24,192,p=>{ if (p) InputManager.Instance?.TriggerHorn(); });
            Accessory("LIGHT",128,192,p=>{ if (p) InputManager.Instance?.TriggerLights(); });
            Accessory("FIX",-225,210,p=>InputManager.Instance?.SetRepair(p));
            _fix=vRt.Find("Touch_FIX").gameObject;
            _use=fRt.Find("Touch_USE").gameObject;
            _touchEnabled = Application.isMobilePlatform;
            UpdateShortcutLabels();
            InputManager.Instance?.SetOverlayState(_touchEnabled, false);
            _touchRoot.SetActive(_touchEnabled);
        }

        private void UpdateShortcutLabels()
        {
            var status = (RectTransform)_bottomRightStats.transform.parent;
            if (_touchEnabled)
                status.SetAnchorAndOffset(new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(-134,12),new Vector2(134,94));
            else
                status.SetAnchorAndOffset(Vector2.right,Vector2.right,new Vector2(-280,14),new Vector2(-14,96));
            _bottomRightStats.alignment = _touchEnabled ? TextAnchor.MiddleCenter : TextAnchor.MiddleRight;
            _pauseButton.GetComponentInChildren<Text>().text = _touchEnabled ? "Pause" : "Pause [Esc]";
            if (_mapButton != null)
                _mapButton.GetComponentInChildren<Text>().text = _touchEnabled ? "Map" : "Map [M]";
        }

        private static void CreateHoldTouchButton(Transform parent, string label, Vector2 anchor, Vector2 offsetMin, Vector2 offsetMax, Color col, System.Action<bool> onState)
        {
            var settings=GameManager.Instance.CurrentSave.settings;
            if (settings.leftHandedTouch)
            {
                // Mirror the clusters, keeping left steering left of right steering.
                anchor.x=1-anchor.x;
                if (label=="LEFT" || label=="RIGHT")
                {
                    float shift=label=="LEFT"?104:-104;
                    offsetMin.x+=shift;
                    offsetMax.x+=shift;
                }
                (offsetMin.x,offsetMax.x)=(-offsetMax.x,-offsetMin.x);
            }
            var panel=UIBuilderHelper.CreatePanel(parent,"Touch_"+label,col,anchor,anchor,offsetMin,offsetMax);
            panel.localScale=Vector3.one*Mathf.Clamp(settings.touchControlScale,.8f,1.03f);
            panel.gameObject.AddComponent<HoldPad>().Configure(col,settings.touchOpacity,onState);
            string glyph=label switch
            {
                "LEFT" or "RIGHT" or "GAS" or "BRAKE" or "LIGHT" or "FIX" or "VIEW" or "BOOST" => label,
                "USE" => "Vehicle", "EXIT" => "BtnExit", "HORN" => "Master",
                "JUMP" => "Jump", "AIM" or "FIRE" => "Combat", _ => null
            };
            bool large=label=="LEFT" || label=="RIGHT" || label=="GAS" || label=="BRAKE";
            if (glyph!=null)
            {
                Sign.Add(panel,glyph,panel.sizeDelta.x*.5f);
                var icon=(RectTransform)panel.Find("Icon");
                if (large) icon.localScale=Vector3.one*1.68f;
                else icon.anchoredPosition+=Vector2.up*9;
            }
            if (!large)
                UIBuilderHelper.CreateText(panel,"Txt",label,14,TextAnchor.MiddleCenter,Color.white,
                    Vector2.zero,Vector2.one,Vector2.zero,glyph==null?Vector2.zero:new Vector2(0,-26));
        }

        private void BuildFullMapPanel(Transform root)
        {
            var p = UIBuilderHelper.CreateFullStretchPanel(root, "FullMapPanel", new Color(0.04f, 0.07f, 0.12f, 0.94f));
            var box = UIBuilderHelper.CreatePanel(p, "Inner", new Color(0.09f, 0.14f, 0.20f, 1f),
                new Vector2(0.1f, 0.1f), new Vector2(0.9f, 0.9f), Vector2.zero, Vector2.zero);
            UIBuilderHelper.AddVerticalLayout(box, 10f, 18);

            UIBuilderHelper.CreateText(box, "Title", "HORIZON VALLEY  /  WAYPOINTS", 22, TextAnchor.MiddleCenter,
                new Color(0.3f, 0.85f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero)
                .gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

            UIBuilderHelper.CreateText(box, "Districts",
                "NW: Urban District (City Circuit, Plaza)   |   NE: Industrial District (Combat Arena, Dockyard)\n" +
                "SW: Countryside (Rural Roads, Bridges)   |   SE: Rocky Desert (Stunt Ramps, Off-Road Rally)\n" +
                "CENTER: Recreational Hub (Safe Spawn, Garage, Shooting Range, Proving Grounds)",
                15, TextAnchor.MiddleCenter, Color.white, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero)
                .gameObject.AddComponent<LayoutElement>().preferredHeight = 76f;

            UIBuilderHelper.CreateButton(box, "WpUrban", "Set Waypoint: Urban District (-120, 110)", new Color(0.2f, 0.42f, 0.65f), () => { _minimap?.SetWaypoint(new Vector3(-120f, 0f, 110f)); ToggleFullMap(); });
            UIBuilderHelper.CreateButton(box, "WpInd", "Set Waypoint: Industrial Arena (120, 110)", new Color(0.55f, 0.28f, 0.24f), () => { _minimap?.SetWaypoint(new Vector3(120f, 0f, 110f)); ToggleFullMap(); });
            UIBuilderHelper.CreateButton(box, "WpDesert", "Set Waypoint: Rocky Desert Rally (120, -110)", new Color(0.58f, 0.42f, 0.16f), () => { _minimap?.SetWaypoint(new Vector3(120f, 0f, -110f)); ToggleFullMap(); });
            UIBuilderHelper.CreateButton(box, "WpRural", "Set Waypoint: Countryside (-130, -120)", new Color(0.18f, 0.46f, 0.36f), () => { _minimap?.SetWaypoint(new Vector3(-130f, 0f, -120f)); ToggleFullMap(); });
            UIBuilderHelper.CreateButton(box, "WpHub", "Set Waypoint: Recreational Hub (0, 0)", new Color(0.18f, 0.52f, 0.36f), () => { _minimap?.SetWaypoint(Vector3.zero); ToggleFullMap(); });
            UIBuilderHelper.CreateButton(box, "CloseMap", "Close Map (M)", new Color(0.28f, 0.32f, 0.38f), ToggleFullMap);

            p.gameObject.SetActive(false);
            _fullMapPanel = p.gameObject;
        }

        private void BuildPausePanel(Transform root)
        {
            var p = UIBuilderHelper.CreateFullStretchPanel(root, "PausePanel", new Color(0f, 0f, 0f, 0.72f));
            var box = UIBuilderHelper.CreatePanel(p, "Box", new Color(0.10f, 0.14f, 0.20f, 0.98f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-218f, -249f), new Vector2(218f, 249f));
            UIBuilderHelper.AddVerticalLayout(box, 10f, 18);

            UIBuilderHelper.CreateText(box, "Title", "PAUSED", 26, TextAnchor.MiddleCenter, Color.white, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero)
                .gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;

            UIBuilderHelper.CreateButton(box, "Resume", "Resume", new Color(0.16f, 0.58f, 0.36f), TogglePause);
            UIBuilderHelper.CreateButton(box, "Restart", "Restart Activity", new Color(0.22f, 0.42f, 0.68f), OnRestartClicked);
            UIBuilderHelper.CreateButton(box, "FreeRoam", "Return to Free Roam", new Color(0.22f, 0.42f, 0.68f), () =>
            {
                GameManager.Instance?.ResumeGame();
                GameManager.Instance?.EnterFreeRoam();
            });
            UIBuilderHelper.CreateButton(box, "CyclePreset", "Cycle Quality (Low / Med / High)", new Color(0.32f, 0.36f, 0.48f), () =>
            {
                var s = GameManager.Instance?.CurrentSave?.settings;
                if (s != null)
                {
                    var next = (QualityPresetLevel)(((int)s.qualityPreset + 1) % 3);
                    s.ApplyPresetDefaults(next);
                    GameManager.Instance.GraphicsAndAudio.ApplySettings(s);
                    GameManager.Instance.SaveNow();
                }
            });
            if (!Application.isMobilePlatform)
            {
                UIBuilderHelper.CreateButton(box, "ToggleTouch", "Toggle Mobile Touch Overlay", new Color(0.28f, 0.36f, 0.48f), () =>
                {
                    _touchEnabled = !_touchEnabled;
                    UpdateShortcutLabels();
                    InputManager.Instance?.SetOverlayState(_touchEnabled, false);
                    ClearTouch();
                });
            }
            if (_vehInteraction != null && GameManager.Instance.ActiveMode==GameMode.FreeRoam)
            {
                _lesson=new FirstDrive(root,box,_vehInteraction);
                root.Find("DrivingLesson").SetSiblingIndex(p.GetSiblingIndex()-1);
            }
            UIBuilderHelper.CreateButton(box, "SaveExit", "Save & Return to Main Menu", new Color(0.52f, 0.24f, 0.24f), () =>
            {
                GameManager.Instance?.SaveNow();
                GameManager.Instance?.ResumeGame();
                GameManager.Instance?.EnterMainMenu();
            });

            p.gameObject.SetActive(false);
            _pausePanel = p.gameObject;
        }

        private void BuildResultsPanel(Transform root)
        {
            var p = UIBuilderHelper.CreateFullStretchPanel(root, "ResultsPanel", new Color(0f, 0f, 0f, 0.78f));
            var box = UIBuilderHelper.CreatePanel(p, "Box", new Color(0.10f, 0.14f, 0.22f, 0.98f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-230f, -180f), new Vector2(230f, 180f));
            UIBuilderHelper.AddVerticalLayout(box, 12f, 20);

            _resultsTitle = UIBuilderHelper.CreateText(box, "Title", "ACTIVITY COMPLETE", 24, TextAnchor.MiddleCenter,
                new Color(0.95f, 0.84f, 0.28f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            _resultsTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

            _resultsBody = UIBuilderHelper.CreateText(box, "Body", "", 17, TextAnchor.MiddleCenter,
                Color.white, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            _resultsBody.gameObject.AddComponent<LayoutElement>().preferredHeight = 110f;

            UIBuilderHelper.CreateButton(box, "Retry", "Retry", new Color(0.18f, 0.56f, 0.34f), OnRestartClicked);
            UIBuilderHelper.CreateButton(box, "FreeRoam", "Return to Free Roam", new Color(0.22f, 0.42f, 0.68f), () => GameManager.Instance?.EnterFreeRoam());
            UIBuilderHelper.CreateButton(box, "MainMenu", "Main Menu", new Color(0.28f, 0.32f, 0.40f), () => GameManager.Instance?.EnterMainMenu());

            p.gameObject.SetActive(false);
            _resultsPanel = p.gameObject;
        }

        private void Update()
        {
            var input = InputManager.Instance;
            if (input != null)
            {
                if (input.PausePressed)
                {
                    if (_fullMapPanel.activeSelf) ToggleFullMap();
                    else TogglePause();
                }
                if (input.MapTogglePressed && GameManager.Instance?.State == GameState.Playing) ToggleFullMap();

                if (_touchRoot != null && _touchRoot.activeSelf)
                {
                    bool inVehicle = input.CurrentMap == InputActionMapMode.Vehicle;
                    var car=_vehInteraction ? _vehInteraction.CurrentVehicle : _raceManager?.PlayerVehicle;
                    _fix.SetActive(inVehicle && car && car.Condition<100);
                    _use.SetActive(!inVehicle && _vehInteraction && _vehInteraction.NearbyVehicle);
                    if (_touchVehicleGroup.activeSelf && !inVehicle)
                        _tGas = _tBrake = _tLeft = _tRight = _tHandbrake = _tBoost = false;
                    if (_touchFootGroup != null) _touchFootGroup.SetActive(!inVehicle);
                    if (_touchVehicleGroup != null) _touchVehicleGroup.SetActive(inVehicle);
                    if (inVehicle)
                    {
                        float steer = (_tRight ? 1f : 0f) - (_tLeft ? 1f : 0f);
                        input.SetTouchVehicleControls(_tGas ? 1f : 0f, _tBrake ? 1f : 0f, steer, _tHandbrake, _tBoost);
                    }
                }
            }

            _fpsFrames++;
            _fpsTimer += Time.unscaledDeltaTime;
            if (_fpsTimer >= 0.5f)
            {
                int fps = Mathf.RoundToInt(_fpsFrames / _fpsTimer);
                _fpsDisplay = $"FPS: {fps} | {(GameManager.Instance?.CurrentSave?.settings?.qualityPreset.ToString() ?? "Low")}";
                _fpsFrames = 0;
                _fpsTimer = 0f;
            }
            if (_fpsText != null) _fpsText.text = _fpsDisplay;

            RefreshHudText();
        }

        private void DrivingStatus(VehicleController car,bool canExit)
        {
            if (!car) { _bottomRightStats.text=""; return; }
            string condition=car.Disabled ? "STALL" : $"Car {Mathf.CeilToInt(car.Condition)}%";
            string lights=car.LightsOn ? "  /  Lights" : "";
            string data=$"{car.CurrentSpeedKmh:F0} KM/H   /   {condition}\nBoost {car.BoostEnergy:P0}{lights}";
            string hint=canExit ? "[E] Exit   [V] Cam   [R] Reset" : "[V] Cam   [R] Reset";
            if (car.Condition<100)
            {
                string key=_touchEnabled?"FIX":"F";
                hint=car.RepairProgress>0 ? $"Repairing   {car.RepairProgress:P0}" :
                    car.CurrentSpeedKmh>3 ? "Stop to repair" : $"Hold {key} to repair";
            }
            _bottomRightStats.text=_touchEnabled && car.Condition>=100 ? data : data+"\n"+hint;
        }

        private void RefreshHudText()
        {
            _lesson?.Tick(_touchEnabled);
            if (_patrol && _wanted)
            {
                string alert=_patrol.Notice ?? "";
                if (_patrol.Level>0)
                {
                    string state=_patrol.Searching ? $"SEARCH   {Mathf.CeilToInt(_patrol.Remaining)}s" :
                        _patrol.Detain>0 ? $"ARREST   {_patrol.Detain:P0}" : "PURSUIT";
                    alert=$"WANTED   {_patrol.Level} / 3     {state}";
                }
                _wanted.text=alert;
            }
            var save = GameManager.Instance?.CurrentSave;
            string hpLine = _playerCombat != null
                ? $"HP: {Mathf.CeilToInt(_playerCombat.Health.CurrentHealth)}  |  Shield: {Mathf.CeilToInt(_playerCombat.Health.CurrentShield)}"
                : "Vehicle Mode";
            string progLine = save != null ? $"Lvl {save.progression.level} | {save.progression.credits} CR" : "";
            if (save != null && _wallet != save.progression.credits)
            {
                _lastGain = save.progression.credits - _wallet;
                _wallet = save.progression.credits;
                _gainUntil = Time.time + 3f;
            }
            if (_lastGain > 0 && Time.time < _gainUntil) progLine += $"    +{_lastGain} CR";
            _topLeftStatus.text = $"{hpLine}\n{progLine}";

            if (_raceManager != null)
            {
                var pr = _raceManager.Tracker?.GetRacer("player");
                int pos = _raceManager.Tracker != null ? _raceManager.Tracker.GetRacerPosition("player") : 1;
                int lap = pr != null ? pr.CurrentLap : 1;
                string time = _raceManager.Challenge == null
                    ? $"{_raceManager.RaceElapsedSeconds:F1}s" : $"{_raceManager.SecondsLeft:F1}s left";
                int next = Mathf.Min((pr?.NextCheckpointIndex ?? 0) + 1, _raceManager.Tracker.CheckpointCount);
                string distance = _minimap.Objective != null ? $"{_minimap.Distance:F0} m" : "";
                _objectiveText.text = $"Position {pos}   Lap {lap}/{_raceManager.Tracker.TotalLaps}   {time}\n" +
                    $"Gate {next}/{_raceManager.Tracker.CheckpointCount}   {distance}";
                _countdownBanner.text = _raceManager.WrongDirectionAlert ? "WRONG WAY!" : _raceManager.CountdownText;
            }
            else if (_combatManager != null)
            {
                string goal = _combatManager.ActiveMode == CombatModeType.Survival
                    ? $"Wave {_combatManager.CurrentWave}/{_combatManager.MaxWaves}   {_combatManager.AliveBotsCount} left"
                    : $"Score {_combatManager.Score}/{_combatManager.TargetGoal}";
                string title = _combatManager.Challenge?.Definition.title ?? _combatManager.ActiveMode.ToString();
                _objectiveText.text = $"{title}\n{goal}   {_combatManager.TimeRemaining:F0}s";
                _countdownBanner.text = "";
            }
            else if (MissionManager.Instance?.ActiveMission != null && MissionManager.Instance.ActiveMission.Status == MissionStatus.Active)
            {
                var m = MissionManager.Instance.ActiveMission;
                string timer = m.Definition.timeLimitSeconds > 0f ? $" | {Mathf.Max(0f, m.Definition.timeLimitSeconds - m.ElapsedSeconds):F0}s" : "";
                string instruction = m.Definition.title;
                if (MissionManager.Instance.NeedsVehicle) instruction = "Enter the marked vehicle";
                else if (m.Definition.id == MissionManager.DeliveryId)
                    instruction = m.CurrentCount == 0 ? "Collect cargo at Industrial Yard" : "Deliver cargo to Urban Hub";
                else if (m.Definition.id == MissionManager.ParkingId) instruction = "Stop in the center of each bay";
                else if (m.Definition.id == MissionManager.RampsId) instruction = "Take ramps north at 26+ km/h";
                else if (m.Definition.id == MissionManager.RelayId)
                    instruction = m.CurrentCount switch
                    {
                        0 => "Drive to Industrial Yard",
                        1 => $"Clear drones   {MissionManager.Instance.TargetsRemaining} left",
                        2 => "Recover the core on foot",
                        _ => "Return to the hub"
                    };
                string distance = _minimap.Objective != null ? $"   {_minimap.Distance:F0} m" : "";
                _objectiveText.text = $"{instruction}\n{m.CurrentCount}/{m.Definition.targetCount}{timer}{distance}";
                _countdownBanner.text = "";
            }
            else
            {
                var last = MissionManager.Instance != null ? MissionManager.Instance.ActiveMission : null;
                _objectiveText.text = NearbyChallenge() ??
                    (last?.Status == MissionStatus.Failed ? "Time expired. Pause to restart." :
                    last?.Status == MissionStatus.Completed ? $"{last.Definition.title} complete!\nProgress saved" :
                    "Free Roam — Drive, Explore, or Visit Beacons");
                _countdownBanner.text = "";
            }

            if (_vehInteraction != null && _vehInteraction.IsInVehicle && _vehInteraction.CurrentVehicle != null)
            {
                var v = _vehInteraction.CurrentVehicle;
                _crosshair.SetActive(false);
                DrivingStatus(v,true);
                _contextCenterText.text = "";
            }
            else if (_raceManager != null)
            {
                _crosshair.SetActive(false);
                var playerVeh = _raceManager.PlayerVehicle;
                float kmh = playerVeh != null ? playerVeh.CurrentSpeedKmh : 0f;
                var racer = _raceManager.Tracker?.GetRacer("player");
                _contextCenterText.text = playerVeh && racer != null && _raceManager.IsRaceRunning
                    ? RacePrompt(playerVeh.transform, kmh, racer) : "";
                DrivingStatus(playerVeh,false);
            }
            else
            {
                _crosshair.SetActive(true);
                if (_playerCombat != null && _playerCombat.ActiveWeapon != null)
                {
                    var w = _playerCombat.ActiveWeapon;
                    string ammo = w.IsReloading ? $"RELOADING ({w.ReloadRemaining:F1}s)" : $"{w.AmmoInClip} / {w.Stats.magazineSize}";
                    if(!w.IsReloading && w.AmmoInClip<=w.Stats.magazineSize/5)
                        ammo += _touchEnabled ? "   Tap Reload" : "   Reload [R]";
                    _bottomRightStats.text = _touchEnabled ? $"{w.Stats.displayName}\nAmmo {ammo}" : $"{w.Stats.displayName}\nAmmo: {ammo}\n[1/2/3] Switch | [R] Reload";
                }
                _contextCenterText.text = (_vehInteraction != null && _vehInteraction.NearbyVehicle != null)
                    ? $"{(_touchEnabled ? "Tap Use" : "Press E")} to drive {_vehInteraction.NearbyVehicle.Spec.displayName}"
                    : "";
            }
        }

        private string RacePrompt(Transform car, float kmh, RacerProgress racer)
        {
            var gates = _raceManager.ActiveTrack.checkpoints;
            var target = gates[racer.NextCheckpointIndex].transform.position;
            var delta = Vector3.ProjectOnPlane(target - car.position, Vector3.up);
            float angle = Vector3.SignedAngle(car.forward, delta, Vector3.up);
            if (Mathf.Abs(angle) > 114f) return "Turn around";
            if (Mathf.Abs(angle) >= 16f) return angle < 0f ? "<   Left" : "Right   >";

            // While aligned, give roughly 1.5 seconds of notice for the bend beyond the gate.
            float range = Mathf.Clamp(kmh / 3.6f * 1.5f, 15f, 42f);
            if (delta.sqrMagnitude > range * range) return "";
            int? following = _raceManager.Tracker.FollowingCheckpoint(racer);
            if (!following.HasValue) return "Finish ahead";
            var exit = gates[following.Value].transform.position - target;
            float bend = Vector3.SignedAngle(delta, exit, Vector3.up);
            if (Mathf.Abs(bend) < 24f) return "";
            return bend < 0f ? "Left after gate" : "Right after gate";
        }

        // The beacon starts a challenge on contact. Show its terms before the player crosses it.
        private string NearbyChallenge()
        {
            var missions = MissionManager.Instance;
            if (_beacons == null || missions == null || _walker == null) return null;
            if (Time.time < _nextPreview) return _preview;
            _nextPreview = Time.time + 0.1f;
            var car = _vehInteraction.CurrentVehicle;
            Vector3 origin = car != null ? car.transform.position : _walker.position;
            float nearestSq = car != null ? 28f * 28f : 12f * 12f;
            MissionBeacon closest = null;
            foreach (var beacon in _beacons)
            {
                if (beacon == null || !beacon.isActiveAndEnabled) continue;
                var delta = beacon.transform.position - origin;
                delta.y = 0f;
                float sq = delta.sqrMagnitude;
                if (sq >= nearestSq) continue;
                nearestSq = sq;
                closest = beacon;
            }
            _preview = null;
            var mission = closest != null ? missions.GetDefinition(closest.missionId) : null;
            if (mission == null) return null;
            var history = GameManager.Instance.CurrentSave?.progression?.completedMissions;
            bool replay = history != null && history.Contains(mission.id);
            float rate = replay ? MissionInstanceState.ReplayRate : 1f;
            string action = replay ? "replay" : "start";
            _preview = $"{mission.title}   {Mathf.CeilToInt(Mathf.Sqrt(nearestSq))} m\n" +
                $"Enter to {action}   {(int)(mission.rewardCredits * rate)} CR / {(int)(mission.rewardXp * rate)} XP";
            return _preview;
        }

        private void ClearTouch()
        {
            _tGas = _tBrake = _tLeft = _tRight = _tHandbrake = _tBoost = false;
            InputManager.Instance?.ClearTransientInputs();
        }

        private void HandleStateChanged(GameState newState)
        {
            if (newState != GameState.Playing) ClearTouch();
            _touchRoot.SetActive(_touchEnabled && newState == GameState.Playing);
            if (_pausePanel != null) _pausePanel.SetActive(newState == GameState.Paused);
            if (_resultsPanel != null)
            {
                bool showRes = newState == GameState.Results;
                _resultsPanel.SetActive(showRes);
                if (showRes) PopulateResults();
            }
            UIBuilderHelper.Focus(newState == GameState.Paused ? _pausePanel.transform :
                newState == GameState.Results ? _resultsPanel.transform : null);
            InputManager.Instance?.UpdateCursorLock();
        }

        private void PopulateResults()
        {
            if (_resultsBody == null) return;
            int balance = GameManager.Instance.CurrentSave.progression.credits;
            string receipt = $"+{balance-_startingCredits} CR    /    Balance {balance} CR";
            var mission = _raceManager != null ? _raceManager.Challenge : _combatManager?.Challenge;
            if (mission != null)
            {
                bool completed = mission.Status == MissionStatus.Completed;
                _resultsTitle.text = completed ? "CHALLENGE COMPLETE" : "CHALLENGE FAILED";
                string result = completed ? "Progress saved" :
                    mission.ElapsedSeconds >= mission.Definition.timeLimitSeconds ? "Time expired" : "Defeated";
                _resultsBody.text = $"{mission.Definition.title}\n{result}   {mission.ElapsedSeconds:F1}s\n" +
                    (completed ? receipt : "Retry for another attempt");
                return;
            }
            if (_raceManager != null)
            {
                _resultsBody.text =
                    $"Finished Position: #{_raceManager.LastPlayerPosition}\n" +
                    $"Total Time: {_raceManager.RaceElapsedSeconds:F2}s\n" +
                    (GameManager.Instance.SelectedRaceMode == RaceModeType.TimeTrial ? $"Medal: {_raceManager.LastMedal}\n" : "") +
                    receipt;
            }
            else if (_combatManager != null)
            {
                _resultsBody.text =
                    $"{(_combatManager.PlayerWon ? "VICTORY!" : "DEFEATED")}\n" +
                    $"Mode: {_combatManager.ActiveMode}\n" +
                    $"Score: {_combatManager.Score} | Wave: {_combatManager.CurrentWave}\n{receipt}";
            }
        }

        private void TogglePause()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            if (gm.State == GameState.Paused) gm.ResumeGame();
            else if (gm.State == GameState.Playing) gm.PauseGame();
        }

        private void ToggleFullMap()
        {
            if (_fullMapPanel == null || _raceManager != null || _combatManager != null) return;
            bool next = !_fullMapPanel.activeSelf;
            _fullMapPanel.SetActive(next);
            ClearTouch();
            _touchRoot.SetActive(!next && _touchEnabled);
            if (next) Time.timeScale = 0f;
            else Time.timeScale = GameManager.Instance?.State == GameState.Paused ? 0f : 1f;
            InputManager.Instance?.SetOverlayState(_touchEnabled, next);
            UIBuilderHelper.Focus(next ? _fullMapPanel.transform : null);
        }

        private void OnRestartClicked()
        {
            if (_raceManager != null) _raceManager.RestartRace();
            else if (_combatManager != null) _combatManager.RestartCombat();
            else
            {
                MissionManager.Instance?.RetryActiveMission();
                GameManager.Instance?.ResumeGame();
            }
        }
    }

    internal static class RectTransformExtensions
    {
        public static void SetAnchorAndOffset(this RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            if (rt == null) return;
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
        }
    }
}
