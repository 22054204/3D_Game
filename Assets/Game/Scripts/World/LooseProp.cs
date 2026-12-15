using UnityEngine;

namespace ProjectFreedom.World
{
    // Anchored street furniture releases on a substantial normal impact.
    public sealed class LooseProp : MonoBehaviour
    {
        private Rigidbody _body;

        private float _threshold;
        private MeshRenderer _spill, _bulb;
        private bool _on=true;
        public bool Broken { get; private set; }
        public bool Lit => !Broken && _spill && _spill.enabled;
        internal bool Metal { get; private set; }

        internal void Anchor(Vector3 size, float threshold, float mass, bool metal, MeshRenderer bulb=null)
        {
            if (size.z == 0)
            {
                var pole=gameObject.AddComponent<CapsuleCollider>();
                pole.radius=size.x;
                pole.height=size.y;
                pole.center=Vector3.up*(size.y*.5f);
            }
            else
            {
                var box=gameObject.AddComponent<BoxCollider>();
                box.size=size;
                box.center=Vector3.up*(size.y*.5f);
            }
            _threshold=threshold;
            Metal=metal;
            _body=gameObject.AddComponent<Rigidbody>();
            _body.isKinematic=true;
            _body.interpolation=RigidbodyInterpolation.Interpolate;
            _body.mass=mass;
            _body.angularDamping=1.6f;
            _body.linearDamping=.85f;
            if (!bulb) return;
            _bulb=bulb;
            _spill=RoadEffects.Pool.PoolOfLight(transform,new Vector3(-1,.11f,0),8,7,new Color(1,.63f,.28f,.23f));
            InvokeRepeating(nameof(CheckDistance),0,.5f);
        }

        private void CheckDistance()
        {
            var cam=UnityEngine.Camera.main;
            bool glow=!ValleySky.Current || ValleySky.Current.Lamps;
            if (glow!=_on)
            {
                _on=glow;
                Forms.Finish(_bulb,glow?new Color(1.85f,1.54f,.74f):new Color(.44f,.53f,.62f));
            }
            _spill.enabled=glow && cam && (cam.transform.position-transform.position).sqrMagnitude<75*75;
        }

        internal void Impact(Vector3 normal,float speed,float mass)
        {
            if (Broken || speed*Mathf.Sqrt(Mathf.Clamp(mass/1400f,.74f,1.35f))<_threshold) return;
            Broken=true;
            if (_spill)
            {
                CancelInvoke();
                _spill.enabled=false;
                Forms.Finish(_bulb,new Color(.14f,.16f,.2f));
            }
            _body.isKinematic=false;
            _body.collisionDetectionMode=CollisionDetectionMode.Continuous;
            _body.linearVelocity=-normal*Mathf.Min(8f,speed*.39f)+Vector3.up*1.45f;
            _body.angularVelocity=Vector3.Cross(Vector3.up,-normal)*3.6f;
            RoadEffects.Pool.Fall(this);
            Destroy(gameObject,20f);
        }
    }
}
