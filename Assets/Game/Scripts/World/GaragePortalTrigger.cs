using ProjectFreedom.Core;
using UnityEngine;

namespace ProjectFreedom.World
{
    public class GaragePortalTrigger : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player") && other.GetComponentInParent<ProjectFreedom.Vehicles.VehicleController>() == null) return;
            GameManager.Instance?.EnterGarage();
        }
    }
}
