using ProjectFreedom.Domain;
using ProjectFreedom.Missions;
using UnityEngine;

namespace ProjectFreedom.World
{
    public class ObjectiveGate : MonoBehaviour
    {
        public string targetMissionId;
        private bool _triggered;
        private Renderer _renderer;
        private Collider _collider;

        private void Awake()
        {
            _renderer = GetComponent<Renderer>();
            _collider = GetComponent<Collider>();
        }

        private void Update()
        {
            if (_triggered) return;
            var active = MissionManager.Instance?.ActiveMission;
            bool shouldShow = active != null
                && active.Status == MissionStatus.Active
                && (string.IsNullOrEmpty(targetMissionId) || active.Definition.id == targetMissionId);

            if (_renderer != null && _renderer.enabled != shouldShow) _renderer.enabled = shouldShow;
            if (_collider != null && _collider.enabled != shouldShow) _collider.enabled = shouldShow;
        }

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
}
