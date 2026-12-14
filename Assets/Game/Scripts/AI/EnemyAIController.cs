using ProjectFreedom.Combat;
using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using UnityEngine;
using UnityEngine.AI;

namespace ProjectFreedom.AI
{
    public enum BotFsmState
    {
        Patrol,
        Chase,
        Attack,
        Reload,
        Retreat,
        Defeated
    }

    public class EnemyAIController : MonoBehaviour
    {
        private CombatActor _actor;
        private Player.Traveller _rig;
        private NavMeshAgent _agent;
        private DifficultyLevel _difficulty;
        private Transform[] _patrolPoints;
        private CombatActor _target;
        private BotFsmState _state = BotFsmState.Patrol;
        private int _patrolIndex;
        private float _reactionTimer;
        private float _nextScan;
        private float _nextPath;
        private float _retreatUntil;
        private float _nextRetreat;
        private float _detectionRange = 36f;
        private float _attackRange = 22f;
        private float _strafeSign = 1f;
        private float _strafeSwitchTimer;

        public BotFsmState State => _state;

        public void Initialize(DifficultyLevel difficulty, Transform[] patrolPoints, int index = 0)
        {
            _rig = Player.Traveller.Fit(transform,new Color(.72f,.16f,.073f),0xffb83b,2);
            _actor = GetComponent<CombatActor>();
            _agent = GetComponent<NavMeshAgent>();
            _difficulty = difficulty;
            _patrolPoints = patrolPoints;
            _patrolIndex = patrolPoints != null && patrolPoints.Length > 0 ? index % patrolPoints.Length : 0;
            _nextScan = Time.time + 0.025f * index;

            float hp = difficulty switch
            {
                DifficultyLevel.Easy => 70f,
                DifficultyLevel.Hard => 130f,
                _ => 100f
            };
            float shield = difficulty == DifficultyLevel.Hard ? 40f : 20f;
            WeaponCategory cat = difficulty == DifficultyLevel.Hard ? WeaponCategory.RapidBlaster : WeaponCategory.StandardBlaster;
            _actor.ConfigureForBot(hp, shield, cat);
            _detectionRange = difficulty == DifficultyLevel.Easy ? 26f : (difficulty == DifficultyLevel.Hard ? 46f : 35f);
            _strafeSign = UnityEngine.Random.value > 0.5f ? 1f : -1f;
        }

        private void Update()
        {
            if (_actor == null || _actor.Health.IsDefeated)
            {
                _state = BotFsmState.Defeated;
                if (_agent != null && _agent.isOnNavMesh) _agent.isStopped = true;
                return;
            }
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;

            var previous = _target;
            if (_target != null && (!_target.isActiveAndEnabled || _target.Health.IsDefeated)) _target = null;
            if (Time.time >= _nextScan)
            {
                AcquireNearestTarget();
                _nextScan = Time.time + 0.18f;
            }
            // Give the player the same warning on first sight and on a change of opponent.
            if (_target != null && previous != _target)
            {
                _reactionTimer = _difficulty switch
                {
                    DifficultyLevel.Easy => 0.65f,
                    DifficultyLevel.Hard => 0.15f,
                    _ => 0.35f
                };
            }
            if (_target != null && _actor.Health.CurrentHealth < _actor.Health.MaxHealth * 0.28f && Time.time >= _nextRetreat)
            {
                _retreatUntil = Time.time + 1.25f;
                _nextRetreat = Time.time + 6f;
            }

            bool visible = _target != null && HasLineOfSight(_target.transform);
            if (_actor.ActiveWeapon != null && _actor.ActiveWeapon.IsReloading)
            {
                _state = BotFsmState.Reload;
            }
            else if (Time.time < _retreatUntil && visible)
            {
                _state = BotFsmState.Retreat;
            }
            else if (visible)
            {
                float dist = Vector3.Distance(transform.position, _target.transform.position);
                _state = dist <= _attackRange ? BotFsmState.Attack : BotFsmState.Chase;
            }
            else
            {
                _state = BotFsmState.Patrol;
            }

            // The navigator controls travel direction. While sidestepping, keep the torso
            // facing the opponent instead of turning to follow each lateral path.
            bool sidestep = _state == BotFsmState.Attack;
            if (_agent != null && _agent.updateRotation == sidestep)
                _agent.updateRotation = !sidestep;
            Vector3 before = transform.position;
            ExecuteState();
            float speed = _agent != null && _agent.enabled && _agent.isOnNavMesh
                ? _agent.velocity.magnitude
                : (transform.position - before).magnitude / Mathf.Max(.001f, Time.deltaTime);
            if (_rig) _rig.Pose(speed, true, false, sidestep, 0, _state == BotFsmState.Reload);
        }

        private void AcquireNearestTarget()
        {
            var actors = CombatActor.ActiveActors;
            CombatActor best = null;
            float bestDist = _detectionRange * _detectionRange;

            for (int i = 0; i < actors.Count; i++)
            {
                var a = actors[i];
                if (a == null || a == _actor || a.Health.IsDefeated || !_actor.IsHostileTo(a)) continue;
                float d2 = (a.transform.position - transform.position).sqrMagnitude;
                if (d2 < bestDist && HasLineOfSight(a.transform))
                {
                    bestDist = d2;
                    best = a;
                }
            }
            _target = best;
        }

        private bool HasLineOfSight(Transform targetTf)
        {
            Vector3 origin = transform.position + Vector3.up * 1.3f;
            Vector3 dest = targetTf.position + Vector3.up * 1.2f;
            Vector3 dir = dest - origin;
            float dist = dir.magnitude;
            if (dist > _detectionRange) return false;
            if (Physics.Raycast(origin, dir.normalized, out RaycastHit hit, dist, ~0, QueryTriggerInteraction.Ignore))
            {
                return hit.transform.IsChildOf(targetTf) || hit.transform == targetTf;
            }
            return true;
        }

        private void ExecuteState()
        {
            switch (_state)
            {
                case BotFsmState.Patrol:
                    if (_patrolPoints != null && _patrolPoints.Length > 0)
                    {
                        Vector3 wp = _patrolPoints[_patrolIndex].position;
                        MoveToward(wp, 3.5f);
                        if (Vector3.Distance(transform.position, wp) < 2.2f)
                        {
                            _patrolIndex = (_patrolIndex + 1) % _patrolPoints.Length;
                        }
                    }
                    break;

                case BotFsmState.Chase:
                    if (_target != null) MoveToward(_target.transform.position, 5.2f);
                    break;

                case BotFsmState.Attack:
                    if (_target == null) break;
                    Vector3 toTarget = _target.transform.position - transform.position;
                    toTarget.y = 0f;
                    if (toTarget.sqrMagnitude > 0.01f)
                    {
                        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(toTarget), 8f * Time.deltaTime);
                    }

                    _strafeSwitchTimer -= Time.deltaTime;
                    if (_strafeSwitchTimer <= 0f)
                    {
                        _strafeSign = -_strafeSign;
                        _strafeSwitchTimer = UnityEngine.Random.Range(1.2f, 2.5f);
                    }
                    Vector3 strafeTarget = transform.position + transform.right * (_strafeSign * 3.5f);
                    MoveToward(strafeTarget, 3.2f);

                    _reactionTimer -= Time.deltaTime;
                    if (_reactionTimer <= 0f && Vector3.Angle(transform.forward, toTarget) < 25f)
                    {
                        Vector3 fireOrigin = transform.position + Vector3.up * 1.3f + transform.forward * 0.5f;
                        Vector3 fireDir = ((_target.transform.position + Vector3.up * 1.1f) - fireOrigin).normalized;
                        float inaccuracy = _difficulty switch
                        {
                            DifficultyLevel.Easy => 6.5f,
                            DifficultyLevel.Hard => 1.5f,
                            _ => 3.5f
                        };
                        fireDir = Quaternion.Euler(
                            UnityEngine.Random.Range(-inaccuracy, inaccuracy),
                            UnityEngine.Random.Range(-inaccuracy, inaccuracy),
                            0f) * fireDir;
                        _actor.TryFireAtDirection(fireOrigin, fireDir);
                    }
                    break;

                case BotFsmState.Retreat:
                case BotFsmState.Reload:
                    if (_target != null)
                    {
                        Vector3 away = (transform.position - _target.transform.position).normalized;
                        MoveToward(transform.position + away * 8f, 4.8f);
                    }
                    break;
            }
        }

        private void MoveToward(Vector3 destination, float speed)
        {
            if (_agent != null && _agent.enabled && _agent.isOnNavMesh)
            {
                _agent.isStopped = false;
                _agent.speed = speed;
                if (Time.time >= _nextPath)
                {
                    _agent.SetDestination(destination);
                    _nextPath = Time.time + 0.15f;
                }
                return;
            }

            Vector3 dir = destination - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.04f)
            {
                dir.Normalize();
                transform.position = Vector3.MoveTowards(transform.position,
                    new Vector3(destination.x, transform.position.y, destination.z), speed * Time.deltaTime);
                if (_state != BotFsmState.Attack)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 8f * Time.deltaTime);
            }
        }
    }
}
