using ProjectFreedom.World;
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
        private Vector3 _customWaypoint;
        private bool _hasWaypoint;

        public void Configure(RectTransform container, RectTransform arrow, RectTransform waypoint, Text districtLabel)
        {
            minimapContainer = container;
            playerArrow = arrow;
            waypointMarker = waypoint;
            districtText = districtLabel;
        }

        private void Update()
        {
            if (_trackedTransform == null)
            {
                var cam = UnityEngine.Camera.main;
                if (cam != null) _trackedTransform = cam.transform;
                var player = FindFirstObjectByType<ProjectFreedom.Player.PlayerController>();
                if (player != null && player.gameObject.activeInHierarchy) _trackedTransform = player.transform;
                else
                {
                    var veh = FindFirstObjectByType<ProjectFreedom.Vehicles.VehicleInteraction>();
                    if (veh != null && veh.CurrentVehicle != null) _trackedTransform = veh.CurrentVehicle.transform;
                }
            }

            if (_trackedTransform == null || minimapContainer == null) return;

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
                districtText.text = ResolveDistrictName(pos);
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
