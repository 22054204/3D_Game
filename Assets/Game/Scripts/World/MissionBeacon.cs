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
}
