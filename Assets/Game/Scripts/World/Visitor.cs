using ProjectFreedom.Player;
using UnityEngine;

namespace ProjectFreedom.World
{
    public sealed class Visitor : MonoBehaviour
    {
        private Rigidbody _body;
        private Traveller _walker;
        private Vector3 _origin, _axis, _refuge;
        private float _along, _length, _step = 1, _wait;
        private float _speed;
        public bool Yielding { get; private set; }

        internal void Begin(Traveller walker, int index)
        {
            _walker = walker;
            _origin = index < 2 ? new Vector3(index==0 ? -10 : 10,.06f,1)
                : new Vector3(-181,.05f,91+(index-2)*2f);
            _length = index < 2 ? 23 : 98;
            _axis = index < 2 ? Vector3.forward : Vector3.right;
            _along = index * 9;
            transform.position = _origin + _along * _axis;
            var shape = gameObject.AddComponent<CapsuleCollider>();
            shape.height = 1.84f;
            shape.center = Vector3.up * .92f;
            shape.radius = .34f;
            _body = gameObject.AddComponent<Rigidbody>();
            _body.isKinematic = true;
            _body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void Update() => _walker.Pose(_speed, true);

        private bool Clear(Vector3 from, Vector3 delta)
        {
            return !Physics.CapsuleCast(from + Vector3.up*.42f, from + Vector3.up*1.44f,
                .32f, delta.normalized, delta.magnitude+.08f, ~0, QueryTriggerInteraction.Ignore);
        }

        internal void Walk(Rigidbody driver)
        {
            Vector3 here = _body.position;
            Vector3 lane = _origin + _axis * _along;
            Vector3 next = lane;
            if (driver)
            {
                Vector3 gap = lane - driver.position;
                gap.y = 0;
                Vector3 v = driver.linearVelocity;
                v.y = 0;
                float t = Mathf.Clamp(Vector3.Dot(gap,v) / Mathf.Max(.01f,v.sqrMagnitude),0,.95f);
                Vector3 nearest = gap - t*v;
                if (nearest.sqrMagnitude < 12f)
                {
                    if (!Yielding)
                    {
                        Vector3 side = Vector3.Cross(Vector3.up, v.sqrMagnitude > 1 ? v.normalized : driver.transform.forward);
                        if (Vector3.Dot(side,gap) < 0) side = -side;
                        Vector3 shift = side * 3.3f;
                        if (!Clear(here,shift)) shift = -shift;
                        _refuge = Clear(here,shift) ? here + shift : here;
                        Yielding = true;
                    }
                    _wait = Time.time + 1f;
                }
            }
            if (Yielding)
            {
                if (Time.time < _wait) next = _refuge;
                else if ((here-lane).sqrMagnitude < .003f) Yielding = false;
            }
            else if ((here-lane).sqrMagnitude < .003f)
            {
                _along = Mathf.Clamp(_along + 1.47f*_step*Time.fixedDeltaTime,0,_length);
                if (_along == 0 || _along == _length) _step = -_step;
                next = _origin + _axis * _along;
            }

            var move = Vector3.ClampMagnitude(next-here,(Yielding ? 5.8f : 1.47f)*Time.fixedDeltaTime);
            _speed = 0;
            if (move.sqrMagnitude < .000001f || !Clear(here,move)) return;
            _body.MovePosition(here+move);
            _body.MoveRotation(Quaternion.RotateTowards(_body.rotation,Quaternion.LookRotation(move),540*Time.fixedDeltaTime));
            _speed = move.magnitude / Time.fixedDeltaTime;
        }
    }
}
