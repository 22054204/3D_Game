using UnityEngine;
using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Vehicles;
using static ProjectFreedom.World.Forms;

namespace ProjectFreedom.World
{
    // Traffic shares chassis mass and body dimensions with the garage. The motor applies
    // limited acceleration and gives the contact solver control after a crash.
    public sealed class StreetCar : MonoBehaviour
    {
        private Rigidbody _body;
        private PlazaSignals _signal;
        private MeshRenderer[] _beams;
        private float _visualCheck;
        public bool AtSignal { get; private set; }
        public string Model => _model.Model;
        private Coachwork _model;
        private Vector3[] _route;
        private int _leg;
        private float _cruise, _length, _shock, _roll, _probeAt, _clearance, _blocked, _reverse;
        private bool _braking;
        private static PhysicsMaterial _tyres;
        private AudioSource _engine;
        private readonly RaycastHit[] _hits=new RaycastHit[8];
        public int Turns { get; private set; }
        public bool Braking => _braking;

        internal static StreetCar Spawn(Transform root,string id,int paint,Vector3 start,Vector3[] route,float cruise)
        {
            var car=new GameObject("Commuter").AddComponent<StreetCar>();
            car.transform.SetParent(root,false);
            car.transform.SetPositionAndRotation(start,Quaternion.LookRotation(route[0]-start));
            car.Init(id,paint,route,cruise);
            return car;
        }

        private void Init(string id,int paint,Vector3[] route,float cruise)
        {
            _signal=GetComponentInParent<PlazaSignals>();
            _route=route;
            _cruise=cruise;
            var spec=GameCatalog.GetVehicleById(id);
            _model=new Coachwork(transform,id);
            _model.PaintBody(Ink(paint));
            Finish(_model.brakes,Ink(0x92272b));
            _length=spec.HalfLength;
            if (!_tyres)
                _tyres=new PhysicsMaterial("Street tyres"){dynamicFriction=.035f,staticFriction=.05f,frictionCombine=PhysicsMaterialCombine.Minimum};
            var hull=gameObject.AddComponent<BoxCollider>();
            hull.center=Vector3.up*(spec.BodyHeight*.435f);
            hull.size=new Vector3(1.9f,2*hull.center.y,2*_length);
            hull.sharedMaterial=_tyres;
            _body=gameObject.AddComponent<Rigidbody>();
            _body.mass=spec.mass;
            _body.constraints=RigidbodyConstraints.FreezeRotationX|RigidbodyConstraints.FreezeRotationZ;
            _body.interpolation=RigidbodyInterpolation.Interpolate;
            _body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
            _body.angularDamping=3;
            _body.linearVelocity=transform.forward*cruise;
            _engine=gameObject.AddComponent<AudioSource>();
            _engine.spatialBlend=1;
            _engine.rolloffMode=AudioRolloffMode.Linear;
            _engine.maxDistance=32;
            _engine.loop=true;
            _engine.clip=GameManager.Instance.GraphicsAndAudio.GetClip("engine_hum");
            _engine.volume=0;
            _engine.Play();
            _beams=new MeshRenderer[2];
            for(int i=0;i<2;i++)
                _beams[i]=RoadEffects.Pool.PoolOfLight(transform,new Vector3(i==0?-.92f:.92f,.104f,5.5f),
                    3.8f,9,new Color(.99f,.85f,.64f,.106f));
        }

        private void OnCollisionEnter(Collision hit)
        {
            if (hit.contactCount==0 || Mathf.Abs(hit.GetContact(0).normal.y)>.65f) return;
            if (hit.impulse.magnitude/_body.mass>1.3f)
            {
                _shock=Time.time+.62f;
                _probeAt=0;
            }
        }

        private float Clearance(Vector3 dir,float range)
        {
            int n=Physics.BoxCastNonAlloc(_body.position+Vector3.up*.72f,new Vector3(.94f,.49f,.12f),dir,
                _hits,_body.rotation,range+_length,~0,QueryTriggerInteraction.Ignore);
            float free=range;
            for(int i=0;i<n;i++)
            {
                var hit=_hits[i];
                if (hit.rigidbody==_body || hit.normal.y>.65f) continue;
                free=Mathf.Min(free,Mathf.Max(0,hit.distance-_length));
            }
            return free;
        }

        private Vector3 LaneTarget(Vector3 p,out float pace)
        {
            Vector3 end=_route[_leg];
            Vector3 from=_route[(_leg+_route.Length-1)%_route.Length];
            Vector3 tangent=(end-from).normalized;
            float remaining=Vector3.Dot(end-p,tangent);
            if (remaining<4.2f)
            {
                _leg=(_leg+1)%_route.Length;
                Turns++;
                from=end;
                end=_route[_leg];
                tangent=(end-from).normalized;
                remaining=Vector3.Dot(end-p,tangent);
            }
            pace=remaining<13 ? 5.3f : _cruise;
            return end-tangent*Mathf.Max(0,remaining-7);
        }

        private void FixedUpdate()
        {
            float dt=Time.fixedDeltaTime;
            Vector3 p=_body.position;
            p.y=.06f;
            Vector3 forward=_body.rotation*Vector3.forward;
            Vector3 velocity=_body.linearVelocity;
            velocity.y=0;
            float speed=Vector3.Dot(velocity,forward);
            Vector3 target=LaneTarget(p,out float pace);
            if (Time.time>=_probeAt)
            {
                _probeAt=Time.time+.1f;
                _clearance=Clearance(forward,17);
            }
            float stop=_signal ? _signal.StopDistance(p,forward) : float.PositiveInfinity;
            AtSignal=stop<18;
            if (AtSignal) pace=Mathf.Min(pace,stop*1.14f);
            if (!AtSignal && _clearance<3 && Mathf.Abs(speed)<.7f)
            {
                _blocked+=dt;
                if (_blocked>3 && _blocked-dt<=3) _engine.PlayOneShot(GameManager.Instance.GraphicsAndAudio.GetClip("car_horn"),.65f);
                if (_blocked>5 && Clearance(-forward,5)>4) { _reverse=.9f; _blocked=0; }
            }
            else _blocked=0;
            float angle=Vector3.SignedAngle(forward,target-p,Vector3.up);
            pace=Mathf.Min(pace,Mathf.Max(0,(_clearance-1.6f)*1.21f));
            if (Mathf.Abs(angle)>35) pace=Mathf.Min(4,pace);
            if (_reverse>0)
            {
                _reverse-=dt;
                pace=Clearance(-forward,4)>1.5f ? -3 : 0;
            }
            bool brake=pace<speed-.8f || pace==0 || Time.time<_shock;
            if (brake!=_braking)
            {
                _braking=brake;
                Finish(_model.brakes,brake ? new Color(2,.12f,.06f) : Ink(0x92272b));
            }
            if (Time.time<_shock) return;
            float yaw=Mathf.Clamp(angle*.048f,-1.23f,1.23f)*Mathf.Clamp01(Mathf.Abs(speed)/2);
            _body.angularVelocity=Vector3.up*Mathf.MoveTowards(_body.angularVelocity.y,yaw,dt*4);
            var grip=Vector3.ClampMagnitude((forward*speed-velocity)*6,11);
            _body.AddForce(grip+forward*Mathf.Clamp((pace-speed)*3,-10,4),ForceMode.Acceleration);
        }

        private void Update()
        {
            float speed=Vector3.Dot(_body.linearVelocity,transform.forward);
            _engine.volume=GameManager.Instance.GraphicsAndAudio.VehicleGain*.24f*(Time.timeScale>0 ? 1 : 0);
            if (Time.time>=_visualCheck)
            {
                _visualCheck=Time.time+.27f;
                var camera=UnityEngine.Camera.main;
                float dist=camera ? (camera.transform.position-transform.position).sqrMagnitude : 0;
                foreach(var beam in _beams) beam.enabled=dist<42*42;
                if (_model.shell.gameObject.activeSelf!=(dist<142*142)) _model.shell.gameObject.SetActive(dist<142*142);
            }
            if (!_model.shell.gameObject.activeSelf) return;
            _engine.pitch=.74f+.039f*Mathf.Abs(speed);
            _roll+=speed*Time.deltaTime*162;
            for(int i=0;i<4;i++) _model.wheels[i].localRotation=Quaternion.Euler(_roll,i<2?_body.angularVelocity.y*18:0,0);
        }
    }
}
