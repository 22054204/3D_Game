using ProjectFreedom.Input;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ProjectFreedom.UI
{
    public class TouchLookPad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private int _pointerId = int.MinValue;
        private Vector2 _lastPos;

        private void OnApplicationFocus(bool focused) { if (!focused) OnDisable(); }
        private void OnApplicationPause(bool paused) { if (paused) OnDisable(); }
        private void OnDisable() => _pointerId = int.MinValue;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_pointerId != int.MinValue) return;
            _pointerId = eventData.pointerId;
            _lastPos = eventData.position;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != _pointerId) return;
            Vector2 delta = eventData.position - _lastPos;
            _lastPos = eventData.position;
            InputManager.Instance?.AddTouchLookDelta(delta);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != _pointerId) return;
            _pointerId = int.MinValue;
        }
    }
}
