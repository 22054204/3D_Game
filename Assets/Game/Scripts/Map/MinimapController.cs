using ProjectFreedom.Combat;
using ProjectFreedom.Missions;
using ProjectFreedom.Player;
using ProjectFreedom.Racing;
using ProjectFreedom.UI;
using ProjectFreedom.Vehicles;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectFreedom.Map
{
    /// <summary>
    /// Lightweight icon-overlay minimap and full-map widget that avoids expensive extra render cameras
    /// on integrated GPUs (Intel Iris Xe) and mobile devices.
    /// </summary>
    public class MinimapController : MonoBehaviour
    {
        [SerializeField] private float worldHalfExtent = 250f;
        [SerializeField] private RectTransform minimapContainer;
        [SerializeField] private RectTransform playerArrow;
        [SerializeField] private RectTransform waypointMarker;
        [SerializeField] private Text districtText;

        private Transform _trackedTransform;
        private PlayerController _player;
        private VehicleInteraction _interaction;
        private RaceManager _race;
        private CombatArenaManager _arena;
        public string LocationLabel => districtText != null ? districtText.text : string.Empty;
        private RectTransform _goal;
        public Transform Objective { get; private set; }
        public float Distance { get; private set; }
        private Vector3 _customWaypoint;
        private bool _hasWaypoint;

        public void Configure(RectTransform container, RectTransform arrow, RectTransform waypoint, Text districtLabel)
        {
            minimapContainer = container;
            playerArrow = arrow;
            waypointMarker = waypoint;
            districtText = districtLabel;
        }

        private System.Collections.IEnumerator Start()
        {
            _player = FindFirstObjectByType<PlayerController>();
            _interaction = FindFirstObjectByType<VehicleInteraction>();
            _race = FindFirstObjectByType<RaceManager>();
            _arena = FindFirstObjectByType<CombatArenaManager>();
            if (_arena != null) worldHalfExtent = 48f;
            if (minimapContainer == null) yield break;
            yield return null; // Wait for the generated track and canvas layout.
            if (_race != null && _race.ActiveTrack != null)
            {
                worldHalfExtent = 170f;
                var gates = _race.ActiveTrack.checkpoints;
                int segments = _race.ActiveTrack.defaultMode == Domain.RaceModeType.Sprint ? gates.Length - 1 : gates.Length;
                for (int i = 0; i < segments; i++)
                    Road(gates[i].transform.position, gates[(i + 1) % gates.Length].transform.position);
            }
            else if (MissionManager.Instance != null)
            {
                var xs = World.ValleyRoads.Columns;
                var zs = World.ValleyRoads.Rows;
                foreach (int x in xs) Road(new Vector3(x,0,zs[0]), new Vector3(x,0,zs[zs.Length-1]));
                foreach (int z in zs) Road(new Vector3(xs[0],0,z), new Vector3(xs[xs.Length-1],0,z));
                Road(new Vector3(-244,0,0),new Vector3(-244,0,108));
                Road(new Vector3(-244,0,0),new Vector3(-207,0,0));
                Road(new Vector3(-244,0,108),new Vector3(-207,0,108));
                Icon("West channel",WorldToMinimapNormalized(new Vector3(-228,0,36)),new Vector2(4,92),new Color(.14f,.62f,.82f));
                District(-130, 120, new Color(0.22f, 0.43f, 0.64f, 0.6f));
                District(130, 120, new Color(0.65f, 0.33f, 0.21f, 0.6f));
                District(-130, -120, new Color(0.24f, 0.55f, 0.39f, 0.6f));
                District(130, -120, new Color(0.69f, 0.51f, 0.25f, 0.6f));
            }
            _goal = Icon("Objective", Vector2.one * 0.5f, new Vector2(9, 9), new Color(1f, 0.38f, 0.12f));
            _goal.localRotation = Quaternion.Euler(0, 0, 45);
            _goal.gameObject.SetActive(false);
            playerArrow.sizeDelta = new Vector2(5f, 11f);
        }

        private RectTransform Icon(string label, Vector2 center, Vector2 size, Color color)
        {
            var rt = UIBuilderHelper.CreatePanel(minimapContainer, label, color, center, center, -size / 2f, size / 2f);
            rt.GetComponent<Image>().raycastTarget = false;
            rt.SetAsFirstSibling();
            return rt;
        }

        private void District(float x, float z, Color color)
            => Icon("District area", WorldToMinimapNormalized(new Vector3(x, 0f, z)), Vector2.one * 43f, color);

        private void Road(Vector3 from, Vector3 to)
        {
            Vector2 a = WorldToMinimapNormalized(from);
            Vector2 b = WorldToMinimapNormalized(to);
            Vector2 delta = Vector2.Scale(b - a, minimapContainer.rect.size);
            var rt = Icon("Route", (a + b) / 2f, new Vector2(delta.magnitude + 1f, 3f), new Color(0.58f, 0.66f, 0.72f, 0.8f));
            rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
        }

        private void LateUpdate()
        {
            if (_race != null && _race.PlayerVehicle != null)
            {
                _trackedTransform = _race.PlayerVehicle.transform;
                var racer = _race.Tracker.GetRacer("player");
                Objective = _race.IsRaceFinished ? null : _race.ActiveTrack.checkpoints[racer.NextCheckpointIndex].transform;
            }
            else
            {
                if (_interaction != null && _interaction.CurrentVehicle != null)
                    _trackedTransform = _interaction.CurrentVehicle.transform;
                else if (_player != null) _trackedTransform = _player.transform;
                Objective = MissionManager.Instance != null ? MissionManager.Instance.Objective : null;
            }
            if (_trackedTransform == null || minimapContainer == null || _goal == null) return;
            if (_goal.gameObject.activeSelf != (Objective != null)) _goal.gameObject.SetActive(Objective != null);
            if (Objective != null)
            {
                _goal.anchorMin = _goal.anchorMax = WorldToMinimapNormalized(Objective.position);
                Distance = Vector3.Distance(_trackedTransform.position, Objective.position);
            }

            Vector3 pos = _trackedTransform.position;
            if (playerArrow != null)
            {
                Vector2 norm = WorldToMinimapNormalized(pos);
                Vector2 size = minimapContainer.rect.size;
                playerArrow.anchoredPosition = new Vector2((norm.x - 0.5f) * size.x, (norm.y - 0.5f) * size.y);
                playerArrow.localRotation = Quaternion.Euler(0f, 0f, -_trackedTransform.eulerAngles.y);
            }

            if (waypointMarker != null)
            {
                waypointMarker.gameObject.SetActive(_hasWaypoint);
                if (_hasWaypoint)
                {
                    Vector2 norm = WorldToMinimapNormalized(_customWaypoint);
                    Vector2 size = minimapContainer.rect.size;
                    waypointMarker.anchoredPosition = new Vector2((norm.x - 0.5f) * size.x, (norm.y - 0.5f) * size.y);
                }
            }

            if (districtText != null)
            {
                districtText.text = _race != null ? _race.ActiveTrack.trackName :
                    _arena != null ? "Industrial Arena" : ResolveDistrictName(pos);
            }
        }

        public Vector2 WorldToMinimapNormalized(Vector3 worldPos)
        {
            float nx = Mathf.Clamp01((worldPos.x + worldHalfExtent) / (worldHalfExtent * 2f));
            float ny = Mathf.Clamp01((worldPos.z + worldHalfExtent) / (worldHalfExtent * 2f));
            return new Vector2(nx, ny);
        }

        public void SetWaypoint(Vector3 worldPos)
        {
            _customWaypoint = worldPos;
            _hasWaypoint = true;
        }

        public void ClearWaypoint() => _hasWaypoint = false;

        public static string ResolveDistrictName(Vector3 pos)
        {
            if (pos.x < -60f && pos.z > 40f) return "Urban District";
            if (pos.x > 60f && pos.z > 40f) return "Industrial District";
            if (pos.x < -60f && pos.z < -40f) return "Countryside";
            if (pos.x > 60f && pos.z < -40f) return "Rocky Desert";
            return "Recreational Hub";
        }
    }
}
