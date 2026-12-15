using UnityEngine;
using ProjectFreedom.Core;
using ProjectFreedom.Domain;

namespace ProjectFreedom.World
{
    // Scene-local pool. Hits and smoke reuse two particle buffers and the same falloff shader.
    public sealed class RoadEffects : MonoBehaviour
    {
        private static RoadEffects _active;
        private Material _material;
        private ParticleSystem _dust, _flash;
        private readonly LooseProp[] _fallen = new LooseProp[8];
        private int _slot;
        private bool _low;

        internal static RoadEffects Pool
        {
            get
            {
                if (!_active) _active = new GameObject("Street effects").AddComponent<RoadEffects>();
                return _active;
            }
        }

        private void Awake()
        {
            _low = GameManager.Instance?.CurrentSave?.settings?.qualityPreset == QualityPresetLevel.Low;
            _material = new Material(Resources.Load<Shader>("SoftLight"));
            _flash = Buffer("Sparks", _low ? 40 : 96, true);
            _dust = Buffer("Smoke", _low ? 36 : 88, false);
        }

        private void OnDestroy()
        {
            if (_active == this) _active=null;
            if (_material) Destroy(_material);
            if (_smokeMaterial) Destroy(_smokeMaterial);
        }

        private Material _smokeMaterial;

        private ParticleSystem Buffer(string label,int capacity,bool sparks)
        {
            var node=new GameObject(label);
            node.transform.SetParent(transform,false);
            var pool=node.AddComponent<ParticleSystem>();
            pool.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=pool.main;
            main.loop=true;
            main.maxParticles=capacity;
            main.simulationSpace=ParticleSystemSimulationSpace.World;
            main.gravityModifier=sparks?1.35f:-.09f;
            var shape=pool.shape;
            shape.enabled=false;
            var emission=pool.emission;
            emission.enabled=false;
            var fade=pool.colorOverLifetime;
            fade.enabled=true;
            var gradient=new Gradient();
            gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
                new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(0,1)});
            fade.color=gradient;
            var renderer=pool.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial=sparks?_material:(_smokeMaterial=new Material(Resources.Load<Shader>("SoftSmoke")));
            if (sparks)
            {
                renderer.renderMode=ParticleSystemRenderMode.Stretch;
                renderer.velocityScale=.044f;
                renderer.lengthScale=1.45f;
            }
            pool.Play();
            return pool;
        }

        internal void Fall(LooseProp prop)
        {
            if (_fallen[_slot]) Destroy(_fallen[_slot].gameObject);
            _fallen[_slot]=prop;
            _slot=(_slot+1)%_fallen.Length;
        }

        internal void Puff(Vector3 p,bool smoke)
        {
            _dust.Emit(new ParticleSystem.EmitParams {
                position=p,velocity=Vector3.up*(smoke?1.7f:.85f)+Random.insideUnitSphere*.64f,
                startLifetime=smoke?1.48f:.72f,startSize=smoke?.91f:.56f,
                startColor=smoke?new Color(.13f,.15f,.19f,.78f):new Color(.81f,.61f,.42f,.76f)
            },1);
        }

        internal void Splash(Transform car,float speed)
        {
            for(int i=-1;i<=1;i+=2)
            {
                var drop=new ParticleSystem.EmitParams {
                    position=car.TransformPoint(i*.91f,.18f,Mathf.Sign(speed)*1.12f),
                    velocity=car.right*i*1.85f+Vector3.up*Mathf.Min(4,Mathf.Abs(speed)*.22f),
                    startSize=.52f,startLifetime=.36f,startColor=new Color(.65f,.91f,1,.95f)
                };
                _dust.Emit(drop,1);
            }
        }

        internal void Hit(Vector3 p,float speed,bool metal)
        {
            for(int i=0;i<(_low?4:8);i++) Puff(p+Random.insideUnitSphere*.29f,false);
            if(!metal) return;
            for(int i=0;i<(_low?7:16);i++)
            {
                Vector3 v=Random.insideUnitSphere*Mathf.Min(7,speed*.36f);
                v.y=Mathf.Abs(v.y)+.75f;
                _flash.Emit(new ParticleSystem.EmitParams {position=p,velocity=v,
                    startSize=.11f,startLifetime=.46f,startColor=new Color(1,.62f,.19f)},1);
            }
        }

        internal MeshRenderer PoolOfLight(Transform parent,Vector3 offset,float width,float length,Color tint)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name="Light spill";
            var col=go.GetComponent<Collider>();
            col.enabled=false;
            Destroy(col);
            var t=go.transform;
            t.SetParent(parent,false);
            t.localPosition=offset;
            t.localScale=new Vector3(width,length,1);
            t.localRotation=Quaternion.Euler(90,0,0);
            var r=go.GetComponent<MeshRenderer>();
            r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            r.sharedMaterial=_material;
            var properties=new MaterialPropertyBlock();
            properties.SetColor("_Tint",tint);
            r.SetPropertyBlock(properties);
            return r;
        }
    }
}
