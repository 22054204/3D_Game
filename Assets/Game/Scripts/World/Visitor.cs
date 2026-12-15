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

        private PlazaSignals _signal;
        private Collider _capsule;
        private float _rest, _fall, _fright, _stunned, _returnAt, _scan;
        private bool _crosswalk, _bench;
        private readonly Collider[] _near=new Collider[10];
        public int ResidentId { get; private set; }
        public bool Crossing { get; private set; }
        public bool Sitting => _bench && !Yielding && !Down;
        public bool Down => _stunned>Time.time;
        public bool Waiting => _crosswalk && !Crossing;

        internal void Begin(Traveller walker, int index,PlazaSignals signal)
        {
            ResidentId=index;
            _walker = walker;
            _origin = index < 2 ? new Vector3(index==0 ? -10 : 10,.06f,1)
                : new Vector3(-181,.05f,91+(index-2)*2f);
            _length = index < 2 ? 23 : 98;
            _axis = index < 2 ? Vector3.forward : Vector3.right;
            _along = index * 9;
            _signal=signal;
            if (index==6)
            {
                _crosswalk=true;
                _origin=new Vector3(-8.9f,.06f,-11f);
                _length=17.8f;
                _along=0;
            }
            if (index==7)
            {
                _bench=true;
                _origin=new Vector3(-17,.04f,20.86f);
                _along=0;
                transform.forward=Vector3.back;
            }
            if (index>=8)
            {
                _origin=new Vector3(index==8 ? -9.93f : 9.93f,.06f,73);
                _axis=Vector3.forward;
                _along=index==8 ? 7 : 19;
                _length=26;
            }
            if (index==10)
            {
                _origin=new Vector3(-23,.06f,-15);
                _axis=Vector3.right;
                _length=8;
                _along=3;
                var badge=new Forms();
                badge.Box(0,0,0,.079f,.094f,.03f,0xf9bd35);
                badge.Bake(_walker.transform.Find("Pelvis").GetChild(0),"Badge",new Vector3(-.092f,.345f,.166f));
            }
            transform.position = _origin + _along * _axis;
            var shape = gameObject.AddComponent<CapsuleCollider>();
            _capsule=shape;
            shape.height = 1.84f;
            shape.center = Vector3.up * .92f;
            shape.radius = .34f;
            _body = gameObject.AddComponent<Rigidbody>();
            _body.isKinematic = true;
            _body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void Update()
        {
            _rest=Mathf.MoveTowards(_rest,Sitting?1:0,3*Time.deltaTime);
            _fall=Mathf.MoveTowards(_fall,Down?1:0,Time.deltaTime*(Down?4:1.55f));
            _fright=Mathf.MoveTowards(_fright,_returnAt>Time.time && !Down ? 1:0,Time.deltaTime*6);
            if (_rest+_fall+_fright>.001f) _walker.Rest(_rest,_fall,_fright);
            else _walker.Pose(_speed,true);
        }

        internal void Alarm(Vector3 source,float strength)
        {
            Vector3 away=_body.position-source;
            away.y=0;
            if (Down || away.sqrMagnitude>strength*strength) return;
            if (_bench) LeaveBench();
            _returnAt=Time.time+.38f;
            _wait=Time.time+2.35f;
            Vector3 shift=away.sqrMagnitude<.02f ? -transform.forward : away.normalized;
            if (_crosswalk) shift=_body.position.x<0 ? Vector3.left : Vector3.right;
            shift*=3.65f;
            _refuge=Clear(_body.position,shift) ? _body.position+shift : _body.position;
            Yielding=true;
        }

        private void LeaveBench()
        {
            _bench=false;
            _origin=new Vector3(-22,.06f,18);
            _length=11;
            _along=5;
        }

        private void OnCollisionEnter(Collision hit)
        {
            if (!hit.rigidbody || hit.contactCount==0 || Down) return;
            float strike=Mathf.Abs(Vector3.Dot(hit.relativeVelocity,hit.GetContact(0).normal));
            if (strike<2) return;
            Alarm(hit.rigidbody.position,6);
            if (strike<7) return;
            _stunned=Time.time+Mathf.Min(4.5f,1.35f+strike*.1f);
            _capsule.isTrigger=true;
            _wait=_stunned+1.3f;
        }

        private Rigidbody Risk(Rigidbody car,Vector3 here)
        {
            if (car && (here-car.position).sqrMagnitude<15*15) return car;
            if (_scan>Time.time) return null;
            _scan=Time.time+.14f;
            int n=Physics.OverlapSphereNonAlloc(here,13,_near,~0,QueryTriggerInteraction.Ignore);
            for (int i=0;i<n;i++)
            {
                var body=_near[i].attachedRigidbody;
                if (body && body!=_body && body.TryGetComponent<StreetCar>(out _) &&
                    Vector3.Dot(here-body.position,body.linearVelocity)>0) return body;
            }
            return null;
        }

        private bool Clear(Vector3 from, Vector3 delta)
        {
            return !Physics.CapsuleCast(from + Vector3.up*.42f, from + Vector3.up*1.44f,
                .32f, delta.normalized, delta.magnitude+.08f, ~0, QueryTriggerInteraction.Ignore);
        }

        internal void Walk(Rigidbody driver)
        {
            Vector3 here = _body.position;
            if (Down) return;
            if (_capsule.isTrigger)
            {
                if (Physics.CheckCapsule(here+Vector3.up*.39f,here+Vector3.up*1.46f,.34f,~0,QueryTriggerInteraction.Ignore))
                {
                    _stunned=Time.time+.4f;
                    return;
                }
                _capsule.isTrigger=false;
            }
            driver=Risk(driver,here);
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
                        if (_bench) LeaveBench();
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
            if (Sitting || Time.time<_returnAt) { _speed=0; return; }
            if (Waiting && !Yielding)
            {
                if (!_signal.CanStartCrossing) { _speed=0; return; }
                Crossing=true;
            }
            float walk=Crossing?2.45f:1.47f;
            if (Yielding)
            {
                if (Time.time < _wait) next = _refuge;
                else if ((here-lane).sqrMagnitude < .003f) Yielding = false;
            }
            else if ((here-lane).sqrMagnitude < .003f)
            {
                _along = Mathf.Clamp(_along + walk*_step*Time.fixedDeltaTime,0,_length);
                if (_along == 0 || _along == _length)
                {
                    _step=-_step;
                    Crossing=false;
                }
                next = _origin + _axis * _along;
            }

            var move = Vector3.ClampMagnitude(next-here,(Yielding ? 5.8f : walk)*Time.fixedDeltaTime);
            _speed = 0;
            if (move.sqrMagnitude < .000001f || !Clear(here,move)) return;
            _body.MovePosition(here+move);
            _body.MoveRotation(Quaternion.RotateTowards(_body.rotation,Quaternion.LookRotation(move),540*Time.fixedDeltaTime));
            _speed = move.magnitude / Time.fixedDeltaTime;
        }
    }
}
