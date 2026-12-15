using System;
using System.Collections;
using System.IO;
using System.Text;
using ProjectFreedom.Combat;
using ProjectFreedom.Domain;
using ProjectFreedom.Input;
using ProjectFreedom.Missions;
using ProjectFreedom.World;
using ProjectFreedom.Vehicles;
using UnityEngine;
using UnityEngine.Profiling;

namespace ProjectFreedom.Core
{
    /// <summary>
    /// Optional command-line smoke & benchmark runner activated ONLY when -pf-smoke-audit &lt;dir&gt; is passed.
    /// Captures real screenshots and measures genuine runtime FPS/memory across all game scenes.
    /// </summary>
    public class RuntimeSmokeAuditor : MonoBehaviour
    {
        private string _outDir;
        private readonly StringBuilder _loads = new StringBuilder();
        private readonly float[] _audio = new float[1024];

        private void Snapshot(string name)
        {
            ScreenCapture.CaptureScreenshot(Path.Combine(_outDir,name+".png"));
        }

        private IEnumerator StreetAudit(StringBuilder sb)
        {
            var gm=GameManager.Instance;
            gm.PauseGame();
            yield return null;
            GameObject.Find("ToggleTouch").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            gm.ResumeGame();
            var walker=FindFirstObjectByType<Player.PlayerController>();
            walker.TeleportTo(new Vector3(21,.35f,1));
            walker.transform.rotation=Quaternion.identity;
            FindFirstObjectByType<CameraSystem.CameraController>().SetTarget(walker.transform,false);
            yield return new WaitForSeconds(1);
            Snapshot("Crests");
            yield return new WaitForSeconds(.4f);
            var link=FindFirstObjectByType<VehicleInteraction>();
            var car=link.FindNearestVehicle();
            link.EnterVehicle(car);
            var body=car.GetComponent<Rigidbody>();
            body.position=new Vector3(8.6f,.08f,25);
            body.rotation=Quaternion.identity;
            yield return new WaitForSeconds(.65f);
            if (!car.LightsOn) InputManager.Instance.TriggerLights();
            yield return new WaitForSeconds(.35f);
            Snapshot("TouchDrive");
            yield return new WaitForSeconds(.4f);
            body.linearVelocity=Vector3.forward*29;
            yield return new WaitForSeconds(.54f);
            Snapshot("StreetImpact");
            sb.AppendLine($"StreetCondition={car.Condition:F1} Lights={car.LightsOn}");
            yield return new WaitForSeconds(.8f);
            Snapshot("AfterImpact");
            yield return new WaitForSeconds(.3f);
            var police=FindFirstObjectByType<ValleyPatrol>();
            sb.AppendLine($"PatrolAlert={police.Level} Residents={FindObjectsByType<Visitor>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length} Traffic={FindObjectsByType<StreetCar>(FindObjectsSortMode.None).Length}");
            var climate=gm.CurrentSave.settings;
            int hour=climate.cityTime,weather=climate.cityWeather;
            void Stage(Vector3 p,Vector3 direction)
            {
                body.position=p;
                body.rotation=Quaternion.LookRotation(direction);
                body.angularVelocity=body.linearVelocity=Vector3.zero;
                FindFirstObjectByType<CameraSystem.CameraController>().SetTarget(car.transform,true);
            }
            climate.cityTime=3;
            climate.cityWeather=2;
            Stage(new Vector3(3,.08f,-23),Vector3.forward);
            yield return new WaitForSeconds(2.85f);
            yield return MeasureAndCapture(sb,"RainPatrol",90);
            Stage(new Vector3(-130,.08f,108),Vector3.left);
            yield return new WaitForSeconds(.85f);
            yield return MeasureAndCapture(sb,"NightCity",75);
            climate.cityWeather=1;
            climate.cityTime=1;
            Stage(new Vector3(-228,.08f,13),Vector3.forward);
            yield return new WaitForSeconds(2.75f);
            body.linearVelocity=Vector3.forward*18;
            yield return new WaitForSeconds(.36f);
            Snapshot("Shallows");
            sb.AppendLine($"Water={car.Wading} WeatherCleared={!ValleySky.Current.Raining}");
            yield return new WaitForSeconds(.48f);
            Stage(new Vector3(-244,.08f,108),Vector3.right);
            yield return new WaitForSeconds(.9f);
            yield return MeasureAndCapture(sb,"Bridge",60);
            var range=FindObjectsByType<TargetDummy>(FindObjectsSortMode.None);
            bool clear=range.Length==4;
            foreach (var stand in range)
                foreach (var fixture in stand.GetComponentsInChildren<Collider>())
                    clear &= fixture.bounds.max.x < -7;
            int bays=0;
            foreach (var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
                if (r.name=="West avenue lay-by") bays++;
            sb.AppendLine($"SouthboundClear={clear} ParkingBays={bays}");
            Stage(new Vector3(-143,.08f,-4),Vector3.left);
            yield return new WaitForSeconds(1.2f);
            Snapshot("WestAvenue");
            yield return new WaitForSeconds(.4f);
            climate.cityTime=hour;
            climate.cityWeather=weather;

        }

        private IEnumerator Travel(StringBuilder sb)
        {
            var person=FindFirstObjectByType<Player.PlayerController>();
            var camera=FindFirstObjectByType<CameraSystem.CameraController>();
            // Place the audit avatar at the start of four short walking routes, using normal follow logic.
            string[] names={"Urban","Industrial","Countryside","Desert"};
            Vector3[] start={new Vector3(-154,.4f,90),new Vector3(104,.4f,92),
                new Vector3(-157,.4f,-151),new Vector3(122,.4f,-116)};
            float[] heading={12,20,184,194};
            for(int i=0;i<names.Length;i++)
            {
                person.TeleportTo(start[i]);
                person.transform.rotation=Quaternion.Euler(0,heading[i],0);
                camera.SetTarget(person.transform,false);
                yield return new WaitForSeconds(.65f);
                InputManager.Instance.SetTouchMove(new Vector2(0,.57f));
                yield return MeasureAndCapture(sb,names[i],90);
                InputManager.Instance.SetTouchMove(Vector2.zero);
            }
        }

        private void FollowCourse(Racing.RaceManager race)
        {
            if(!race.IsRaceRunning) return;
            var car=race.PlayerVehicle;
            var driver=race.Tracker.GetRacer("player");
            var gates=race.ActiveTrack.checkpoints;
            Vector3 towards=gates[Mathf.Clamp(driver.NextCheckpointIndex,0,gates.Length-1)].transform.position-car.transform.position;
            towards.y=0;
            float angle=Vector3.SignedAngle(car.transform.forward,towards,Vector3.up);
            float speed=Mathf.Lerp(32,69,Mathf.InverseLerp(10,34,towards.magnitude));
            if(Mathf.Abs(angle)>25) speed=29;
            InputManager.Instance.SetTouchVehicleControls(car.CurrentSpeedKmh<speed?.74f:0,
                car.CurrentSpeedKmh>speed+4?.68f:0,Mathf.Clamp(angle/27,-1,1),false,false);
        }

        public void Begin(string outDir)
        {
            _outDir = outDir;
            Directory.CreateDirectory(_outDir);
            StartCoroutine(RunAuditRoutine());
        }

        private IEnumerator RunAuditRoutine()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"GPU: {SystemInfo.graphicsDeviceName} | API: {SystemInfo.graphicsDeviceType} | RAM_MB: {SystemInfo.systemMemorySize}");
            sb.AppendLine($"Resolution: {Screen.width}x{Screen.height} | Preset: {GameManager.Instance.CurrentSave.settings.qualityPreset}");

            var limit=Time.realtimeSinceStartup+15;
            int previous=0;
            while(Time.realtimeSinceStartup<limit)
            {
                var intro=FindFirstObjectByType<UI.SunsetIntro>();
                if(intro && intro.Percent!=previous)
                {
                    if(previous==0) Snapshot("Boot");
                    if(previous<50 && intro.Percent>=50) Snapshot("Loading");
                    previous=intro.Percent;
                    _loads.AppendLine($"Intro={previous}% time={Time.realtimeSinceStartup:F3}");
                    if(previous==100) { Snapshot("Ready"); break; }
                }
                yield return null;
            }
            yield return WaitForScene("MainMenu", 8f);
            yield return new WaitForSeconds(0.8f);
            yield return MeasureAndCapture(sb, "MainMenu", 45);

            GameManager.Instance.EnterFreeRoam();
            yield return WaitForScene("OpenWorld", 15f);
            yield return new WaitForSeconds(1f);
            yield return MeasureAndCapture(sb,"Hub",65);
            yield return Travel(sb);
            yield return StreetAudit(sb);
            // In-world challenges intentionally retain the current district. Start the
            // license check from the menu so the driver begins at the hub.
            GameManager.Instance.EnterMainMenu();
            yield return WaitForScene("MainMenu",15f);
            yield return null;

            // 1. OpenWorld + On-foot move + Vehicle drive
            GameManager.Instance.EnterFreeRoam("mis_01_drive_tutorial");
            yield return WaitForScene("OpenWorld", 10f);
            yield return new WaitForSeconds(0.5f);
            if (InputManager.Instance != null)
            {
                InputManager.Instance.SetTouchMove(new Vector2(0f, 1f));
                yield return new WaitForSeconds(1.0f);
                InputManager.Instance.SetTouchMove(Vector2.zero);
            }
            yield return DriveTutorial(4);
            sb.AppendLine($"TrainingGates={MissionManager.Instance.ActiveMission.CurrentCount}");
            sb.AppendLine($"Tutorial={MissionManager.Instance.ActiveMission.Status} Saved={GameManager.Instance.SaveService.LoadOrCreate().progression.completedMissions.Contains("mis_01_drive_tutorial")}");
            yield return MeasureAndCapture(sb, "OpenWorld", 45);

            // 2. RacingArena (AI + Countdown + Circuit)
            GameManager.Instance.EnterChallenge("mis_02_city_circuit");
            yield return WaitForScene("RacingArena", 10f);
            yield return new WaitForSeconds(4.2f);
            sb.AppendLine($"Circuit={GameManager.Instance.ArenaMission?.Definition.id} Status={GameManager.Instance.ArenaMission?.Status}");
            Snapshot("Grid");
            yield return new WaitForSeconds(.35f);
            var race=FindFirstObjectByType<Racing.RaceManager>();
            yield return MeasureAndCapture(sb, "RacingArena", 600,race);
            sb.AppendLine($"RacingGates={race.Tracker.GetRacer("player").ValidatedCheckpointsTotal}");

            // 3. CombatArena (Survival bots + Blaster)
            GameManager.Instance.EnterChallenge("mis_11_robot_survival");
            yield return WaitForScene("CombatArena", 10f);
            yield return new WaitForSeconds(0.8f);
            var actors = FindObjectsByType<CombatActor>(FindObjectsSortMode.None);
            foreach (var a in actors)
            {
                if (a.IsPlayer)
                {
                    a.TryFireAtDirection(a.transform.position + Vector3.up * 1.2f, a.transform.forward);
                    break;
                }
            }
            sb.AppendLine($"Survival={GameManager.Instance.ArenaMission?.Definition.id} Status={GameManager.Instance.ArenaMission?.Status}");
            Snapshot("Survival");
            yield return MeasureAndCapture(sb, "CombatArena", 360);

            // 4. Garage
            GameManager.Instance.EnterGarage();
            yield return WaitForScene("Garage", 10f);
            yield return new WaitForSeconds(0.6f);
            yield return MeasureAndCapture(sb, "Garage", 62);

            // Check the shop outside timed samples, in the isolated audit profile.
            int previews = 0;
            var preview = FindFirstObjectByType<VehicleController>();
            var next = GameObject.Find("NextVeh").GetComponent<UnityEngine.UI.Button>();
            foreach (var spec in GameCatalog.GetVehicles())
            {
                if (preview.VehicleId == spec.id) previews++;
                if (spec.trim==0 || spec.id=="veh_zenith")
                {
                    Snapshot("Garage-"+spec.id);
                    yield return new WaitForSeconds(.28f);
                }
                next.onClick.Invoke();
                yield return null;
            }
            for (int i=0;i<3;i++) next.onClick.Invoke();
            int before = GameManager.Instance.CurrentSave.progression.credits;
            GameObject.Find("BuyOrSelectVeh").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            yield return null;
            var receipt = GameManager.Instance.SaveService.LoadOrCreate();
            sb.AppendLine($"Shop={previews} Selected={receipt.selectedVehicleId} Spent={before-receipt.progression.credits}");
            GameManager.Instance.EnterFreeRoam();
            yield return WaitForScene("OpenWorld",15f);
            yield return new WaitForSeconds(.55f);
            var interaction=FindFirstObjectByType<VehicleInteraction>();
            var owned=interaction.FindNearestVehicle();
            sb.AppendLine($"Delivery={owned.VehicleId}");
            interaction.EnterVehicle(owned);
            var body=owned.GetComponent<Rigidbody>();
            body.position=new Vector3(-108,.12f,108);
            body.rotation=Quaternion.Euler(0,90,0);
            yield return new WaitForSeconds(.65f);
            Snapshot("GoldRoute");
            int wallet=GameManager.Instance.CurrentSave.progression.credits;
            InputManager.Instance.SetTouchVehicleControls(.55f,0,0,false,false);
            float end=Time.time+3f;
            while (Time.time<end && wallet==GameManager.Instance.CurrentSave.progression.credits) yield return null;
            InputManager.Instance.SetTouchVehicleControls(0,0,0,true,false);
            yield return new WaitForSeconds(.24f);
            sb.AppendLine($"RoadToken={GameManager.Instance.SaveService.LoadOrCreate().progression.credits-wallet}");
            Snapshot("GoldWallet");
            yield return new WaitForSeconds(.35f);

            // 5. Preset switching check + save
            foreach (var lvl in new[] { QualityPresetLevel.Low, QualityPresetLevel.Medium, QualityPresetLevel.High, QualityPresetLevel.Low })
            {
                GameManager.Instance.CurrentSave.settings.ApplyPresetDefaults(lvl);
                GameManager.Instance.GraphicsAndAudio.ApplySettings(GameManager.Instance.CurrentSave.settings);
                yield return null;
                sb.AppendLine($"PresetSwitch({lvl}) -> QualityLevel={QualitySettings.GetQualityLevel()}");
            }

            GameManager.Instance.SaveNow();
            sb.AppendLine($"SaveExists={GameManager.Instance.HasSavedProgress()}");
            File.WriteAllText(Path.Combine(_outDir, "smoke_metrics.txt"), sb.Append(_loads).ToString());
            Debug.Log("[RuntimeSmokeAuditor] Completed all-scene audit cleanly.");
            Application.Quit();
        }

        public static IEnumerator DriveTutorial(int goal=2)
        {
            var interaction = FindFirstObjectByType<VehicleInteraction>();
            var car = interaction?.FindNearestVehicle();
            var mission = MissionManager.Instance?.ActiveMission;
            if (car == null || mission?.Definition.id != "mis_01_drive_tutorial") yield break;
            var input = InputManager.Instance;
            var gates = FindObjectsByType<ObjectiveGate>(FindObjectsSortMode.None);
            interaction.EnterVehicle(car);
            float end = Time.time + (goal==2?9f:18f);
            while (Time.time < end && mission.CurrentCount < goal)
            {
                Vector3 direction = Vector3.zero;
                float closest = float.MaxValue;
                foreach (var gate in gates)
                {
                    if (!gate.IsAvailable(mission)) continue;
                    var delta = Vector3.ProjectOnPlane(gate.transform.position - car.transform.position, Vector3.up);
                    if (delta.sqrMagnitude >= closest) continue;
                    direction = delta;
                    closest = delta.sqrMagnitude;
                }
                if (closest == float.MaxValue) break;
                float angle = Vector3.SignedAngle(car.transform.forward, direction, Vector3.up);
                input.SetTouchVehicleControls(car.CurrentSpeedKmh < 36f ? 0.52f : 0f,
                    0f, Mathf.Clamp(angle / 30f, -1f, 1f), false, false);
                yield return null;
            }
            input.SetTouchVehicleControls(0f, 0f, 0f, true, false);
            yield return new WaitForSeconds(0.6f);
            input.SetTouchVehicleControls(0f, 0f, 0f, false, false);
        }

        private IEnumerator WaitForScene(string sceneName, float timeout)
        {
            float begin=Time.realtimeSinceStartup;
            float t = 0f;
            while ((GameManager.Instance.SceneLoader.IsLoading || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != sceneName) && t < timeout)
            {
                t += Time.unscaledDeltaTime;
                yield return null;
            }
            _loads.AppendLine($"Wait={sceneName} elapsedMs={(Time.realtimeSinceStartup-begin)*1000:F1}");
        }

        private IEnumerator MeasureAndCapture(StringBuilder sb, string label, int frames, Racing.RaceManager race=null)
        {
            float elapsed = 0f;
            float maxDt = 0f;
            var samples=new float[frames];
            float peak=0;
            for (int i = 0; i < frames; i++)
            {
                yield return null;
                if(race) FollowCourse(race);
                float dt = Time.unscaledDeltaTime;
                samples[i]=dt;
                if (i%6==0)
                {
                    AudioListener.GetOutputData(_audio,0);
                    foreach(var v in _audio) peak=Mathf.Max(peak,Mathf.Abs(v));
                }
                elapsed += dt;
                if (dt > maxDt) maxDt = dt;
            }
            Array.Sort(samples);

            var score=GameManager.Instance.GraphicsAndAudio;
            sb.AppendLine($"Window={label} frames={frames} seconds={elapsed:F2} p95Ms={1000*samples[(int)(frames*.95f)]:F2} audioPeak={peak:F5} title={score.MenuMusic.time:F2}/{score.MenuMusic.volume:F2} game={score.WorldMusic.time:F2}/{score.WorldMusic.volume:F2}");
            float avgFps = elapsed > 0f ? frames / elapsed : 0f;
            float avgMs = elapsed > 0f ? (elapsed / frames) * 1000f : 0f;
            float allocMb = Profiler.GetTotalAllocatedMemoryLong() / (1024f * 1024f);
            sb.AppendLine($"Scene={label} | AvgFPS={avgFps:F1} | AvgFrameMs={avgMs:F2} | WorstFrameMs={maxDt * 1000f:F2} | AllocatedMemMB={allocMb:F1}");

            ScreenCapture.CaptureScreenshot(Path.Combine(_outDir, $"{label}.png"));
            yield return null;
            yield return null;
        }
    }
}
