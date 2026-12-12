using ProjectFreedom.Domain;
using ProjectFreedom.Missions;
using UnityEngine;

namespace ProjectFreedom.World
{
    public class ObjectiveGate : MonoBehaviour
    {
        public string targetMissionId;
        private MissionInstanceState _usedIn;
        private Renderer _renderer;
        private Collider _collider;

        private void Awake()
        {
            _renderer = GetComponent<Renderer>();
            _collider = GetComponent<Collider>();
        }

        private void Update()
        {
            SetVisible(IsAvailable(MissionManager.Instance?.ActiveMission));
        }

        private bool IsAvailable(MissionInstanceState active)
        {
            return active != null && active != _usedIn && active.Status == MissionStatus.Active
                && (string.IsNullOrEmpty(targetMissionId) || active.Definition.id == targetMissionId);
        }

        private void SetVisible(bool shouldShow)
        {
            if (_renderer != null && _renderer.enabled != shouldShow) _renderer.enabled = shouldShow;
            if (_collider != null && _collider.enabled != shouldShow) _collider.enabled = shouldShow;
        }

        private void OnTriggerEnter(Collider other)
        {
            var active = MissionManager.Instance?.ActiveMission;
            if (!IsAvailable(active)) return;

            bool driving = other.GetComponentInParent<ProjectFreedom.Vehicles.VehicleController>()?.IsPlayerDriven ?? false;
            if (!driving && !other.CompareTag("Player")) return;
            if (!driving && (active.Definition.category == MissionCategory.DrivingChallenge ||
                             active.Definition.id == "mis_01_drive_tutorial")) return;
            if (driving && active.Definition.id == "mis_13_obstacle_course") return;

            _usedIn = active;
            SetVisible(false);
            MissionManager.Instance.AdvanceActiveObjective(1);
        }
    }
}
