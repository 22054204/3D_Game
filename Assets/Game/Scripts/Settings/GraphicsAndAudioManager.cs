using ProjectFreedom.Core;
using UnityEngine.SceneManagement;
using ProjectFreedom.Audio;
using ProjectFreedom.Domain;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ProjectFreedom.Settings
{
    public class GraphicsAndAudioManager : MonoBehaviour
    {
        private readonly ProceduralAudioBank _audioBank = new ProceduralAudioBank();
        private AudioSource _sfxSource;
        private AudioSource _title, _drive, _combat, _vehicle, _ambience;
        private GameSettingsData _currentSettings;
        private float _crossfade, _fadeIn, _duck = 1;
        private string _district;
        private float _nextZone;
        private bool _world, _playing, _arena;
        public AudioSource MenuMusic => _title;
        public AudioSource WorldMusic => _drive;
        public float VehicleGain => _currentSettings == null ? 0 : _currentSettings.vehicleVolume * _currentSettings.sfxVolume;

        private AudioSource Channel(AudioClip clip = null)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            source.clip = clip;
            source.loop = clip != null;
            source.volume = 0;
            return source;
        }

        public void Initialize()
        {
            if (_title != null) return;
            _sfxSource = Channel();
            _combat = Channel();
            _vehicle = Channel();
            _ambience = Channel();
            _title = Channel(Resources.Load<AudioClip>("Score/ElectricDreams"));
            _drive = Channel(Resources.Load<AudioClip>("Score/TwilightEcho"));
            SceneManager.sceneLoaded += OnScene;
            OnScene(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        private void OnDestroy() => SceneManager.sceneLoaded -= OnScene;

        private void OnScene(Scene scene, LoadSceneMode mode)
        {
            _world = scene.name == GameManager.SceneOpenWorld;
            _arena = scene.name == GameManager.SceneCombatArena;
            _playing = _world || _arena || scene.name == GameManager.SceneRacingArena;
            _nextZone = 0;
            _district = null;
            if (!_playing) _ambience.Stop();
            if (_currentSettings != null) ApplySettings(_currentSettings);
        }

        private static void Mix(AudioSource source, float gain, bool required)
        {
            if (!source.clip) return;
            if (required && !source.isPlaying)
            {
                if (source.time > 0) source.UnPause();
                if (!source.isPlaying) source.Play();
            }
            if (!required && source.isPlaying) source.Pause();
            // Fade the original tails and attacks at the loop boundary.
            float edge = Mathf.Min(source.time, source.clip.length - source.time);
            source.volume = gain * Mathf.Clamp01(edge * 2.5f);
        }

        private void Update()
        {
            if (_currentSettings == null || _title == null) return;
            var dt = Time.unscaledDeltaTime;
            _fadeIn = Mathf.MoveTowards(_fadeIn,1,dt/1.45f);
            _crossfade = Mathf.MoveTowards(_crossfade,_playing ? 1 : 0,dt/1.6f);
            float level = GameManager.Instance?.State == GameState.Paused ? .33f : _arena ? .66f : 1;
            _duck = Mathf.MoveTowards(_duck,level,dt*2);
            float gain = _currentSettings.musicVolume * .72f * _fadeIn * _duck;
            Mix(_title, gain * (1-_crossfade), _crossfade < 1);
            Mix(_drive, gain * _crossfade, _crossfade > 0);
            if (!_playing) return;
            if (Time.unscaledTime >= _nextZone)
            {
                _nextZone = Time.unscaledTime + .6f;
                var cam = UnityEngine.Camera.main;
                var p = cam ? cam.transform.position : Vector3.zero;
                string zone = _arena ? "mill" : !_world ? "breeze" :
                    p.z > 62 ? (p.x < -55 ? "city" : p.x > 55 ? "mill" : "breeze") :
                    p.z < -62 && p.x > 55 ? "mesa" : "grove";
                if (_district != zone)
                {
                    _district = zone;
                    _ambience.clip = GetClip(zone);
                    _ambience.loop = true;
                    _ambience.volume = 0;
                    _ambience.Play();
                }
            }
            _ambience.volume = Mathf.MoveTowards(_ambience.volume,
                _currentSettings.sfxVolume * _currentSettings.ambienceVolume * _duck, dt*.5f);
        }

        private void OnApplicationPause(bool paused)
        {
            AudioListener.pause = paused;
        }

        public void MixVolumes(GameSettingsData settings)
        {
            _currentSettings = settings;
            AudioListener.volume = settings.muted ? 0 : settings.masterVolume;
            _sfxSource.volume = settings.sfxVolume;
            _combat.volume = settings.sfxVolume * settings.combatVolume;
            _vehicle.volume = VehicleGain;
        }

        public AudioClip GetClip(string clipId) => _audioBank.GetClip(clipId);

        public void PlaySfx(string clipId, float volumeScale = 1f)
        {
            if (_currentSettings == null || _currentSettings.muted) return;
            var source = clipId.StartsWith("blaster") || clipId == "reload" || clipId == "hit_spark" ? _combat :
                clipId.StartsWith("car_") ? _vehicle : _sfxSource;
            source.PlayOneShot(GetClip(clipId), Mathf.Clamp01(volumeScale));
        }

        public void ApplySettings(GameSettingsData settings, bool applyResolution = false)
        {
            if (settings == null) return;
            settings.Sanitize();
            _currentSettings = settings;

            int qIndex = Mathf.Clamp((int)settings.qualityPreset, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
            QualitySettings.SetQualityLevel(qIndex, true);

            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
            {
                urp.renderScale = settings.renderScale;
                urp.shadowDistance = settings.shadowsEnabled ? QualityRecommendation.GetPresetParams(settings.qualityPreset).shadowDistance : 0f;
                urp.msaaSampleCount = settings.antiAliasing ? (settings.qualityPreset == QualityPresetLevel.High ? 4 : 2) : 1;
            }

            QualitySettings.shadows = settings.shadowsEnabled ? UnityEngine.ShadowQuality.All : UnityEngine.ShadowQuality.Disable;
            QualitySettings.vSyncCount = settings.vSync ? 1 : 0;
            Application.targetFrameRate = settings.vSync ? -1 : settings.targetFps;

            if (applyResolution && !Application.isEditor && !Application.isMobilePlatform)
            {
                var mode = settings.fullscreenMode switch
                {
                    0 => FullScreenMode.Windowed,
                    2 => FullScreenMode.FullScreenWindow,
                    _ => FullScreenMode.ExclusiveFullScreen
                };
                Screen.SetResolution(settings.resolutionWidth, settings.resolutionHeight, mode);
            }

            var cam = UnityEngine.Camera.main;
            if (cam != null)
            {
                cam.farClipPlane = settings.viewDistance;
                cam.fieldOfView = settings.fov;
                var camData = cam.GetUniversalAdditionalCameraData();
                if (camData != null)
                {
                    camData.antialiasing = settings.antiAliasing ? AntialiasingMode.FastApproximateAntialiasing : AntialiasingMode.None;
                    camData.renderPostProcessing = settings.bloomEnabled || settings.motionBlurEnabled;
                }
            }

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(.77f,.723f,.683f);
            RenderSettings.fogStartDistance = settings.viewDistance * 0.55f;
            RenderSettings.fogEndDistance = settings.viewDistance * 0.96f;

            MixVolumes(settings);
        }
    }
}
