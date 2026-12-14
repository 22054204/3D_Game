using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Input;
using UnityEngine;

namespace ProjectFreedom.CameraSystem
{
    public enum CameraViewMode
    {
        OnFootThirdPerson,
        OnFootAim,
        VehicleChase,
        VehicleHood,
        VehicleFirstPerson
    }

    public class CameraController : MonoBehaviour
    {
        [Header("Follow & Orbit")]
        [SerializeField] private Transform target;
        [SerializeField] private float onFootDistance = 4.6f;
        [SerializeField] private float aimDistance = 2.4f;
        [SerializeField] private float vehicleChaseDistance = 7.2f;
        [SerializeField] private float followLerp = 14f;
        [SerializeField] private float minPitch = -30f;
        [SerializeField] private float maxPitch = 65f;
        [SerializeField] private LayerMask collisionMask = ~0;

        private float _yaw;
        private float _freeLookUntil;
        private float _pitch = 11f;
        private Vehicles.VehicleController _vehicle;
        private bool _snap;
        private float _arm, _pace;
        private readonly RaycastHit[] _hits = new RaycastHit[12];
        private float _shakeTimer;
        private float _shakeIntensity;
        private CameraViewMode _viewMode = CameraViewMode.OnFootThirdPerson;
        private bool _isVehicleMode;
        private UnityEngine.Camera _cam;

        public float Yaw => _yaw;
        public CameraViewMode ViewMode => _viewMode;

        private void Awake()
        {
            _cam = GetComponent<UnityEngine.Camera>();
            if (_cam == null) _cam = UnityEngine.Camera.main;
        }

        public void SetTarget(Transform newTarget, bool isVehicle)
        {
            target = newTarget;
            _snap = true;
            _pace = 0;
            _vehicle = isVehicle && target ? target.GetComponent<Vehicles.VehicleController>() : null;
            _isVehicleMode = isVehicle;
            if (newTarget != null)
            {
                _yaw = newTarget.eulerAngles.y;
                _freeLookUntil = 0f;
                _pitch = isVehicle ? 14f : 11f;
            }
            _viewMode = isVehicle ? CameraViewMode.VehicleChase : CameraViewMode.OnFootThirdPerson;
        }

        public void CycleVehicleCameraMode()
        {
            if (!_isVehicleMode) return;
            _snap = true;
            _viewMode = _viewMode switch
            {
                CameraViewMode.VehicleChase => CameraViewMode.VehicleHood,
                CameraViewMode.VehicleHood => CameraViewMode.VehicleFirstPerson,
                _ => CameraViewMode.VehicleChase
            };
        }

        public void AddShake(float intensity, float duration)
        {
            var settings = GameManager.Instance != null ? GameManager.Instance.CurrentSave?.settings : null;
            if (settings != null && settings.reducedMotion) return;
            float mult = settings != null ? settings.cameraShakeStrength : 0.6f;
            _shakeIntensity = Mathf.Max(_shakeIntensity, intensity * mult);
            _shakeTimer = Mathf.Max(_shakeTimer, duration);
        }

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 heading = _isVehicleMode ? target.forward : Vector3.zero;
            Shader.SetGlobalVector("_Contact",new Vector4(target.position.x,target.position.z,heading.x,heading.z));
            var input = InputManager.Instance;
            if (input != null && GameManager.Instance != null && GameManager.Instance.State == GameState.Playing)
            {
                _yaw += input.LookDelta.x;
                _pitch = Mathf.Clamp(_pitch - input.LookDelta.y, minPitch, maxPitch);

                if (!_isVehicleMode)
                {
                    _viewMode = input.AimHeld ? CameraViewMode.OnFootAim : CameraViewMode.OnFootThirdPerson;
                }
                else if (input.CameraSwitchPressed)
                {
                    CycleVehicleCameraMode();
                }
                if (_viewMode == CameraViewMode.VehicleChase)
                {
                    if (input.LookDelta.sqrMagnitude > 0.01f) _freeLookUntil = Time.time + 1.35f;
                    else if (Time.time >= _freeLookUntil)
                    {
                        float follow = 1f - Mathf.Exp(-5f * Time.deltaTime);
                        _yaw = Mathf.LerpAngle(_yaw, target.eulerAngles.y, follow);
                        _pitch = Mathf.Lerp(_pitch, 16f, follow);
                    }
                }
            }

            if (_viewMode == CameraViewMode.VehicleHood)
            {
                Vector3 hoodPos = target.TransformPoint(new Vector3(0f, _vehicle ? _vehicle.Spec.BodyHeight*.72f+.21f : 1.27f, 1.23f));
                transform.position = hoodPos;
                transform.rotation = target.rotation;
                ApplyShake();
                return;
            }

            if (_viewMode == CameraViewMode.VehicleFirstPerson)
            {
                Vector3 cockpitPos = target.TransformPoint(new Vector3(-0.32f, _vehicle ? _vehicle.Spec.BodyHeight*.81f : 1.102f, 0.18f));
                transform.position = cockpitPos;
                transform.rotation = Quaternion.Euler(_pitch * 0.4f, target.eulerAngles.y, 0f);
                ApplyShake();
                return;
            }

            Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 pivotOffset = _viewMode switch
            {
                CameraViewMode.OnFootAim => target.right * 0.65f + Vector3.up * 1.55f,
                CameraViewMode.VehicleChase => Vector3.up * 2.0f,
                _ => Vector3.up * 1.5f + Quaternion.Euler(0,_yaw,0)*Vector3.right*.49f
            };
            Vector3 pivot = target.position + pivotOffset;

            float speed = _vehicle && GameManager.Instance?.CurrentSave?.settings?.reducedMotion == false
                ? Mathf.InverseLerp(30, 125, _vehicle.CurrentSpeedKmh) : 0f;
            float pace = _pace = Mathf.Lerp(_pace, speed, 1f - Mathf.Exp(-6f * Time.deltaTime));
            float desiredDist = _viewMode switch
            {
                CameraViewMode.OnFootAim => aimDistance,
                CameraViewMode.VehicleChase => vehicleChaseDistance-.55f+pace*.75f,
                _ => onFootDistance*.82f
            };

            Vector3 dir = rot * Vector3.back;
            int count = Physics.SphereCastNonAlloc(pivot, .28f, dir, _hits, desiredDist, collisionMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; ++i)
                if (!_hits[i].transform.IsChildOf(target))
                    desiredDist = Mathf.Min(desiredDist, Mathf.Max(.8f, _hits[i].distance - .15f));

            float followStep = 1f - Mathf.Exp(-followLerp * Time.deltaTime);
            if (_isVehicleMode)
            {
                // Translation is already interpolated by the rigidbody. Smooth the arm, not
                // the world position, so sustained acceleration cannot trigger periodic snaps.
                _arm = _snap || desiredDist < _arm ? desiredDist : Mathf.Lerp(_arm, desiredDist, followStep);
                transform.position = pivot + dir * _arm;
            }
            else
            {
                Vector3 desiredPos = pivot + dir * desiredDist;
                transform.position = _snap || (transform.position-pivot).sqrMagnitude > (desiredDist+1.5f)*(desiredDist+1.5f)
                    ? desiredPos : Vector3.Lerp(transform.position, desiredPos, followStep);
            }
            _snap = false;
            transform.LookAt(pivot + rot * Vector3.forward * 2f);

            if (_cam != null && GameManager.Instance != null && GameManager.Instance.CurrentSave != null)
            {
                float baseFov = GameManager.Instance.CurrentSave.settings.fov;
                float targetFov = _viewMode == CameraViewMode.OnFootAim ? Mathf.Max(42f, baseFov - 14f) : baseFov + pace*5;
                _cam.fieldOfView = Mathf.Lerp(_cam.fieldOfView, targetFov, 10f * Time.deltaTime);
            }

            ApplyShake();
        }

        private void ApplyShake()
        {
            if (_shakeTimer <= 0f) return;
            _shakeTimer -= Time.deltaTime;
            Vector3 offset = Random.insideUnitSphere * _shakeIntensity;
            transform.position += offset;
            if (_shakeTimer <= 0f) _shakeIntensity = 0f;
        }
    }
}
