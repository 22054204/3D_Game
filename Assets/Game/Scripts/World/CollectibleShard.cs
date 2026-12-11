using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Missions;
using UnityEngine;

namespace ProjectFreedom.World
{
    public class CollectibleShard : MonoBehaviour
    {
        public string shardId;
        private bool _collected;

        private void Update()
        {
            transform.Rotate(0f, 75f * Time.deltaTime, 0f, Space.World);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;
            if (!other.CompareTag("Player") && other.GetComponentInParent<ProjectFreedom.Vehicles.VehicleController>() == null) return;

            _collected = true;
            gameObject.SetActive(false);

            var gm = GameManager.Instance;
            if (gm != null && gm.CurrentSave != null)
            {
                gm.CurrentSave.progression.collectiblesFound++;
                ProgressionCalculator.GrantEventReward(
                    gm.CurrentSave.progression,
                    $"shard_{shardId}",
                    new RewardGrant(60, 40));
                gm.NotifyProgressionChanged();
                gm.GraphicsAndAudio.PlaySfx("checkpoint");
            }

            if (MissionManager.Instance != null && MissionManager.Instance.ActiveMission != null
                && MissionManager.Instance.ActiveMission.Definition.id == "mis_12_hidden_beacons")
            {
                MissionManager.Instance.AdvanceActiveObjective(1);
            }
        }
    }
}
