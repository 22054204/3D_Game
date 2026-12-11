using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using UnityEngine;

namespace ProjectFreedom.World
{
    public class WorldDistrictDirector : MonoBehaviour
    {
        [SerializeField] private Transform safePlayerSpawn;
        [SerializeField] private ProjectFreedom.Player.PlayerController player;
        [SerializeField] private ProjectFreedom.CameraSystem.CameraController camController;

        private void Start()
        {
            if (GameManager.Instance != null && GameManager.Instance.State == GameState.Bootstrap)
            {
                GameManager.Instance.SetState(GameState.Playing);
            }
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
