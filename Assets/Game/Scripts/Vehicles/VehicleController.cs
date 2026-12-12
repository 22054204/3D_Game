using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Input;
using UnityEngine;

namespace ProjectFreedom.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public class VehicleController : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private string vehicleId = "veh_sedan";
        [SerializeField] private Transform[] wheelVisuals; // FL, FR, RL, RR
        [SerializeField] private Renderer bodyRenderer;
        [SerializeField] private Renderer[] brakeLightRenderers;

        public string VehicleId => vehicleId;
        public VehicleSpec Spec { get; private set; }
        public bool IsPlayerDriven { get; private set; }
        public bool IsAiControlled { get; set; }
        public float CurrentSpeedKmh { get; private set; }
        public float BoostEnergy { get; private set; } = 1f;
        public bool IsGrounded { get; private set; }

        // Control inputs (either from InputManager or RacingAIController)
        public float ThrottleInput { get; set; }
        public float BrakeReverseInput { get; set; }
        public float SteerInput { get; set; }
        public bool HandbrakeInput { get; set; }
        public bool BoostInput { get; set; }

        private Rigidbody _rb;
        private AudioSource _engineAudio;
        private float _wheelSpinAngle;
        private float _flippedTimer;
        private float _lastCollisionSfxTime;
        private bool _canDrive = true;

        public bool CanDrive
        {
            get => _canDrive;
            set => _canDrive = value;
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.centerOfMass = new Vector3(0f, -0.45f, 0.1f);
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            LoadSpec(vehicleId, 0);
            SetupEngineAudio();
        }

        public void LoadSpec(string id, int upgradeTier)
        {
            vehicleId = string.IsNullOrEmpty(id) ? "veh_sedan" : id;
            Spec = GameCatalog.GetVehicleById(vehicleId).WithUpgradeTier(upgradeTier);
            _rb.mass = Spec.mass;
        }

        public void ApplyPaintColor(Color color)
        {
            if (bodyRenderer != null)
            {
                bodyRenderer.material.color = color;
            }
        }

        private void SetupEngineAudio()
        {
            if (_engineAudio == null)
            {
                _engineAudio = gameObject.AddComponent<AudioSource>();
                _engineAudio.loop = true;
                _engineAudio.spatialBlend = 0.85f;
                _engineAudio.maxDistance = 45f;
                _engineAudio.volume = 0.12f;
                if (GameManager.Instance != null && GameManager.Instance.GraphicsAndAudio != null)
                {
                    _engineAudio.clip = GameManager.Instance.GraphicsAndAudio.GetClip("engine_hum");
                }
            }
        }

        public void SetPlayerDriven(bool driven)
        {
            IsPlayerDriven = driven;
            if (!driven && !IsAiControlled)
            {
                ThrottleInput = 0f;
                BrakeReverseInput = 0f;
                SteerInput = 0f;
                HandbrakeInput = true;
                BoostInput = false;
            }
            if (_engineAudio != null && _engineAudio.clip != null)
            {
                if (driven && !_engineAudio.isPlaying) _engineAudio.Play();
                else if (!driven && _engineAudio.isPlaying) _engineAudio.Stop();
            }
        }

        private void Update()
        {
            if (IsPlayerDriven && GameManager.Instance != null && GameManager.Instance.State == GameState.Playing)
            {
                var input = InputManager.Instance;
                if (input != null && input.CurrentMap == InputActionMapMode.Vehicle)
                {
                    ThrottleInput = _canDrive ? input.VehicleThrottle : 0f;
                    BrakeReverseInput = _canDrive ? input.VehicleBrakeReverse : 1f;
                    SteerInput = input.VehicleSteer;
                    HandbrakeInput = !_canDrive || input.VehicleHandbrake;
                    BoostInput = _canDrive && input.VehicleBoost;

                    if (input.VehicleResetPressed)
                    {
                        ResetUpright();
                    }
                }
            }

            UpdateWheelVisuals();
            UpdateBrakeLights();
            UpdateEngineAudio();
        }

        private void FixedUpdate()
        {
            if (GameManager.Instance != null && GameManager.Instance.State == GameState.Paused) return;

            CheckGrounded();
            float dt = Time.fixedDeltaTime;

            // Boost handling
            bool boosting = BoostInput && BoostEnergy > 0.05f && ThrottleInput > 0.1f && IsGrounded;
            if (boosting)
            {
                BoostEnergy = Mathf.Max(0f, BoostEnergy - 0.35f * dt);
            }
            else
            {
                BoostEnergy = Mathf.Min(1f, BoostEnergy + 0.16f * dt);
            }

            float maxSpeedMs = (Spec.maxSpeedKmh / 3.6f) * (boosting ? Spec.boostMultiplier : 1f);
            Vector3 localVel = transform.InverseTransformDirection(_rb.linearVelocity);
            float forwardSpeed = localVel.z;
            CurrentSpeedKmh = Mathf.Abs(forwardSpeed) * 3.6f;

            if (IsGrounded)
            {
                if (ThrottleInput > 0.01f)
                {
                    if (forwardSpeed < maxSpeedMs)
                    {
                        float accel = Spec.acceleration * (boosting ? Spec.boostMultiplier : 1f);
                        _rb.AddForce(transform.forward * (ThrottleInput * accel), ForceMode.Acceleration);
                    }
                }

                if (BrakeReverseInput > 0.01f)
                {
                    if (forwardSpeed > 1.5f)
                    {
                        _rb.AddForce(-transform.forward * (BrakeReverseInput * Spec.brakeForce), ForceMode.Acceleration);
                    }
                    else if (forwardSpeed > -12f)
                    {
                        _rb.AddForce(-transform.forward * (BrakeReverseInput * Spec.acceleration * 0.65f), ForceMode.Acceleration);
                    }
                }

                if (HandbrakeInput)
                {
                    _rb.linearVelocity = Vector3.Lerp(_rb.linearVelocity, new Vector3(0f, _rb.linearVelocity.y, 0f), 4.5f * dt);
                }

                // Arcade lateral grip (reduces sideways sliding while allowing drift on handbrake)
                float lateralGrip = (HandbrakeInput ? 2.5f : 7.5f) * Spec.grip;
                Vector3 lateralVel = transform.right * localVel.x;
                _rb.AddForce(-lateralVel * lateralGrip, ForceMode.Acceleration);

                // Speed-scaled steering
                float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 4.0f);
                float dirSign = forwardSpeed >= -0.5f ? 1f : -1f;
                float turnDeg = SteerInput * Spec.steeringAngle * 2.1f * speedFactor * dirSign * dt;
                if (Mathf.Abs(turnDeg) > 0.001f)
                {
                    _rb.MoveRotation(_rb.rotation * Quaternion.Euler(0f, turnDeg, 0f));
                }

                // Downforce for stability on hills
                _rb.AddForce(-Vector3.up * (8f + CurrentSpeedKmh * 0.12f), ForceMode.Acceleration);
            }

            // Auto-upright helper if overturned for > 2s
            if (Vector3.Dot(transform.up, Vector3.up) < 0.25f)
            {
                _flippedTimer += dt;
                if (_flippedTimer > 2.2f && IsPlayerDriven)
                {
                    ResetUpright();
                    _flippedTimer = 0f;
                }
            }
            else
            {
                _flippedTimer = 0f;
            }
        }

        private void CheckGrounded()
        {
            Vector3 origin = transform.position + Vector3.up * 0.5f;
            IsGrounded = Physics.Raycast(origin, Vector3.down, 1.45f, ~0, QueryTriggerInteraction.Ignore);
        }

        public void ResetUpright()
        {
            Vector3 pos = transform.position + Vector3.up * 1.4f;
            Quaternion rot = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
            transform.SetPositionAndRotation(pos, rot);
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
        }

        public bool TryFindSafeExitPoint(out Vector3 exitPoint)
        {
            Vector3[] offsets =
            {
                -transform.right * 2.1f + Vector3.up * 0.4f,
                transform.right * 2.1f + Vector3.up * 0.4f,
                Vector3.up * 2.3f,
                -transform.forward * 2.8f + Vector3.up * 0.4f
            };

            for (int i = 0; i < offsets.Length; i++)
            {
                Vector3 candidate = transform.position + offsets[i];
                bool blocked = Physics.CheckSphere(candidate + Vector3.up * 0.8f, 0.42f, ~0, QueryTriggerInteraction.Ignore);
                if (!blocked)
                {
                    exitPoint = candidate;
                    return true;
                }
            }

            exitPoint = transform.position + Vector3.up * 2.4f;
            return false;
        }

        private void UpdateWheelVisuals()
        {
            if (wheelVisuals == null || wheelVisuals.Length == 0) return;
            float speedMs = CurrentSpeedKmh / 3.6f;
            float sign = Vector3.Dot(_rb.linearVelocity, transform.forward) >= -0.1f ? 1f : -1f;
            _wheelSpinAngle += (speedMs / 0.35f) * Mathf.Rad2Deg * Time.deltaTime * sign;
            float steerAngle = SteerInput * Spec.steeringAngle * 0.75f;

            for (int i = 0; i < wheelVisuals.Length; i++)
            {
                if (wheelVisuals[i] == null) continue;
                float yaw = i < 2 ? steerAngle : 0f;
                wheelVisuals[i].localRotation = Quaternion.Euler(_wheelSpinAngle, yaw, 0f);
            }
        }

        private void UpdateBrakeLights()
        {
            if (brakeLightRenderers == null) return;
            bool braking = BrakeReverseInput > 0.1f || HandbrakeInput;
            Color c = braking ? new Color(1f, 0.12f, 0.12f) : new Color(0.35f, 0.05f, 0.05f);
            for (int i = 0; i < brakeLightRenderers.Length; i++)
            {
                if (brakeLightRenderers[i] != null) brakeLightRenderers[i].material.color = c;
            }
        }

        private void UpdateEngineAudio()
        {
            if (_engineAudio == null || !_engineAudio.isPlaying) return;
            float speedRatio = Mathf.Clamp01(CurrentSpeedKmh / Mathf.Max(10f, Spec.maxSpeedKmh));
            _engineAudio.pitch = Mathf.Lerp(0.75f, 2.05f, speedRatio);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!IsPlayerDriven || Time.unscaledTime - _lastCollisionSfxTime < 0.25f) return;
            if (collision.relativeVelocity.magnitude > 4.5f)
            {
                _lastCollisionSfxTime = Time.unscaledTime;
                GameManager.Instance?.GraphicsAndAudio.PlaySfx("hit_spark", 0.6f);
            }
        }
    }
}
