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

        private static PhysicsMaterial _tireContact;
        private Rigidbody _rb;
        private Coachwork _model;
        private Color _paint = new Color(.09f,.43f,.76f);
        private AudioSource _engineAudio;
        private float _wheelSpinAngle, _nextSkid;
        private int _gear;
        private float _flippedTimer;
        private float _lastCollisionSfxTime;
        private bool _canDrive = true;
        private bool? _braking;
        private float _steering;
        private float _impactPenalty;
        private bool _valley, _dirtTrack;

        public bool CanDrive
        {
            get => _canDrive;
            set => _canDrive = value;
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            // Tyre grip and braking are applied explicitly below. Default box friction
            // otherwise fights acceleration and can pin a stopped car to the road.
            if (_tireContact == null)
            {
                _tireContact = new PhysicsMaterial("Arcade tyre contact")
                {
                    dynamicFriction = 0.04f,
                    staticFriction = 0.06f,
                    frictionCombine = PhysicsMaterialCombine.Minimum
                };
            }
            if (TryGetComponent<BoxCollider>(out var chassis))
            {
                chassis.sharedMaterial = _tireContact;
                float clearance = chassis.center.y - chassis.size.y * 0.5f;
                if (clearance > 0f)
                {
                    chassis.center -= Vector3.up * (clearance * 0.5f);
                    chassis.size += Vector3.up * clearance;
                }
            }
            _rb.centerOfMass = new Vector3(0f, -0.20f, 0.1f);
            _rb.angularDamping = 3.5f;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            if (!_rb.isKinematic) _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            _valley = gameObject.scene.name == GameManager.SceneOpenWorld;
            _dirtTrack = gameObject.scene.name == GameManager.SceneRacingArena && GameManager.Instance &&
                GameManager.Instance.SelectedTrackIndex == 2;
            LoadSpec(vehicleId, 0);
            SetupEngineAudio();
        }

        public void LoadSpec(string id, int upgradeTier)
        {
            vehicleId = string.IsNullOrEmpty(id) ? "veh_sedan" : id;
            Spec = GameCatalog.GetVehicleById(vehicleId).WithUpgradeTier(upgradeTier);
            _rb.mass = Spec.mass;
            if (TryGetComponent<BoxCollider>(out var hull))
            {
                // Maintain floor contact as the preview or owned car changes shape.
                float height = Spec.BodyHeight * .87f;
                hull.size = new Vector3(1.9f,height,Spec.HalfLength*2);
                hull.center = Vector3.up*(height*.5f);
            }
            if (_model?.Model == vehicleId) return;
            if (_model != null)
            {
                _model.shell.gameObject.SetActive(false);
                Destroy(_model.shell.gameObject);
            }
            else
            {
                foreach (var r in GetComponentsInChildren<MeshRenderer>()) r.enabled=false;
            }
            _model = new Coachwork(transform,vehicleId);
            _model.PaintBody(_paint);
            wheelVisuals = _model.wheels;
            brakeLightRenderers = new[]{_model.brakes};
            _braking = null;
        }

        public void ApplyPaintColor(Color color)
        {
            if (bodyRenderer != null)
            {
                _paint = color;
                _model?.PaintBody(color);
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
            if (driven != IsPlayerDriven) GameManager.Instance?.GraphicsAndAudio.PlaySfx(driven ? "car_start" : "car_stop");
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
                    BrakeReverseInput = _canDrive ? input.VehicleBrakeReverse : 0f;
                    SteerInput = input.VehicleSteer;
                    HandbrakeInput = !_canDrive || input.VehicleHandbrake;
                    BoostInput = _canDrive && input.VehicleBoost;

                    if (input.VehicleResetPressed)
                    {
                        ResetUpright();
                    }
                }
            }

            if (!_rb.isKinematic && (IsPlayerDriven || IsAiControlled))
            {
                float motion = Mathf.InverseLerp(0,55,CurrentSpeedKmh);
                var load = Quaternion.Euler(1.35f*(BrakeReverseInput-ThrottleInput)*motion,0,2.9f*_steering*motion);
                var shell = _model.shell.GetChild(0);
                shell.localRotation = Quaternion.Slerp(shell.localRotation,load,8*Time.deltaTime);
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

            // Hold the grid without applying reverse torque. Allow suspension height to settle.
            if (!CanDrive)
            {
                _rb.linearVelocity = Vector3.up * _rb.linearVelocity.y;
                _rb.angularVelocity = Vector3.zero;
                CurrentSpeedKmh = _steering = 0f;
                return;
            }
            _steering = Mathf.MoveTowards(_steering, SteerInput, dt * (IsAiControlled ? 8f : 5f));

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
                bool loose = _dirtTrack || (_valley && !World.ValleyRoads.IsPaved(_rb.position));
                float surfaceGrip = loose ? Spec.offroadGripMultiplier : 1f;
                _impactPenalty = Mathf.MoveTowards(_impactPenalty, 0, dt * .29f);
                // Optional steering assist trades a little speed for grip in tight turns.
                if (IsPlayerDriven && GameManager.Instance.CurrentSave.settings.cornerAssist &&
                    !HandbrakeInput && !boosting && forwardSpeed>14 && Mathf.Abs(_steering)>.54f)
                    _rb.AddForce(-transform.forward*(Spec.acceleration+4)*Mathf.Abs(_steering),ForceMode.Acceleration);
                if (ThrottleInput > 0.01f && BrakeReverseInput <= .01f)
                {
                    if (forwardSpeed < maxSpeedMs)
                    {
                        float accel = Spec.acceleration * (boosting ? Spec.boostMultiplier : 1f);
                        accel *= Mathf.Lerp(.56f, 1f, surfaceGrip) * (1f - _impactPenalty);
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

                if (ThrottleInput < 0.01f && BrakeReverseInput < 0.01f)
                {
                    float drag = Mathf.Clamp(forwardSpeed, -1f, 1f) * (1.5f + forwardSpeed * forwardSpeed * 0.004f);
                    _rb.AddForce(-transform.forward * drag, ForceMode.Acceleration);
                }
                if (HandbrakeInput)
                {
                    _rb.linearVelocity = Vector3.Lerp(_rb.linearVelocity, new Vector3(0f, _rb.linearVelocity.y, 0f), 4.5f * dt);
                }

                // Arcade lateral grip (reduces sideways sliding while allowing drift on handbrake)
                float lateralGrip = (HandbrakeInput ? 2.5f : 7.5f) * Spec.grip * surfaceGrip;
                Vector3 lateralVel = transform.right * localVel.x;
                _rb.AddForce(-lateralVel * lateralGrip, ForceMode.Acceleration);

                // Speed-scaled steering
                float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 4.0f);
                float dirSign = forwardSpeed >= -0.5f ? 1f : -1f;
                float agility = HandbrakeInput ? 1.22f : Mathf.Lerp(1f, 0.78f, Mathf.InverseLerp(55f, 135f, CurrentSpeedKmh));
                if (IsPlayerDriven && !HandbrakeInput)
                    agility *= Mathf.Lerp(1.08f,.86f,Mathf.InverseLerp(25,115,CurrentSpeedKmh));
                float turnDeg = _steering * Spec.steeringAngle * 2.1f * speedFactor * dirSign * dt * agility;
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
            float steerAngle = _steering * Spec.steeringAngle * 0.75f;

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
            if (_braking == braking) return;
            _braking = braking;
            Color c = braking ? new Color(1f, 0.12f, 0.12f) : new Color(0.35f, 0.05f, 0.05f);
            for (int i = 0; i < brakeLightRenderers.Length; i++)
            {
                if (brakeLightRenderers[i] != null) World.Forms.Finish(brakeLightRenderers[i],c);
            }
        }

        private void UpdateEngineAudio()
        {
            if (_engineAudio == null || !_engineAudio.isPlaying) return;
            float speedRatio = Mathf.Clamp01(CurrentSpeedKmh / Mathf.Max(10f, Spec.maxSpeedKmh));
            var audio = GameManager.Instance.GraphicsAndAudio;
            bool driving = GameManager.Instance.State == GameState.Playing;
            if (driving && UnityEngine.InputSystem.Keyboard.current?.hKey.wasPressedThisFrame == true)
                audio.PlaySfx("car_horn");
            int old = _gear;
            if (speedRatio > (_gear+1)*.2f && _gear<4) _gear++;
            if (speedRatio < _gear*.2f-.055f && _gear>0) _gear--;
            if (old < _gear) audio.PlaySfx("car_shift");
            float slide = Mathf.Abs(Vector3.Dot(_rb.linearVelocity, transform.right));
            if (IsGrounded && (slide > 4 || HandbrakeInput && CurrentSpeedKmh > 22) && Time.time > _nextSkid)
            {
                _nextSkid = Time.time+.19f;
                audio.PlaySfx("car_skid");
            }
            float revs = speedRatio*3.1f - _gear*.38f + .33f*ThrottleInput;
            _engineAudio.spatialBlend = .18f;
            _engineAudio.volume = audio.VehicleGain * (driving ? .55f + .28f*ThrottleInput : .12f);
            _engineAudio.pitch = Mathf.MoveTowards(_engineAudio.pitch, .78f+revs, 3.8f * Time.deltaTime);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.rigidbody && collision.rigidbody.TryGetComponent<World.LooseProp>(out var prop))
                prop.Impact(collision);
            if (collision.contactCount > 0)
            {
                float strike = Mathf.Abs(Vector3.Dot(collision.relativeVelocity, collision.GetContact(0).normal));
                if (strike > 9f)
                    _impactPenalty = Mathf.Max(_impactPenalty, Mathf.InverseLerp(9,30,strike) * (1f - Spec.Toughness*.009f));
            }
            if (!IsPlayerDriven || Time.unscaledTime - _lastCollisionSfxTime < 0.25f) return;
            if (collision.relativeVelocity.magnitude > 4.5f)
            {
                _lastCollisionSfxTime = Time.unscaledTime;
                GameManager.Instance?.GraphicsAndAudio.PlaySfx("car_bump", Mathf.Clamp01(collision.relativeVelocity.magnitude/12));
            }
        }
    }
}
