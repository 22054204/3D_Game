using ProjectFreedom.CameraSystem;
using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Input;
using ProjectFreedom.Player;
using UnityEngine;

namespace ProjectFreedom.Vehicles
{
    public class VehicleInteraction : MonoBehaviour
    {
        [SerializeField] private float enterRadius = 3.8f;
        [SerializeField] private PlayerController player;
        [SerializeField] private CameraController cameraController;

        private VehicleController[] _parked;
        public VehicleController CurrentVehicle { get; private set; }
        public VehicleController NearbyVehicle { get; private set; }
        public bool IsInVehicle => CurrentVehicle != null;

        private void Awake()
        {
            if (player == null) player = FindFirstObjectByType<PlayerController>();
            if (cameraController == null) cameraController = FindFirstObjectByType<CameraController>();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;
            var input = InputManager.Instance;
            if (input == null) return;

            if (CurrentVehicle == null)
            {
                NearbyVehicle = FindNearestVehicle(enterRadius);
                if (NearbyVehicle != null && input.InteractPressed)
                {
                    EnterVehicle(NearbyVehicle);
                }
            }
            else if (input.InteractPressed)
            {
                ExitVehicle();
            }
        }

        public VehicleController FindNearestVehicle(float radius = float.PositiveInfinity)
        {
            if (player == null) return null;
            // OpenWorld has a fixed set of parked vehicles for the lifetime of the scene.
            _parked ??= FindObjectsByType<VehicleController>(FindObjectsSortMode.None);
            VehicleController best = null;
            float bestDist = radius * radius;
            Vector3 pPos = player.transform.position;

            for (int i = 0; i < _parked.Length; i++)
            {
                var v = _parked[i];
                if (v == null || !v.isActiveAndEnabled || v.IsAiControlled) continue;
                float d2 = (v.transform.position - pPos).sqrMagnitude;
                if (d2 < bestDist)
                {
                    bestDist = d2;
                    best = v;
                }
            }
            return best;
        }

        public void EnterVehicle(VehicleController vehicle)
        {
            if (vehicle == null || player == null) return;
            CurrentVehicle = vehicle;
            NearbyVehicle = null;

            if (GameManager.Instance != null && GameManager.Instance.CurrentSave != null)
            {
                int tier = ProgressionCalculator.GetUpgradeTier(GameManager.Instance.CurrentSave.progression, vehicle.VehicleId);
                vehicle.LoadSpec(vehicle.VehicleId, tier);
                var col = GameCatalog.GetColorById(GameManager.Instance.CurrentSave.selectedVehicleColorId);
                vehicle.ApplyPaintColor(new Color(col.r, col.g, col.b));
            }

            player.ControlsEnabled = false;
            player.gameObject.SetActive(false);
            vehicle.SetPlayerDriven(true);

            if (InputManager.Instance != null) InputManager.Instance.SetActionMap(InputActionMapMode.Vehicle);
            if (cameraController != null) cameraController.SetTarget(vehicle.transform, isVehicle: true);
        }

        public void ExitVehicle()
        {
            if (CurrentVehicle == null || player == null) return;

            CurrentVehicle.TryFindSafeExitPoint(out Vector3 exitPoint);
            CurrentVehicle.SetPlayerDriven(false);
            CurrentVehicle = null;

            player.gameObject.SetActive(true);
            player.ControlsEnabled = true;
            player.TeleportTo(exitPoint);

            if (InputManager.Instance != null) InputManager.Instance.SetActionMap(InputActionMapMode.OnFoot);
            if (cameraController != null) cameraController.SetTarget(player.transform, isVehicle: false);
        }
    }
}
