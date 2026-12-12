using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Missions;
using ProjectFreedom.Vehicles;
using UnityEngine;

namespace ProjectFreedom.World
{
    public class CollectibleShard : MonoBehaviour
    {
        public string shardId;
        private string RewardKey => $"shard_{shardId}";
        private bool _rewardClaimed;
        private MissionInstanceState _collectedIn;
        private Renderer _renderer;
        private Collider _collider;

        private void Start()
        {
            _renderer = GetComponent<Renderer>();
            _collider = GetComponent<Collider>();
            _rewardClaimed = GameManager.Instance?.CurrentSave?.progression.claimedRewardEvents.Contains(RewardKey) ?? false;
            SetVisible(IsAvailable(ShardMission()));
        }

        private static MissionInstanceState ShardMission()
        {
            var active = MissionManager.Instance?.ActiveMission;
            return active?.Status == MissionStatus.Active && active.Definition.id == "mis_12_hidden_beacons"
                ? active : null;
        }

        private bool IsAvailable(MissionInstanceState attempt)
        {
            // Free-roam rewards are permanent. Each challenge attempt needs all six pickups.
            return attempt == null ? !_rewardClaimed : attempt != _collectedIn;
        }

        private void SetVisible(bool visible)
        {
            if (_renderer.enabled != visible) _renderer.enabled = visible;
            if (_collider.enabled != visible) _collider.enabled = visible;
        }

        private void Update()
        {
            bool visible = IsAvailable(ShardMission());
            SetVisible(visible);
            if (visible) transform.Rotate(0f, 75f * Time.deltaTime, 0f, Space.World);
        }

        private void OnTriggerEnter(Collider other)
        {
            var attempt = ShardMission();
            if (!IsAvailable(attempt)) return;
            if (!other.CompareTag("Player") && !(other.GetComponentInParent<VehicleController>()?.IsPlayerDriven ?? false)) return;

            _collectedIn = attempt;
            _rewardClaimed = true;
            SetVisible(false);

            var gm = GameManager.Instance;
            var progression = gm?.CurrentSave?.progression;
            if (ProgressionCalculator.GrantEventReward(progression, RewardKey, new RewardGrant(60, 40)))
            {
                progression.collectiblesFound++;
                gm.NotifyProgressionChanged();
            }

            if (attempt != null) MissionManager.Instance.AdvanceActiveObjective();
            else gm?.GraphicsAndAudio.PlaySfx("checkpoint");
        }
    }
}
