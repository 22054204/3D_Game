using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectFreedom.UI
{
    // Each control owns one contact. Other fingers cannot steal or release it.
    public sealed class HoldPad : MonoBehaviour, IPointerDownHandler, IPointerUpHandler,
        IPointerExitHandler, ICancelHandler
    {
        private int? _owner;
        private Action<bool> _changed;
        private Image _plate;
        private Color _rest, _active;

        internal void Configure(Color tint, float opacity, Action<bool> changed)
        {
            _changed=changed;
            _plate=GetComponent<Image>();
            _rest=Color.Lerp(new Color(.035f,.08f,.14f),tint,.19f);
            _rest.a=opacity*.85f;
            _active=tint;
            _active.a=Mathf.Min(1,opacity+.22f);
            _plate.color=_rest;
            var rim=gameObject.AddComponent<Outline>();
            rim.effectColor=new Color(tint.r,tint.g,tint.b,.85f);
            rim.effectDistance=new Vector2(1.5f,-1.5f);
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (_owner.HasValue) return;
            _owner=e.pointerId;
            _plate.color=_active;
            _changed(true);
        }

        public void OnPointerUp(PointerEventData e) { if (_owner==e.pointerId) Release(); }
        public void OnPointerExit(PointerEventData e) => OnPointerUp(e);
        public void OnCancel(BaseEventData e) => Release();
        private void OnDisable() => Release();
        private void OnApplicationFocus(bool focused) { if (!focused) Release(); }
        private void OnApplicationPause(bool paused) { if (paused) Release(); }

        private void Release()
        {
            if (!_owner.HasValue) return;
            _owner=null;
            if (_plate) _plate.color=_rest;
            _changed(false);
        }
    }
}
