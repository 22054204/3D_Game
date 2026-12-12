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
        private AudioSource _musicSource;
        private AudioSource _ambienceSource;
        private GameSettingsData _currentSettings;

        public void Initialize()
        {
            if (_sfxSource == null)
            {
                _sfxSource = gameObject.AddComponent<AudioSource>();
                _sfxSource.playOnAwake = false;
                _sfxSource.spatialBlend = 0f;
            }
            if (_musicSource == null)
            {
                _musicSource = gameObject.AddComponent<AudioSource>();
                _musicSource.loop = true;
                _musicSource.spatialBlend = 0f;
                _musicSource.clip = _audioBank.GetClip("ambient_wind");
                _musicSource.Play();
            }
            if (_ambienceSource == null)
            {
                _ambienceSource = gameObject.AddComponent<AudioSource>();
                _ambienceSource.loop = true;
                _ambienceSource.spatialBlend = 0f;
            }
        }

        public AudioClip GetClip(string clipId) => _audioBank.GetClip(clipId);

        public void PlaySfx(string clipId, float volumeScale = 1f)
        {
            if (_sfxSource == null || _currentSettings == null || _currentSettings.muted) return;
            var clip = _audioBank.GetClip(clipId);
            if (clip != null)
            {
                _sfxSource.PlayOneShot(clip, Mathf.Clamp01(_currentSettings.sfxVolume * _currentSettings.masterVolume * volumeScale));
            }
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

            if (applyResolution && !Application.isMobilePlatform)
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
            RenderSettings.fogColor = new Color(0.68f, 0.80f, 0.92f);
            RenderSettings.fogStartDistance = settings.viewDistance * 0.55f;
            RenderSettings.fogEndDistance = settings.viewDistance * 0.96f;

            AudioListener.volume = settings.muted ? 0f : settings.masterVolume;
            if (_musicSource != null) _musicSource.volume = settings.musicVolume * 0.45f;
            if (_ambienceSource != null) _ambienceSource.volume = settings.ambienceVolume * 0.5f;
        }
    }
}
