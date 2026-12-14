using System;
using ProjectFreedom.CameraSystem;
using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Input;
using UnityEngine;

namespace ProjectFreedom.Combat
{
    public class CombatActor : MonoBehaviour
    {
        [Header("Actor Settings")]
        [SerializeField] private bool isPlayer = false;
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float maxShield = 50f;
        [SerializeField] private Transform muzzlePoint;

        public HealthModel Health { get; private set; }
        public WeaponState ActiveWeapon { get; private set; }
        public int ActiveWeaponIndex { get; private set; }
        public bool IsPlayer => isPlayer;
        public int TeamId { get; set; } = 0; // 0 = Player, 1 = Bots, -1 = FreeForAll
        public string ActorId { get; set; } = "actor";

        public bool IsHostileTo(CombatActor other)
        {
            if (other == null || other == this) return false;
            if (TeamId < 0 || other.TeamId < 0) return true;
            return TeamId != other.TeamId;
        }

        private static readonly System.Collections.Generic.List<CombatActor> LiveActors = new System.Collections.Generic.List<CombatActor>();
        public static System.Collections.Generic.IReadOnlyList<CombatActor> ActiveActors => LiveActors;

        private void OnEnable() => LiveActors.Add(this);
        private void OnDisable() => LiveActors.Remove(this);

        public event Action<CombatActor, CombatActor> OnDefeated;
        public event Action<float> OnDamaged;

        private readonly WeaponState[] _weapons = new WeaponState[3];
        private float _shieldRegenDelay;
        private LineRenderer _tracer;
        private float _tracerTimer;

        private void Awake()
        {
            Health = new HealthModel(maxHealth, maxShield);
            ResetForMatch();
            SetupTracer();
        }

        public void ResetForMatch()
        {
            Health.Reset();
            _shieldRegenDelay = 0f;
            _tracerTimer = 0f;
            if (_tracer != null) _tracer.enabled = false;
            _weapons[0] = new WeaponState(WeaponStats.CreateDefault(WeaponCategory.StandardBlaster));
            _weapons[1] = new WeaponState(WeaponStats.CreateDefault(WeaponCategory.RapidBlaster));
            _weapons[2] = new WeaponState(WeaponStats.CreateDefault(WeaponCategory.PrecisionBlaster));
            if (isPlayer && GameManager.Instance?.CurrentSave != null)
            {
                string selected = GameManager.Instance.CurrentSave.selectedWeaponId;
                ActiveWeaponIndex = Mathf.Max(0, Array.FindIndex(_weapons, w => w.Stats.id == selected));
            }
            ActiveWeapon = _weapons[ActiveWeaponIndex];
        }

        private void SetupTracer()
        {
            _tracer = gameObject.AddComponent<LineRenderer>();
            _tracer.positionCount = 2;
            _tracer.startWidth = 0.06f;
            _tracer.endWidth = 0.02f;
            _tracer.material = new Material(Shader.Find("Sprites/Default"));
            _tracer.startColor = isPlayer ? new Color(0.2f, 0.85f, 1f) : new Color(1f, 0.35f, 0.2f);
            _tracer.endColor = new Color(1f, 1f, 1f, 0.1f);
            _tracer.enabled = false;
        }

        public void ConfigureForBot(float hp, float shield, WeaponCategory category)
        {
            isPlayer = false;
            Health = new HealthModel(hp, shield);
            ActiveWeapon = new WeaponState(WeaponStats.CreateDefault(category));
        }

        public bool SelectWeaponSlot(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= _weapons.Length) return false;
            if (isPlayer && GameManager.Instance != null && GameManager.Instance.CurrentSave != null)
            {
                string reqId = _weapons[slotIndex].Stats.id;
                if (!GameManager.Instance.CurrentSave.progression.unlockedWeapons.Contains(reqId))
                {
                    return false;
                }
                GameManager.Instance.CurrentSave.selectedWeaponId = reqId;
            }
            ActiveWeapon.CancelReload();
            ActiveWeaponIndex = slotIndex;
            ActiveWeapon = _weapons[slotIndex];
            return true;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            ActiveWeapon?.Tick(dt);

            if (_tracerTimer > 0f)
            {
                _tracerTimer -= dt;
                if (_tracerTimer <= 0f && _tracer != null) _tracer.enabled = false;
            }

            if (_shieldRegenDelay > 0f)
            {
                _shieldRegenDelay -= dt;
            }
            else if (Health != null && !Health.IsDefeated)
            {
                Health.RechargeShield(8f * dt);
            }

            if (!isPlayer) return;
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;

            var input = InputManager.Instance;
            if (input == null || input.CurrentMap != InputActionMapMode.OnFoot) return;

            if (input.WeaponSlotPressed >= 0) SelectWeaponSlot(input.WeaponSlotPressed);
            if (input.ReloadPressed && ActiveWeapon.StartReload())
            {
                GameManager.Instance?.GraphicsAndAudio.PlaySfx("reload");
            }
            if (input.FireHeld || input.FirePressed)
            {
                TryFireFromCamera();
            }
        }

        private readonly RaycastHit[] _nearReticle=new RaycastHit[12];

        private Vector3 Assist(Ray sight,Vector3 fallback)
        {
            // Small screen-space correction for visible arena targets only. The actual shot
            // still uses its original collision query from the character.
            float best=.99939f; // two degrees
            int count=Physics.SphereCastNonAlloc(sight,.74f,_nearReticle,ActiveWeapon.Stats.range,~0,QueryTriggerInteraction.Ignore);
            Vector3 result=fallback;
            for(int i=0;i<count;i++)
            {
                var hit=_nearReticle[i].collider;
                var actor=hit.GetComponentInParent<CombatActor>();
                if(actor==this || (actor==null && !hit.GetComponentInParent<TargetDummy>())) continue;
                var delta=hit.bounds.center-sight.origin;
                float score=Vector3.Dot(sight.direction,delta.normalized);
                if(score<=best || !Physics.Raycast(sight.origin,delta.normalized,out var front,delta.magnitude,~0,QueryTriggerInteraction.Ignore)
                    || front.collider!=hit) continue;
                best=score;
                result=hit.bounds.center;
            }
            return result;
        }

        private void TryFireFromCamera()
        {
            var cam = UnityEngine.Camera.main;
            if (cam == null) return;
            Ray aimRay = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            Vector3 targetPoint = aimRay.origin + aimRay.direction * ActiveWeapon.Stats.range;
            if (Physics.Raycast(aimRay, out RaycastHit camHit, ActiveWeapon.Stats.range, ~0, QueryTriggerInteraction.Ignore))
            {
                if (!camHit.transform.IsChildOf(transform))
                {
                    targetPoint = camHit.point;
                }
            }
            if (InputManager.Instance.AimHeld && GameManager.Instance.CurrentSave.settings.aimAssistEnabled)
                targetPoint=Assist(aimRay,targetPoint);
            Vector3 origin = muzzlePoint != null ? muzzlePoint.position : (transform.position + Vector3.up * 1.35f + transform.forward * 0.5f);
            TryFireAtDirection(origin, (targetPoint - origin).normalized);
        }

        public bool TryFireAtDirection(Vector3 origin, Vector3 direction)
        {
            if (Health == null || Health.IsDefeated || ActiveWeapon == null) return false;
            if (!ActiveWeapon.TryFire(out float damage)) return false;

            float spread = ActiveWeapon.Stats.spreadDegrees;
            if (spread > 0.01f)
            {
                direction = Quaternion.Euler(
                    UnityEngine.Random.Range(-spread, spread),
                    UnityEngine.Random.Range(-spread, spread),
                    0f) * direction;
            }

            Vector3 endPoint = origin + direction.normalized * ActiveWeapon.Stats.range;
            if (Physics.Raycast(origin, direction.normalized, out RaycastHit hit, ActiveWeapon.Stats.range, ~0, QueryTriggerInteraction.Collide))
            {
                if (!hit.transform.IsChildOf(transform))
                {
                    endPoint = hit.point;
                    var hitActor = hit.collider.GetComponentInParent<CombatActor>();
                    if (hitActor != null && hitActor != this)
                    {
                        hitActor.ReceiveDamage(damage, this);
                        if (isPlayer) GameManager.Instance?.GraphicsAndAudio.PlaySfx("hit_spark", 0.7f);
                    }
                    else
                    {
                        var targetDummy = hit.collider.GetComponentInParent<TargetDummy>();
                        if (targetDummy != null)
                        {
                            targetDummy.RegisterHit(damage);
                            if (isPlayer) GameManager.Instance?.GraphicsAndAudio.PlaySfx("hit_spark", 0.8f);
                        }
                    }
                }
            }

            if (_tracer != null)
            {
                _tracer.SetPosition(0, origin);
                _tracer.SetPosition(1, endPoint);
                _tracer.enabled = true;
                _tracerTimer = 0.055f;
            }

            if (isPlayer)
            {
                string clip = ActiveWeapon.Stats.category switch
                {
                    WeaponCategory.RapidBlaster => "blaster_rapid",
                    WeaponCategory.PrecisionBlaster => "blaster_prec",
                    _ => "blaster_std"
                };
                GameManager.Instance?.GraphicsAndAudio.PlaySfx(clip, 0.7f);
                var cam = FindFirstObjectByType<CameraController>();
                if (cam != null) cam.AddShake(0.04f, 0.05f);
            }

            return true;
        }

        public void ReceiveDamage(float amount, CombatActor attacker)
        {
            if (Health == null || Health.IsDefeated) return;
            _shieldRegenDelay = 3.5f;
            float applied = Health.ApplyDamage(amount);
            if (applied > 0f)
            {
                OnDamaged?.Invoke(applied);
                if (Health.IsDefeated)
                {
                    OnDefeated?.Invoke(this, attacker);
                }
            }
        }

        public void RespawnAt(Vector3 position)
        {
            Health.Reset();
            ActiveWeapon?.CancelReload();
            var cc = GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            transform.position = position;
            if (cc != null) cc.enabled = true;
        }
    }
}
