using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ProjectFreedom.UI
{
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform handle;
        [SerializeField] private float radius = 52f;

        public Vector2 Value { get; private set; }
        public event Action<Vector2> OnValueChanged;

        private RectTransform _bg;
        private int _activePointerId = int.MinValue;

        private void Awake()
        {
            _bg = GetComponent<RectTransform>();
        }

        public void Configure(RectTransform handleRt, float maxRadius = 52f)
        {
            handle = handleRt;
            radius = maxRadius;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_activePointerId != int.MinValue) return;
            _activePointerId = eventData.pointerId;
            UpdateStick(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId) return;
            UpdateStick(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId) return;
            ResetStick();
        }

        private void OnApplicationFocus(bool focused) { if (!focused) ResetStick(); }
        private void OnApplicationPause(bool paused) { if (paused) ResetStick(); }
        private void OnDisable() => ResetStick();

        private void ResetStick()
        {
            _activePointerId = int.MinValue;
            Value = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            OnValueChanged?.Invoke(Value);
        }

        private void UpdateStick(PointerEventData eventData)
        {
            if (_bg == null) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_bg, eventData.position, eventData.pressEventCamera, out Vector2 local))
            {
                return;
            }
            Vector2 clamped = Vector2.ClampMagnitude(local, radius);
            if (handle != null) handle.anchoredPosition = clamped;
            Value = clamped / Mathf.Max(1f, radius);
            OnValueChanged?.Invoke(Value);
        }
    }
}
