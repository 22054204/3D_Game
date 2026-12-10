using ProjectFreedom.CameraSystem;
using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Input;
using UnityEngine;

namespace ProjectFreedom.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 5.4f;
        [SerializeField] private float sprintSpeed = 8.8f;
        [SerializeField] private float crouchSpeed = 3.0f;
        [SerializeField] private float jumpHeight = 1.45f;
        [SerializeField] private float gravity = -22f;
        [SerializeField] private float acceleration = 14f;
        [SerializeField] private float outOfBoundsY = -20f;

        [Header("Procedural Rig Refs")]
        [SerializeField] private Transform visualRoot;
        [SerializeField] private Transform leftLeg;
        [SerializeField] private Transform rightLeg;
        [SerializeField] private Transform leftArm;
        [SerializeField] private Transform rightArm;
        [SerializeField] private Renderer bodyRenderer;
        [SerializeField] private Renderer accentRenderer;

        private CharacterController _cc;
        private Vector3 _horizontalVel;
        private float _verticalVel;
        private Vector3 _lastSafePosition;
        private float _coyoteTimer;
        private float _animTime;
        private bool _controlsEnabled = true;

        public bool ControlsEnabled
        {
            get => _controlsEnabled;
            set
            {
                _controlsEnabled = value;
                if (_cc != null) _cc.enabled = value;
            }
        }

        public Vector3 Velocity => _horizontalVel + Vector3.up * _verticalVel;

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _lastSafePosition = transform.position;
        }

        private void Start()
        {
            ApplyOutfitAppearance();
        }

        public void ApplyOutfitAppearance()
        {
            if (GameManager.Instance == null || GameManager.Instance.CurrentSave == null) return;
            var outfit = GameCatalog.GetOutfitById(GameManager.Instance.CurrentSave.selectedOutfitId);
            if (bodyRenderer != null)
            {
                bodyRenderer.material.color = new Color(outfit.primaryR, outfit.primaryG, outfit.primaryB);
            }
            if (accentRenderer != null)
            {
                accentRenderer.material.color = new Color(outfit.accentR, outfit.accentG, outfit.accentB);
            }
        }

        public void SetSafeSpawn(Vector3 pos)
        {
            _lastSafePosition = pos;
            TeleportTo(pos);
        }

        public void TeleportTo(Vector3 pos)
        {
            bool wasEnabled = _cc.enabled;
            _cc.enabled = false;
            transform.position = pos;
            _horizontalVel = Vector3.zero;
            _verticalVel = 0f;
            _cc.enabled = wasEnabled;
        }

        private void Update()
        {
            if (!_controlsEnabled || !_cc.enabled) return;
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;

            if (transform.position.y < outOfBoundsY)
            {
                TeleportTo(_lastSafePosition + Vector3.up * 1.2f);
                return;
            }

            var input = InputManager.Instance;
            Vector2 move = input != null ? input.MoveInput : Vector2.zero;
            bool sprint = input != null && input.SprintHeld && !input.CrouchHeld && !input.AimHeld;
            bool crouch = input != null && input.CrouchHeld;
            bool aim = input != null && input.AimHeld;

            if (_cc.isGrounded)
            {
                _coyoteTimer = 0.14f;
                if (_verticalVel < 0f) _verticalVel = -2.5f;
                if (transform.position.y > -2f) _lastSafePosition = transform.position;
            }
            else
            {
                _coyoteTimer -= Time.deltaTime;
            }

            float targetSpeed = crouch ? crouchSpeed : (sprint ? sprintSpeed : walkSpeed);
            float camYaw = UnityEngine.Camera.main != null ? UnityEngine.Camera.main.transform.eulerAngles.y : transform.eulerAngles.y;
            Vector3 forward = Quaternion.Euler(0f, camYaw, 0f) * Vector3.forward;
            Vector3 right = Quaternion.Euler(0f, camYaw, 0f) * Vector3.right;
            Vector3 desiredDir = (forward * move.y + right * move.x);
            if (desiredDir.sqrMagnitude > 1f) desiredDir.Normalize();

            Vector3 desiredVel = desiredDir * targetSpeed;
            _horizontalVel = Vector3.Lerp(_horizontalVel, desiredVel, 1f - Mathf.Exp(-acceleration * Time.deltaTime));

            if (input != null && input.JumpPressed && _coyoteTimer > 0f)
            {
                _verticalVel = Mathf.Sqrt(jumpHeight * -2f * gravity);
                _coyoteTimer = 0f;
            }

            _verticalVel += gravity * Time.deltaTime;
            _cc.height = crouch ? 1.2f : 1.8f;
            _cc.center = new Vector3(0f, _cc.height * 0.5f, 0f);

            _cc.Move((_horizontalVel + Vector3.up * _verticalVel) * Time.deltaTime);

            // Orientation
            if (aim)
            {
                Quaternion aimRot = Quaternion.Euler(0f, camYaw, 0f);
                transform.rotation = Quaternion.Slerp(transform.rotation, aimRot, 18f * Time.deltaTime);
            }
            else if (desiredDir.sqrMagnitude > 0.01f)
            {
                Quaternion moveRot = Quaternion.LookRotation(desiredDir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, moveRot, 12f * Time.deltaTime);
            }

            AnimateProceduralRig(crouch, aim);
        }

        private void AnimateProceduralRig(bool crouch, bool aim)
        {
            if (visualRoot != null)
            {
                float targetScaleY = crouch ? 0.72f : 1.0f;
                Vector3 s = visualRoot.localScale;
                s.y = Mathf.Lerp(s.y, targetScaleY, 12f * Time.deltaTime);
                visualRoot.localScale = s;
            }

            float speed = _horizontalVel.magnitude;
            if (speed > 0.25f && _cc.isGrounded)
            {
                _animTime += Time.deltaTime * (speed * 2.2f);
                float swing = Mathf.Sin(_animTime) * 32f;
                if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
                if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
                if (leftArm != null) leftArm.localRotation = Quaternion.Euler(-swing * 0.7f, 0f, 0f);
                if (rightArm != null) rightArm.localRotation = aim ? Quaternion.Euler(-82f, 0f, 0f) : Quaternion.Euler(swing * 0.7f, 0f, 0f);
            }
            else
            {
                if (leftLeg != null) leftLeg.localRotation = Quaternion.Lerp(leftLeg.localRotation, Quaternion.identity, 10f * Time.deltaTime);
                if (rightLeg != null) rightLeg.localRotation = Quaternion.Lerp(rightLeg.localRotation, Quaternion.identity, 10f * Time.deltaTime);
                if (leftArm != null) leftArm.localRotation = Quaternion.Lerp(leftArm.localRotation, Quaternion.identity, 10f * Time.deltaTime);
                if (rightArm != null)
                {
                    Quaternion targetArm = aim ? Quaternion.Euler(-85f, 0f, 0f) : Quaternion.identity;
                    rightArm.localRotation = Quaternion.Lerp(rightArm.localRotation, targetArm, 12f * Time.deltaTime);
                }
            }
        }
    }
}
