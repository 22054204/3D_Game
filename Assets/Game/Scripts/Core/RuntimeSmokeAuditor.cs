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

            yield return WaitForScene("MainMenu", 8f);
            yield return new WaitForSeconds(0.8f);
            yield return MeasureAndCapture(sb, "MainMenu", 45);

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
            yield return DriveTutorial();
            sb.AppendLine($"TrainingGates={MissionManager.Instance.ActiveMission.CurrentCount}");
            yield return MeasureAndCapture(sb, "OpenWorld", 45);

            // 2. RacingArena (AI + Countdown + Circuit)
            GameManager.Instance.EnterChallenge("mis_02_city_circuit");
            yield return WaitForScene("RacingArena", 10f);
            yield return new WaitForSeconds(4.2f);
            sb.AppendLine($"Circuit={GameManager.Instance.ArenaMission?.Definition.id} Status={GameManager.Instance.ArenaMission?.Status}");
            yield return MeasureAndCapture(sb, "RacingArena", 45);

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
            yield return MeasureAndCapture(sb, "CombatArena", 45);

            // 4. Garage
            GameManager.Instance.EnterGarage();
            yield return WaitForScene("Garage", 10f);
            yield return new WaitForSeconds(0.6f);
            yield return MeasureAndCapture(sb, "Garage", 30);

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
            File.WriteAllText(Path.Combine(_outDir, "smoke_metrics.txt"), sb.ToString());
            Debug.Log("[RuntimeSmokeAuditor] Completed all-scene audit cleanly.");
            Application.Quit();
        }

        public static IEnumerator DriveTutorial()
        {
            var interaction = FindFirstObjectByType<VehicleInteraction>();
            var car = interaction?.FindNearestVehicle();
            var mission = MissionManager.Instance?.ActiveMission;
            if (car == null || mission?.Definition.id != "mis_01_drive_tutorial") yield break;
            var input = InputManager.Instance;
            var gates = FindObjectsByType<ObjectiveGate>(FindObjectsSortMode.None);
            interaction.EnterVehicle(car);
            float end = Time.time + 9f;
            while (Time.time < end && mission.CurrentCount < 2)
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
            float t = 0f;
            while (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != sceneName && t < timeout)
            {
                t += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        private IEnumerator MeasureAndCapture(StringBuilder sb, string label, int frames)
        {
            float elapsed = 0f;
            float maxDt = 0f;
            for (int i = 0; i < frames; i++)
            {
                yield return null;
                float dt = Time.unscaledDeltaTime;
                elapsed += dt;
                if (dt > maxDt) maxDt = dt;
            }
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
