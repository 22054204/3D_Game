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
        private int _currentWaypointIndex;
        private float _stuckTimer;
        private float _speedFactor;
        private float _reactionLerp;

        public void Initialize(VehicleController vehicle, Transform[] waypoints, DifficultyLevel difficulty, AiPersonality personality)
        {
            _vehicle = vehicle;
            _waypoints = waypoints;
            _difficulty = difficulty;
            _personality = personality;
            _currentWaypointIndex = 0;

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

        private void Update()
        {
            if (_vehicle == null || _waypoints == null || _waypoints.Length == 0) return;
            if (!_vehicle.CanDrive)
            {
                _vehicle.ThrottleInput = 0f;
                _vehicle.BrakeReverseInput = 0f;
                return;
            }

            Vector3 targetPos = _waypoints[_currentWaypointIndex].position;
            Vector3 toTarget = targetPos - transform.position;
            toTarget.y = 0f;

            if (toTarget.magnitude < 9.5f)
            {
                _currentWaypointIndex = (_currentWaypointIndex + 1) % _waypoints.Length;
                targetPos = _waypoints[_currentWaypointIndex].position;
                toTarget = targetPos - transform.position;
                toTarget.y = 0f;
            }

            Vector3 localDir = transform.InverseTransformDirection(toTarget.normalized);
            float desiredSteer = Mathf.Clamp(localDir.x * 2.1f, -1f, 1f);

            // Lookahead to next waypoint for corner-speed braking anticipation
            int nextIdx = (_currentWaypointIndex + 1) % _waypoints.Length;
            Vector3 nextSeg = (_waypoints[nextIdx].position - targetPos);
            nextSeg.y = 0f;
            float upcomingBend = (toTarget.sqrMagnitude > 1f && nextSeg.sqrMagnitude > 1f)
                ? 1f - Mathf.Clamp01(Vector3.Dot(toTarget.normalized, nextSeg.normalized))
                : 0f;

            // Simple obstacle avoidance whiskers
            if (Physics.Raycast(transform.position + Vector3.up * 0.6f, transform.forward, out RaycastHit fwdHit, 7.5f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (!fwdHit.transform.IsChildOf(transform))
                {
                    float side = Vector3.Dot(transform.right, fwdHit.normal) >= 0f ? 0.8f : -0.8f;
                    desiredSteer = Mathf.Clamp(desiredSteer + side, -1f, 1f);
                }
            }

            _vehicle.SteerInput = Mathf.Lerp(_vehicle.SteerInput, desiredSteer, _reactionLerp * Time.deltaTime);

            float cornerSharpness = Mathf.Max(Mathf.Abs(desiredSteer), upcomingBend * 0.85f);
            float targetMaxSpeed = _vehicle.Spec.maxSpeedKmh * _speedFactor * (cornerSharpness > 0.55f ? 0.62f : 1.0f);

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

            // Stuck / off-track recovery
            if (_vehicle.CurrentSpeedKmh < 3.0f)
            {
                _stuckTimer += Time.deltaTime;
                if (_stuckTimer > 2.5f)
                {
                    _vehicle.ResetUpright();
                    Vector3 lookDir = (_waypoints[_currentWaypointIndex].position - transform.position);
                    lookDir.y = 0f;
                    if (lookDir.sqrMagnitude > 0.1f) transform.rotation = Quaternion.LookRotation(lookDir.normalized);
                    _stuckTimer = 0f;
                }
            }
            else
            {
                _stuckTimer = 0f;
            }
        }
    }
}
