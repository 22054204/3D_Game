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

        private static Mesh _ring;

        // Keep the generated trigger volume, but leave the driver's view through it clear.
        private static Mesh CreateMarker()
        {
            const int segments = 32;
            var vertices = new Vector3[segments * 4];
            var faces = new int[segments * 12];
            for (int i = 0; i < segments; i++)
            {
                float a = i * 2f * Mathf.PI / segments;
                Vector3 radial = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                int start = i * 4;
                for (int band = 0; band < 2; band++)
                {
                    int v = start + band * 2;
                    float height = band == 0 ? -0.73f : 0.85f;
                    vertices[v] = radial * 0.5f + Vector3.up * height;
                    vertices[v + 1] = vertices[v] + Vector3.up * 0.1f;
                    int next = (v + 4) % vertices.Length;
                    int t = i * 12 + band * 6;
                    faces[t] = v;
                    faces[t + 1] = v + 1;
                    faces[t + 2] = next;
                    faces[t + 3] = next;
                    faces[t + 4] = v + 1;
                    faces[t + 5] = next + 1;
                }
            }
            var mesh = new Mesh { name = "Objective bands", vertices = vertices, triangles = faces };
            mesh.RecalculateNormals();
            return mesh;
        }

        private void Awake()
        {
            _renderer = GetComponent<Renderer>();
            _collider = GetComponent<Collider>();
            if (_ring == null) _ring = CreateMarker();
            if (TryGetComponent<MeshFilter>(out var filter)) filter.sharedMesh = _ring;
        }

        private void Update()
        {
            SetVisible(IsAvailable(MissionManager.Instance?.ActiveMission));
        }

        public bool IsAvailable(MissionInstanceState active)
        {
            return active != null && active != _usedIn && active.Status == MissionStatus.Active
                && (targetMissionId != MissionManager.RelayId || MissionManager.Instance.IsRelayGate(this))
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

            if (targetMissionId == MissionManager.RelayId)
            {
                if (active.CurrentCount == 0 && !driving) return;
                if (active.CurrentCount == 2 && driving) return;
            }

            _usedIn = active;
            SetVisible(false);
            MissionManager.Instance.AdvanceActiveObjective(1);
        }
    }
}
