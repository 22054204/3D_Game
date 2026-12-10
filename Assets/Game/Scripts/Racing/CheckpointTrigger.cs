using ProjectFreedom.Vehicles;
using UnityEngine;

namespace ProjectFreedom.Racing
{
    [RequireComponent(typeof(Collider))]
    public class CheckpointTrigger : MonoBehaviour
    {
        public int checkpointIndex;
        private RaceManager _raceManager;

        public void Bind(RaceManager manager, int index)
        {
            _raceManager = manager;
            checkpointIndex = index;
            var col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_raceManager == null) return;
            var vehicle = other.GetComponentInParent<VehicleController>();
            if (vehicle != null)
            {
                _raceManager.HandleCheckpointEntered(vehicle, checkpointIndex);
            }
        }
    }
}
