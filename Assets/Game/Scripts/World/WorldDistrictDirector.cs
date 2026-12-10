using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Missions;
using UnityEngine;

namespace ProjectFreedom.World
{
    public class MissionBeacon : MonoBehaviour
    {
        public string missionId;
        public string label;
        public string categoryHint;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player") && other.GetComponentInParent<ProjectFreedom.Vehicles.VehicleController>() == null) return;
            var gm = GameManager.Instance;
            if (missionId == "mis_02_city_circuit") { gm?.EnterRacing(RaceModeType.Circuit, 0, gm.SelectedDifficulty); return; }
            if (missionId == "mis_03_highway_sprint") { gm?.EnterRacing(RaceModeType.Sprint, 1, gm.SelectedDifficulty); return; }
            if (missionId == "mis_04_offroad_rally") { gm?.EnterRacing(RaceModeType.OffRoad, 2, gm.SelectedDifficulty); return; }
            if (missionId == "mis_10_combat_arena") { gm?.EnterCombat(CombatModeType.ArenaChallenge, gm.SelectedDifficulty); return; }
            if (missionId == "mis_11_robot_survival") { gm?.EnterCombat(CombatModeType.Survival, gm.SelectedDifficulty); return; }

            if (MissionManager.Instance == null) return;
            if (MissionManager.Instance.ActiveMission == null || MissionManager.Instance.ActiveMission.Status != MissionStatus.Active)
            {
                MissionManager.Instance.StartMission(missionId);
            }
        }
    }

    public class CollectibleShard : MonoBehaviour
    {
        public string shardId;
        private bool _collected;

        private void Update()
        {
            transform.Rotate(0f, 75f * Time.deltaTime, 0f, Space.World);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;
            if (!other.CompareTag("Player") && other.GetComponentInParent<ProjectFreedom.Vehicles.VehicleController>() == null) return;

            _collected = true;
            gameObject.SetActive(false);

            var gm = GameManager.Instance;
            if (gm != null && gm.CurrentSave != null)
            {
                gm.CurrentSave.progression.collectiblesFound++;
                ProgressionCalculator.GrantEventReward(
                    gm.CurrentSave.progression,
                    $"shard_{shardId}",
                    new RewardGrant(60, 40));
                gm.NotifyProgressionChanged();
                gm.GraphicsAndAudio.PlaySfx("checkpoint");
            }

            if (MissionManager.Instance != null && MissionManager.Instance.ActiveMission != null
                && MissionManager.Instance.ActiveMission.Definition.id == "mis_12_hidden_beacons")
            {
                MissionManager.Instance.AdvanceActiveObjective(1);
            }
        }
    }

    public class ObjectiveGate : MonoBehaviour
    {
        public string targetMissionId;
        private bool _triggered;

        private void OnTriggerEnter(Collider other)
        {
            if (_triggered) return;
            if (MissionManager.Instance == null || MissionManager.Instance.ActiveMission == null) return;
            if (MissionManager.Instance.ActiveMission.Status != MissionStatus.Active) return;
            if (!string.IsNullOrEmpty(targetMissionId) && MissionManager.Instance.ActiveMission.Definition.id != targetMissionId) return;

            bool isPlayer = other.CompareTag("Player") || (other.GetComponentInParent<ProjectFreedom.Vehicles.VehicleController>()?.IsPlayerDriven ?? false);
            if (!isPlayer) return;

            _triggered = true;
            MissionManager.Instance.AdvanceActiveObjective(1);
            gameObject.SetActive(false);
        }
    }

    public class WorldDistrictDirector : MonoBehaviour
    {
        [SerializeField] private Transform safePlayerSpawn;
        [SerializeField] private ProjectFreedom.Player.PlayerController player;
        [SerializeField] private ProjectFreedom.CameraSystem.CameraController camController;

        private void Start()
        {
            if (player == null) player = FindFirstObjectByType<ProjectFreedom.Player.PlayerController>();
            if (camController == null) camController = FindFirstObjectByType<ProjectFreedom.CameraSystem.CameraController>();

            if (player != null && safePlayerSpawn != null)
            {
                player.SetSafeSpawn(safePlayerSpawn.position);
            }
            if (camController != null && player != null)
            {
                camController.SetTarget(player.transform, false);
            }
            if (ProjectFreedom.Input.InputManager.Instance != null)
            {
                ProjectFreedom.Input.InputManager.Instance.SetActionMap(ProjectFreedom.Input.InputActionMapMode.OnFoot);
            }
        }
    }
}
