using UnityEngine;
using ProjectFreedom.Core;
using ProjectFreedom.Domain;

namespace ProjectFreedom.World
{
    // One shared scene tint, fog bank and camera-local rain volume for all districts.
    public sealed class ValleySky : MonoBehaviour
    {
        private GameSettingsData _settings;
        private Transform _camera;
        private Light _sun;
        private float _elapsed, _next, _previousFogStart, _previousFogEnd;
        private bool _fog;
        private Color _previousColor;
        private FogMode _fogMode;
        private ParticleSystem _rain;
        private Material _drops;
        private AudioSource _weather;
        public float Hour { get; private set; }
        public float Night { get; private set; }
        public float Wet { get; private set; }
        public bool Lamps => Hour>=17 || Hour<6.4f || Wet>.52f;
        public bool Raining => Wet>.08f;
        public static ValleySky Current { get; private set; }

        private void Awake()
        {
            Current=this;
            _settings=GameManager.Instance.CurrentSave.settings;
            _fog=RenderSettings.fog;
            _fogMode=RenderSettings.fogMode;
            _previousColor=RenderSettings.fogColor;
            _previousFogStart=RenderSettings.fogStartDistance;
            _previousFogEnd=RenderSettings.fogEndDistance;
            _sun=RenderSettings.sun;
            Apply();
        }

        private void OnDestroy()
        {
            if (_drops) Destroy(_drops);
            if (Current!=this) return;
            Current=null;
            Shader.SetGlobalVector("_ValleyTime",Vector4.zero);
            RenderSettings.fog=_fog;
            RenderSettings.fogMode=_fogMode;
            RenderSettings.fogColor=_previousColor;
            RenderSettings.fogStartDistance=_previousFogStart;
            RenderSettings.fogEndDistance=_previousFogEnd;
        }

        private void Update()
        {
            if (Time.timeScale==0) return;
            _elapsed+=Time.deltaTime;
            if (!_camera) _camera=UnityEngine.Camera.main?.transform;
            if (_rain && _camera) _rain.transform.position=_camera.position+_camera.forward*6+Vector3.up*9;
            if (Time.time<_next) return;
            _next=Time.time+.12f;
            Apply();
        }

        private void Apply()
        {
            Hour=_settings.cityTime switch {1=>12,2=>18,3=>23,_=>Mathf.Repeat(17.35f+_elapsed/18,24)};
            float elevation=Mathf.Cos((Hour-12)*Mathf.PI/12);
            Night=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.01f,-.46f,elevation));
            float rain=_settings.cityWeather switch
            {
                1=>0,2=>1,3=>0,_=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(.37f,.8f,-Mathf.Cos(_elapsed*.039f)))
            };
            Wet=Mathf.MoveTowards(Wet,rain,.055f);
            float mist=_settings.cityWeather==3 ? 1 : Wet*.52f;
            Shader.SetGlobalVector("_ValleyTime",new Vector4(Night,elevation,Wet,mist));
            if (_sun)
            {
                _sun.transform.rotation=Quaternion.Euler(Mathf.Lerp(13,78,Mathf.Abs(elevation)),115+Hour*9,0);
                _sun.color=Color.Lerp(new Color(1,.89f,.72f),new Color(.49f,.65f,.91f),Night);
            }
            RenderSettings.fog=true;
            RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.fogColor=Color.Lerp(Color.Lerp(new Color(.96f,.78f,.68f),new Color(.59f,.69f,.75f),mist),
                new Color(.11f,.17f,.29f),Night);
            RenderSettings.fogStartDistance=Mathf.Lerp(82,8,mist);
            RenderSettings.fogEndDistance=Mathf.Lerp(222,76,mist);
            if (Raining && !_rain) MakeRain();
            if (!_rain) return;
            var emission=_rain.emission;
            emission.rateOverTime=(_settings.qualityPreset==QualityPresetLevel.Low?155:375)*Wet;
            _weather.volume=Wet*.46f*_settings.ambienceVolume*_settings.sfxVolume;
            if (Raining && !_rain.isPlaying) { _rain.Play(); _weather.Play(); }
            if (!Raining && _rain.isPlaying) { _rain.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear); _weather.Stop(); }
        }

        private void MakeRain()
        {
            var node=new GameObject("Local rain");
            node.transform.SetParent(transform,false);
            if (_camera) node.transform.position=_camera.position+Vector3.up*9;
            _rain=node.AddComponent<ParticleSystem>();
            _rain.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=_rain.main;
            main.simulationSpace=ParticleSystemSimulationSpace.World;
            main.maxParticles=_settings.qualityPreset==QualityPresetLevel.Low ? 135 : 330;
            main.startSize=.048f;
            main.startLifetime=.74f;
            main.startSpeed=0;
            main.startColor=new Color(.74f,.85f,1,.54f);
            var velocity=_rain.velocityOverLifetime;
            velocity.enabled=true;
            velocity.y=-18;
            velocity.x=2;
            var shape=_rain.shape;
            shape.shapeType=ParticleSystemShapeType.Box;
            shape.scale=new Vector3(19,.35f,22);
            var renderer=node.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode=ParticleSystemRenderMode.Stretch;
            renderer.lengthScale=1.5f;
            renderer.velocityScale=.038f;
            _drops=new Material(Resources.Load<Shader>("SoftLight"));
            renderer.sharedMaterial=_drops;
            _weather=node.AddComponent<AudioSource>();
            _weather.clip=GameManager.Instance.GraphicsAndAudio.GetClip("rain");
            _weather.loop=true;
        }
    }
}
