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

        private float _bay;
        private bool _pullingIn, _joining;
        public bool Parked { get; private set; }

        internal void UseEveningBay(float x)
        {
            _bay=x;
            var b=new Forms();
            b.Box(x,.098f,-9.25f,29,.018f,4.52f,0x535967);
            b.Box(x,.115f,-11.4f,29,.012f,.114f,Architecture.Cream);
            for (int i=-1;i<=1;i+=2)
            {
                b.Box(x+i*3.7f,.114f,-9.64f,.12f,.012f,3.38f,Architecture.Mark);
                b.Box(x+i*3.21f,.114f,-7.95f,1.08f,.012f,.12f,Architecture.Mark);
                b.Box(x+i*14.5f,.114f,-9.33f,.12f,.012f,4.35f,Architecture.Cream);
            }
            b.Bake(transform.parent,"West avenue lay-by");
        }

        // Two evening commuters take a turn off the western avenue. Never
        // change transforms to adjust density, including when outside the view.
        private Vector3 BayTarget(Vector3 p,Vector3 lane,ref float pace)
        {
            float hour=ValleySky.Current.Hour;
            bool quiet=hour>=20 || hour<6;
            float offset=p.x-_bay;
            if (!_pullingIn && !_joining && !Parked && quiet && offset>=-18 && offset<-15 &&
                Mathf.Abs(p.z+3)<1.5f && transform.forward.x>.88f &&
                !Physics.CheckBox(new Vector3(_bay,.84f,-9.4f),new Vector3(3.9f,.65f,1.72f),
                    Quaternion.identity,~0,QueryTriggerInteraction.Ignore))
                _pullingIn=true;
            if (Parked)
            {
                bool leave=!quiet || Mathf.Abs(offset)>3 || Mathf.Abs(p.z+9.4f)>2;
                if (leave && !Physics.CheckBox(new Vector3(_bay+1,.84f,-3),new Vector3(13,.65f,1.66f),
                    Quaternion.identity,~0,QueryTriggerInteraction.Ignore))
                {
                    _joining=true;
                    Parked=false;
                }
                else
                {
                    pace=0;
                    return p+transform.forward;
                }
            }
            if (_pullingIn)
            {
                float remaining=-offset;
                pace=Mathf.Min(5.5f,Mathf.Max(0,remaining*1.24f));
                if (remaining<.52f && _body.linearVelocity.sqrMagnitude<1)
                {
                    _pullingIn=false;
                    Parked=true;
                    pace=0;
                }
                return new Vector3(p.x+5,p.y,Mathf.SmoothStep(-3,-9.4f,Mathf.InverseLerp(-18,-7,offset+5)));
            }
            if (_joining)
            {
                if (offset>12 || Mathf.Abs(p.z+3)<.32f) _joining=false;
                pace=5.1f;
                return new Vector3(p.x+5,p.y,Mathf.SmoothStep(-9.4f,-3,Mathf.InverseLerp(0,11,offset+5)));
            }
            return lane;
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
            var lane=end-tangent*Mathf.Max(0,remaining-7);
            return _bay!=0 && ValleySky.Current ? BayTarget(p,lane,ref pace) : lane;
        }

        private AudioSource _siren;
        private Renderer _blue,_gold;
        private bool _pulse,_search;
        private int _alert;
        private Vector3 _goal;
        public bool Dispatched => _alert>0;
        public bool SirenActive => _siren && _siren.isPlaying;

        internal void MarkPatrol()
        {
            name="Valley Patrol";
            float roof=GameCatalog.GetVehicleById(Model).BodyHeight;
            var trim=new Forms();
            trim.Box(0,roof+.06f,0,1.31f,.1f,.26f,0x1a2535);
            for (int side=-1;side<=1;side+=2)
            {
                trim.Box(.976f*side,.73f,0,.03f,.32f,2.77f,0xe5edf1);
                trim.Box(.997f*side,.61f,0,.024f,.088f,2.75f,0xeab33c);
                trim.Box(.997f*side,.77f,.04f,.035f,.25f,.37f,0x213753);
                trim.Box(1.02f*side,.77f,.04f,.025f,.14f,.16f,0xeab33c);
            }
            trim.Bake(transform,"Valley livery");
            Renderer Lamp(float x)
            {
                trim.Box(0,0,0,.59f,.16f,.24f,Paint);
                return trim.Bake(transform,"Emergency light",new Vector3(x,roof+.18f,0)).GetComponent<Renderer>();
            }
            _blue=Lamp(-.325f);
            _gold=Lamp(.325f);
            _siren=gameObject.AddComponent<AudioSource>();
            _siren.spatialBlend=1;
            _siren.rolloffMode=AudioRolloffMode.Linear;
            _siren.maxDistance=82;
            _siren.loop=true;
            _siren.clip=GameManager.Instance.GraphicsAndAudio.GetClip("car_patrol");
            _siren.volume=0;
            StandDown();
        }

        internal bool CanSee(Transform subject)
        {
            Vector3 eye=_body.position+Vector3.up*1.35f;
            Vector3 target=subject.position+Vector3.up*1.05f;
            return !Physics.Linecast(eye,target,out var hit,~0,QueryTriggerInteraction.Ignore) ||
                hit.transform.IsChildOf(subject);
        }

        internal void Dispatch(Vector3 target,int level,bool search)
        {
            _goal=target;
            _alert=level;
            _search=search;
            if (search) { if (_siren.isPlaying) _siren.Stop(); }
            else if (!_siren.isPlaying) _siren.Play();
        }

        internal void StandDown()
        {
            _alert=0;
            _siren.Stop();
            Finish(_blue,Ink(0x206ba0));
            Finish(_gold,Ink(0xd38c24));
            // Rejoin the nearest road without teleporting the patrol.
            float best=float.MaxValue;
            for (int i=0;i<_route.Length;i++)
            {
                var a=_route[(i+_route.Length-1)%_route.Length];
                var leg=_route[i]-a;
                var along=Mathf.Clamp01(Vector3.Dot(_body.position-a,leg)/leg.sqrMagnitude);
                float gap=(_body.position-a-leg*along).sqrMagnitude;
                if (gap<best) { best=gap; _leg=i; }
            }
        }

        private Vector3 Follow(Vector3 p,out float pace)
        {
            if (_alert==0) return LaneTarget(p,out pace);
            Vector3 target=_goal;
            if (_search)
            {
                float phase=Time.time*.5f+(_length>2.12f?Mathf.PI:0);
                target+=new Vector3(Mathf.Sin(phase),0,Mathf.Cos(phase))*9;
            }
            target.y=p.y;
            float distance=(target-p).magnitude;
            pace=_search ? 5 : Mathf.Min(12+4*_alert,Mathf.Max(0,(distance-4.9f)*1.24f));
            // Steer around occupied space instead of pushing a stationary obstruction.
            if (_clearance<7 && distance>10)
            {
                Vector3 side=_body.rotation*Vector3.right;
                if (Clearance(side,7)>5) target=p+side*7+transform.forward*2;
                else if (Clearance(-side,7)>5) target=p-side*7+transform.forward*2;
            }
            return target;
        }

        private void UpdateSiren()
        {
            _siren.volume=Time.timeScale>0 ? GameManager.Instance.GraphicsAndAudio.VehicleGain*.48f : 0;
            bool next=Mathf.Repeat(Time.time,1.12f)<.56f;
            if (_pulse==next) return;
            _pulse=next;
            Finish(_blue,next?new Color(.14f,.8f,2.6f):Ink(0x185287));
            Finish(_gold,next?Ink(0xb67820):new Color(2.4f,1.31f,.17f));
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
            Vector3 target=Follow(p,out float pace);
            if (Time.time>=_probeAt)
            {
                _probeAt=Time.time+.1f;
                _clearance=Clearance(forward,17);
            }
            float stop=_signal && !Dispatched ? _signal.StopDistance(p,forward) : float.PositiveInfinity;
            AtSignal=stop<18;
            if (AtSignal) pace=Mathf.Min(pace,stop*1.14f);
            if (!AtSignal && !Parked && _clearance<3 && Mathf.Abs(speed)<.7f)
            {
                _blocked+=dt;
                if (_blocked>3 && _blocked-dt<=3) _engine.PlayOneShot(GameManager.Instance.GraphicsAndAudio.GetClip("car_horn"),.65f);
                if (_blocked>5 && Clearance(-forward,5)>4) { _reverse=.9f; _blocked=0; }
            }
            else _blocked=0;
            float angle=Vector3.SignedAngle(forward,target-p,Vector3.up);
            if (!Dispatched || _clearance<16)
                pace=Mathf.Min(pace,Mathf.Max(0,(_clearance-1.6f)*1.21f));
            if (Mathf.Abs(angle)>35) pace=Mathf.Min(4,pace);
            if (_reverse>0)
            {
                _reverse-=dt;
                pace=Clearance(-forward,4)>1.5f ? -3 : 0;
            }
            bool brake=!Parked && (pace<speed-.8f || pace==0 || Time.time<_shock);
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
            if (Dispatched) UpdateSiren();
            _engine.volume=GameManager.Instance.GraphicsAndAudio.VehicleGain*.24f*(Time.timeScale>0 && !Parked ? 1 : 0);
            if (Time.time>=_visualCheck)
            {
                _visualCheck=Time.time+.27f;
                var camera=UnityEngine.Camera.main;
                float dist=camera ? (camera.transform.position-transform.position).sqrMagnitude : 0;
                foreach(var beam in _beams) beam.enabled=!Parked && dist<42*42 && ValleySky.Current && ValleySky.Current.Lamps;
                if (_model.shell.gameObject.activeSelf!=(dist<142*142)) _model.shell.gameObject.SetActive(dist<142*142);
            }
            if (!_model.shell.gameObject.activeSelf) return;
            _engine.pitch=.74f+.039f*Mathf.Abs(speed);
            _roll+=speed*Time.deltaTime*162;
            for(int i=0;i<4;i++) _model.wheels[i].localRotation=Quaternion.Euler(_roll,i<2?_body.angularVelocity.y*18:0,0);
        }
    }
}
