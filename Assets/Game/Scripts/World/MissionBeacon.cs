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
            if (!other.CompareTag("Player") && !(other.GetComponentInParent<ProjectFreedom.Vehicles.VehicleController>()?.IsPlayerDriven ?? false)) return;
            var gm = GameManager.Instance;
            if (gm == null || gm.State != GameState.Playing || MissionManager.Instance == null) return;
            if (MissionManager.Instance.ActiveMission?.Status == MissionStatus.Active) return;
            gm.EnterChallenge(missionId);
        }
    }
}
