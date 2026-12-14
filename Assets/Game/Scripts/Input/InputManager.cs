using ProjectFreedom.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectFreedom.Input
{
    public enum InputActionMapMode
    {
        UI,
        OnFoot,
        Vehicle
    }

    [DefaultExecutionOrder(-100)]
    public class InputManager : MonoBehaviour
    {
        public static InputManager Instance { get; private set; }

        public InputActionMapMode CurrentMap { get; private set; } = InputActionMapMode.UI;

        // Unified per-frame outputs
        public Vector2 MoveInput { get; private set; }
        public Vector2 LookDelta { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool SprintHeld { get; private set; }
        public bool CrouchHeld { get; private set; }
        public bool FireHeld { get; private set; }
        public bool FirePressed { get; private set; }
        public bool AimHeld { get; private set; }
        public bool ReloadPressed { get; private set; }
        public bool InteractPressed { get; private set; }
        public int WeaponSlotPressed { get; private set; }
        public bool MapTogglePressed { get; private set; }
        public bool PausePressed { get; private set; }

        // Vehicle outputs
        public float VehicleThrottle { get; private set; }
        public float VehicleBrakeReverse { get; private set; }
        public float VehicleSteer { get; private set; }
        public bool VehicleHandbrake { get; private set; }
        public bool VehicleBoost { get; private set; }
        public bool CameraSwitchPressed { get; private set; }
        public bool VehicleResetPressed { get; private set; }

        // Mobile touch virtual states
        private Vector2 _touchMove;
        private Vector2 _touchLookAccum;
        private bool _touchJump;
        private bool _touchSprint;
        private bool _touchCrouch;
        private bool _touchCamera;
        private bool _touchReset, _touchLights, _touchHorn, _touchRepair;
        public bool HornPressed { get; private set; }
        public bool LightsPressed { get; private set; }
        public bool RepairHeld { get; private set; }
        public void TriggerLights() => _touchLights=true;
        public void TriggerHorn() => _touchHorn=true;
        public void SetRepair(bool held) => _touchRepair=held;
        private bool _touchFire;
        private bool _touchFireDown;
        private bool _touchAim;
        private bool _touchReload;
        private bool _touchInteract;
        private bool _touchHandbrake;
        private bool _touchBoost;
        private float _touchSteer;
        private float _touchThrottle;
        private float _touchBrake;
        private Vector3 _calibratedAccel = new Vector3(0f, -0.5f, -0.86f);

        private InputAction _pause;
        private InputAction _mouseFire;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            // Track edges even when down and up arrive in one render frame.
            _pause = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            _pause.AddBinding("<Gamepad>/start");
            _pause.AddBinding("<Mouse>/middleButton");
            _mouseFire = new InputAction("Fire", InputActionType.Button, "<Mouse>/leftButton");
        }

        private void OnEnable()
        {
            _pause?.Enable();
            _mouseFire?.Enable();
        }

        private void OnDisable()
        {
            _pause?.Disable();
            _mouseFire?.Disable();
        }

        private void OnDestroy()
        {
            _pause?.Dispose();
            _mouseFire?.Dispose();
            if (Instance == this) Instance = null;
        }

        private bool _touchOverlay;
        private bool _mapOpen;

        public void SetOverlayState(bool touchOverlay, bool mapOpen)
        {
            _touchOverlay = touchOverlay;
            _mapOpen = mapOpen;
            ClearTransientInputs();
            UpdateCursorLock();
        }

        public void SetActionMap(InputActionMapMode mode)
        {
            if (CurrentMap == mode) { UpdateCursorLock(); return; }
            CurrentMap = mode;
            Debug.Log($"[Input] {mode} keyboard={Keyboard.current != null} mouse={Mouse.current != null} touch={Touchscreen.current != null}");
            ClearTransientInputs();
            UpdateCursorLock();
        }

        public void UpdateCursorLock()
        {
            bool lockCursor = !Application.isMobilePlatform && !_touchOverlay && !_mapOpen
                && GameManager.Instance != null
                && GameManager.Instance.State == ProjectFreedom.Domain.GameState.Playing
                && CurrentMap != InputActionMapMode.UI;

            Cursor.lockState = lockCursor ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !lockCursor;
        }

        public void ClearTransientInputs()
        {
            _touchMove = Vector2.zero;
            _touchRepair = _touchSprint = _touchCrouch = _touchAim = _touchFire = false;
            _touchCamera = _touchReset = _touchLights = _touchHorn = false;
            SetTouchVehicleControls(0f, 0f, 0f, false, false);
            MoveInput = Vector2.zero;
            LookDelta = Vector2.zero;
            JumpPressed = false;
            SprintHeld = false;
            CrouchHeld = false;
            FireHeld = false;
            FirePressed = false;
            AimHeld = false;
            ReloadPressed = false;
            InteractPressed = false;
            WeaponSlotPressed = -1;
            MapTogglePressed = false;
            PausePressed = false;
            VehicleThrottle = 0f;
            VehicleBrakeReverse = 0f;
            VehicleSteer = 0f;
            VehicleHandbrake = false;
            VehicleBoost = false;
            CameraSwitchPressed = false;
            VehicleResetPressed = HornPressed = LightsPressed = RepairHeld = false;
            _touchLookAccum = Vector2.zero;
            _touchJump = false;
            _touchFireDown = false;
            _touchReload = false;
            _touchInteract = false;
        }

        private void Update()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            var pad = Gamepad.current;
            var settings = GameManager.Instance != null ? GameManager.Instance.CurrentSave?.settings : null;

            PausePressed = _pause.WasPressedThisFrame();
            MapTogglePressed = kb != null && kb.mKey.wasPressedThisFrame;

            if (_mapOpen || CurrentMap == InputActionMapMode.UI ||
                (GameManager.Instance != null && GameManager.Instance.State != ProjectFreedom.Domain.GameState.Playing))
            {
                UpdateCursorLock();
                _touchLookAccum = Vector2.zero;
                return;
            }

            float sens = settings != null ? settings.cameraSensitivity : 1.0f;
            float ySign = (settings != null && settings.invertY) ? -1f : 1f;

            // Look delta (Mouse + Gamepad + Touch + Optional Gyro)
            Vector2 look = Vector2.zero;
            if (mouse != null && Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 md = mouse.delta.ReadValue();
                look += new Vector2(md.x * 0.12f * sens, md.y * 0.12f * sens * ySign);
            }
            if (pad != null)
            {
                Vector2 rs = pad.rightStick.ReadValue();
                if (rs.sqrMagnitude > 0.02f)
                {
                    look += new Vector2(rs.x * 130f * Time.unscaledDeltaTime * sens, rs.y * 100f * Time.unscaledDeltaTime * sens * ySign);
                }
            }
            if (_touchLookAccum.sqrMagnitude > 0f)
            {
                look += new Vector2(_touchLookAccum.x * 0.25f * sens, _touchLookAccum.y * 0.25f * sens * ySign);
                _touchLookAccum = Vector2.zero;
            }

            if (settings != null && settings.gyroAimEnabled && UnityEngine.InputSystem.Gyroscope.current != null)
            {
                if (!UnityEngine.InputSystem.Gyroscope.current.enabled)
                {
                    InputSystem.EnableDevice(UnityEngine.InputSystem.Gyroscope.current);
                }
                Vector3 angular = UnityEngine.InputSystem.Gyroscope.current.angularVelocity.ReadValue();
                if (angular.magnitude > settings.sensorDeadZone)
                {
                    look += new Vector2(-angular.y, angular.x * ySign) * (settings.sensorSensitivity * 18f * Time.deltaTime);
                }
            }

            LookDelta = look;

            if (CurrentMap == InputActionMapMode.OnFoot)
            {
                ReadOnFoot(kb, _touchOverlay || Application.isMobilePlatform ? null : mouse, pad);
            }
            else if (CurrentMap == InputActionMapMode.Vehicle)
            {
                ReadVehicle(kb, pad, settings);
            }

            // Reset single-frame touch flags
            _touchCamera = _touchReset = _touchLights = _touchHorn = false;
            _touchJump = false;
            _touchFireDown = false;
            _touchReload = false;
            _touchInteract = false;
        }

        private void ReadOnFoot(Keyboard kb, Mouse mouse, Gamepad pad)
        {
            Vector2 move = _touchMove;
            if (kb != null)
            {
                // A quick tap can begin and end within one 30 Hz frame.
                static float AxisKey(UnityEngine.InputSystem.Controls.KeyControl key) =>
                    key.isPressed || key.wasPressedThisFrame ? 1f : 0f;
                float x = AxisKey(kb.dKey) - AxisKey(kb.aKey);
                float y = AxisKey(kb.wKey) - AxisKey(kb.sKey);
                if (Mathf.Abs(x) > 0.01f || Mathf.Abs(y) > 0.01f)
                {
                    move = new Vector2(x, y);
                }
            }
            if (pad != null && pad.leftStick.ReadValue().sqrMagnitude > 0.04f)
            {
                move = pad.leftStick.ReadValue();
            }
            if (move.sqrMagnitude > 1f) move.Normalize();
            MoveInput = move;

            JumpPressed = _touchJump
                || (kb != null && kb.spaceKey.wasPressedThisFrame)
                || (pad != null && pad.buttonSouth.wasPressedThisFrame);

            SprintHeld = _touchSprint
                || (kb != null && kb.leftShiftKey.isPressed)
                || (pad != null && pad.leftStickButton.isPressed);

            CrouchHeld = _touchCrouch || (kb != null && (kb.leftCtrlKey.isPressed || kb.cKey.isPressed))
                || (pad != null && pad.buttonEast.isPressed);

            FireHeld = _touchFire
                || (mouse != null && mouse.leftButton.isPressed)
                || (pad != null && pad.rightTrigger.ReadValue() > 0.4f);

            FirePressed = _touchFireDown
                || (mouse != null && _mouseFire.WasPressedThisFrame());

            AimHeld = _touchAim
                || (mouse != null && mouse.rightButton.isPressed)
                || (pad != null && pad.leftTrigger.ReadValue() > 0.4f);

            ReloadPressed = _touchReload
                || (kb != null && kb.rKey.wasPressedThisFrame)
                || (pad != null && pad.buttonWest.wasPressedThisFrame);

            InteractPressed = _touchInteract
                || (kb != null && kb.eKey.wasPressedThisFrame)
                || (pad != null && pad.buttonNorth.wasPressedThisFrame);

            WeaponSlotPressed = -1;
            if (kb != null)
            {
                if (kb.digit1Key.wasPressedThisFrame) WeaponSlotPressed = 0;
                else if (kb.digit2Key.wasPressedThisFrame) WeaponSlotPressed = 1;
                else if (kb.digit3Key.wasPressedThisFrame) WeaponSlotPressed = 2;
            }
        }

        public static Key DriveKey(ProjectFreedom.Domain.GameSettingsData settings,int index)
        {
            var letters=settings?.drivingKeys;
            if (letters==null || letters.Length!=4) letters="WASD";
            return (Key)((int)Key.A+letters[index]-'A');
        }

        public static bool BindDriveKey(ProjectFreedom.Domain.GameSettingsData settings,int index,Key key)
        {
            if (index<0 || index>=4 || (int)key<(int)Key.A || (int)key>(int)Key.Z) return false;
            var ch=(char)('A'+(int)key-(int)Key.A);
            if ("EFHLMRV".IndexOf(ch)>=0) return false;
            for(int i=0;i<4;i++) if (index!=i && DriveKey(settings,i)==key) return false;
            var letters=(settings.drivingKeys??"WASD").ToCharArray();
            letters[index]=ch;
            settings.drivingKeys=new string(letters);
            return true;
        }

        private void ReadVehicle(Keyboard kb, Gamepad pad, ProjectFreedom.Domain.GameSettingsData settings)
        {
            HornPressed = _touchHorn || kb != null && kb.hKey.wasPressedThisFrame;
            LightsPressed = _touchLights || kb != null && kb.lKey.wasPressedThisFrame;
            RepairHeld = _touchRepair || kb != null && kb.fKey.isPressed;
            float throttle = _touchThrottle;
            float brake = _touchBrake;
            float steer = _touchSteer;

            if (kb != null)
            {
                if (kb[DriveKey(settings,0)].isPressed || kb.upArrowKey.isPressed) throttle = 1f;
                if (kb[DriveKey(settings,1)].isPressed || kb.downArrowKey.isPressed) brake = 1f;
                float kbSteer = (kb[DriveKey(settings,3)].isPressed || kb.rightArrowKey.isPressed ? 1f : 0f)
                              - (kb[DriveKey(settings,2)].isPressed || kb.leftArrowKey.isPressed ? 1f : 0f);
                if (Mathf.Abs(kbSteer) > 0.01f) steer = kbSteer;
            }
            if (pad != null)
            {
                if (pad.rightTrigger.ReadValue() > 0.05f) throttle = Mathf.Max(throttle, pad.rightTrigger.ReadValue());
                if (pad.leftTrigger.ReadValue() > 0.05f) brake = Mathf.Max(brake, pad.leftTrigger.ReadValue());
                if (Mathf.Abs(pad.leftStick.ReadValue().x) > 0.1f) steer = pad.leftStick.ReadValue().x;
            }

            if (settings != null && settings.tiltSteerEnabled && Accelerometer.current != null)
            {
                if (!Accelerometer.current.enabled) InputSystem.EnableDevice(Accelerometer.current);
                Vector3 accel = Accelerometer.current.acceleration.ReadValue() - _calibratedAccel;
                if (Mathf.Abs(accel.x) > settings.sensorDeadZone)
                {
                    steer = Mathf.Clamp(accel.x * settings.sensorSensitivity * 2.2f, -1f, 1f);
                }
            }

            VehicleThrottle = Mathf.Clamp01(throttle);
            VehicleBrakeReverse = Mathf.Clamp01(brake);
            VehicleSteer = Mathf.Clamp(steer, -1f, 1f);

            VehicleHandbrake = _touchHandbrake
                || (kb != null && kb.spaceKey.isPressed)
                || (pad != null && pad.buttonEast.isPressed);

            VehicleBoost = _touchBoost
                || (kb != null && kb.leftShiftKey.isPressed)
                || (pad != null && pad.buttonSouth.isPressed);

            InteractPressed = _touchInteract
                || (kb != null && kb.eKey.wasPressedThisFrame)
                || (pad != null && pad.buttonNorth.wasPressedThisFrame);

            CameraSwitchPressed = _touchCamera || (kb != null && kb.vKey.wasPressedThisFrame)
                || (pad != null && pad.selectButton.wasPressedThisFrame);

            VehicleResetPressed = _touchReset || (kb != null && kb.rKey.wasPressedThisFrame)
                || (pad != null && pad.buttonWest.wasPressedThisFrame);
        }

        // Mobile UI bridge methods
        public void SetTouchMove(Vector2 move) => _touchMove = Vector2.ClampMagnitude(move, 1f);
        public void AddTouchLookDelta(Vector2 delta) => _touchLookAccum += delta;
        public void TriggerTouchJump() => _touchJump = true;
        public void TriggerTouchCamera() => _touchCamera = true;
        public void TriggerTouchReset() => _touchReset = true;
        public void SetTouchCrouch(bool held) => _touchCrouch = held;
        public void SetTouchSprint(bool held) => _touchSprint = held;
        public void SetTouchFire(bool held) { if (held && !_touchFire) _touchFireDown = true; _touchFire = held; }
        public void SetTouchAim(bool held) => _touchAim = held;
        public void TriggerTouchReload() => _touchReload = true;
        public void TriggerTouchInteract() => _touchInteract = true;
        public void SetTouchVehicleControls(float throttle, float brake, float steer, bool handbrake, bool boost)
        {
            _touchThrottle = throttle;
            _touchBrake = brake;
            _touchSteer = steer;
            _touchHandbrake = handbrake;
            _touchBoost = boost;
        }

        public bool IsSensorsSupported()
        {
            return Accelerometer.current != null || UnityEngine.InputSystem.Gyroscope.current != null;
        }

        public void CalibrateTiltNeutral()
        {
            if (Accelerometer.current != null)
            {
                if (!Accelerometer.current.enabled) InputSystem.EnableDevice(Accelerometer.current);
                _calibratedAccel = Accelerometer.current.acceleration.ReadValue();
            }
        }
    }
}
