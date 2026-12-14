using ProjectFreedom.Domain;
using ProjectFreedom.Vehicles;
using UnityEngine;

namespace ProjectFreedom.AI
{
    public class RacingAIController : MonoBehaviour
    {
        private VehicleController _vehicle;
        private Transform[] _waypoints;
        private DifficultyLevel _difficulty;
        private AiPersonality _personality;
        private RacerProgress _progress;
        private RaceProgressTracker _tracker;
        private int _lastGate = -1;
        private float _closest;
        private Vector3 _approach;
        private float _lane;
        private int _recoveries;
        private float _stuckTimer;
        private float _speedFactor;
        private float _reactionLerp;

        public void Initialize(VehicleController vehicle, Transform[] waypoints, DifficultyLevel difficulty, AiPersonality personality, RaceProgressTracker tracker, RacerProgress progress)
        {
            _vehicle = vehicle;
            _waypoints = waypoints;
            _difficulty = difficulty;
            _personality = personality;
            _tracker = tracker;
            _progress = progress;
            _lane = Mathf.Clamp(Vector3.Dot(transform.position - waypoints[0].position, transform.right), -3, 3);

            _speedFactor = difficulty switch
            {
                DifficultyLevel.Easy => 0.72f,
                DifficultyLevel.Hard => 0.98f,
                _ => 0.86f
            };
            if (personality == AiPersonality.Speedster) _speedFactor = Mathf.Min(1.02f, _speedFactor + 0.06f);
            else if (personality == AiPersonality.Beginner) _speedFactor = Mathf.Max(0.65f, _speedFactor - 0.08f);

            _reactionLerp = difficulty switch
            {
                DifficultyLevel.Easy => 4.5f,
                DifficultyLevel.Hard => 12f,
                _ => 8f
            };
        }

        private void FixedUpdate()
        {
            if (_vehicle == null || _waypoints == null || _waypoints.Length == 0) return;
            if (_progress.Finished)
            {
                // Clear the finish arch so later arrivals can still pass.
                float gap = (transform.position - _waypoints[_waypoints.Length - 1].position).sqrMagnitude;
                _vehicle.SteerInput = 0f;
                _vehicle.ThrottleInput = gap < 144f ? 0.45f : 0f;
                _vehicle.HandbrakeInput = gap >= 144f;
                _vehicle.BrakeReverseInput = 0f;
                _vehicle.BoostInput = false;
                return;
            }
            if (!_vehicle.CanDrive)
            {
                _vehicle.ThrottleInput = 0f;
                _vehicle.BrakeReverseInput = 0f;
                return;
            }

            // Only an accepted trigger can advance the AI. Near misses must be retried.
            int index = _progress.NextCheckpointIndex;
            Vector3 targetPos = _waypoints[index].position;
            if (_lastGate != _progress.ValidatedCheckpointsTotal)
            {
                _lastGate = _progress.ValidatedCheckpointsTotal;
                _closest = float.MaxValue;
                _recoveries = 0;
                _approach = _lastGate == 0 ? transform.forward :
                    (targetPos - _waypoints[(index + _waypoints.Length - 1) % _waypoints.Length].position).normalized;
            }
            Vector3 lateral = Vector3.Cross(Vector3.up, _approach);
            float lane = _lastGate == 0 ? _lane : (_lane < 1 ? -1.5f : 1.5f);
            Vector3 toTarget = Vector3.ProjectOnPlane(targetPos + lateral * lane - transform.position, Vector3.up);
            float distance = toTarget.magnitude;
            if (distance < _closest - 0.75f)
            {
                _closest = distance;
                _stuckTimer = 0f;
            }
            else _stuckTimer += Time.fixedDeltaTime;
            if (_stuckTimer > 3f)
            {
                // Realign on the incoming segment. Never advance the checkpoint tracker here.
                var body = _vehicle.GetComponent<Rigidbody>();
                var rotation = Quaternion.LookRotation(_approach);
                for (int slot = 0; slot < 4; slot++)
                {
                    float offset = ((slot + _recoveries) % 4 - 1.5f) * 3.2f;
                    Vector3 recovery = targetPos - _approach * 11f + lateral * offset;
                    recovery.y = 0.45f;
                    if (Physics.CheckBox(recovery + Vector3.up * 0.75f, new Vector3(1.1f, 0.7f, 2.4f),
                        rotation, ~0, QueryTriggerInteraction.Ignore)) continue;
                    body.position = recovery;
                    body.rotation = rotation;
                    body.linearVelocity = body.angularVelocity = Vector3.zero;
                    _lane = offset;
                    _vehicle.SteerInput = 0f;
                    _recoveries++;
                    break;
                }
                _closest = float.MaxValue;
                _stuckTimer = 0f;
                return;
            }
            float angle = Vector3.SignedAngle(transform.forward, toTarget, Vector3.up);
            float desiredSteer = Mathf.Clamp(angle / 28f, -1f, 1f);
            int? following = _tracker.FollowingCheckpoint(_progress);
            float bend = following.HasValue
                ? Vector3.Angle(toTarget, _waypoints[following.Value].position - targetPos)
                : 0f;
            float approach = 1f - Mathf.InverseLerp(8f, 43f, distance);
            float upcomingBend = Mathf.InverseLerp(5f, 68f, bend) * approach;

            // Simple obstacle avoidance whiskers
            if (_lastGate != 0 && Physics.Raycast(transform.position + Vector3.up * 0.6f, transform.forward, out RaycastHit fwdHit, 7.5f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (!fwdHit.transform.IsChildOf(transform))
                {
                    float side = Vector3.Dot(transform.right, fwdHit.transform.position - transform.position) >= 0f ? -0.85f : 0.85f;
                    desiredSteer = Mathf.Clamp(desiredSteer + side, -1f, 1f);
                }
            }

            _vehicle.SteerInput = Mathf.Lerp(_vehicle.SteerInput, desiredSteer, _reactionLerp * Time.fixedDeltaTime);

            float cornerSharpness = Mathf.Max(Mathf.Clamp01(Mathf.Abs(angle) / 65f), upcomingBend);
            float targetMaxSpeed = Mathf.Lerp(_vehicle.Spec.maxSpeedKmh * _speedFactor, 29f, cornerSharpness);

            if (_vehicle.CurrentSpeedKmh > targetMaxSpeed)
            {
                _vehicle.ThrottleInput = 0f;
                _vehicle.BrakeReverseInput = 0.45f;
            }
            else
            {
                _vehicle.ThrottleInput = 1f;
                _vehicle.BrakeReverseInput = 0f;
            }

            _vehicle.HandbrakeInput = false;
            _vehicle.BoostInput = _difficulty == DifficultyLevel.Hard && cornerSharpness < 0.2f;
        }
    }
}
