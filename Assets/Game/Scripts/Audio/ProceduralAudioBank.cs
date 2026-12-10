using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProjectFreedom.Audio
{
    /// <summary>
    /// Generates clean synthesized SFX and ambient clips at runtime so the game has
    /// full offline audio feedback without relying on external copyrighted soundtracks.
    /// </summary>
    public class ProceduralAudioBank
    {
        private readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();

        public AudioClip GetClip(string id)
        {
            if (_clips.TryGetValue(id, out var existing) && existing != null) return existing;

            AudioClip created = id switch
            {
                "ui_click" => CreateTone("ui_click", 660f, 880f, 0.06f, 0.22f, false),
                "blaster_std" => CreateSweep("blaster_std", 920f, 240f, 0.14f, 0.30f),
                "blaster_rapid" => CreateSweep("blaster_rapid", 1180f, 380f, 0.09f, 0.24f),
                "blaster_prec" => CreateSweep("blaster_prec", 1480f, 180f, 0.22f, 0.35f),
                "reload" => CreateTone("reload", 420f, 620f, 0.18f, 0.20f, false),
                "hit_spark" => CreateNoiseBurst("hit_spark", 0.08f, 0.25f),
                "checkpoint" => CreateTone("checkpoint", 587f, 880f, 0.18f, 0.28f, false),
                "countdown" => CreateTone("countdown", 440f, 440f, 0.14f, 0.25f, false),
                "countdown_go" => CreateTone("countdown_go", 880f, 1046f, 0.28f, 0.35f, false),
                "victory" => CreateArpeggio("victory", new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.11f, 0.30f),
                "engine_hum" => CreateEngineLoop("engine_hum", 65f, 1.0f, 0.18f),
                "ambient_wind" => CreateAmbientPad("ambient_wind", 4.0f, 0.08f),
                _ => CreateTone("fallback", 440f, 440f, 0.08f, 0.15f, false)
            };

            _clips[id] = created;
            return created;
        }

        private static AudioClip CreateTone(string name, float f0, float f1, float duration, float amp, bool loop)
        {
            const int sr = 22050;
            int samples = Mathf.Max(1, Mathf.RoundToInt(sr * duration));
            var data = new float[samples];
            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float freq = Mathf.Lerp(f0, f1, t);
                phase += 2f * Mathf.PI * freq / sr;
                float env = loop ? 1f : (1f - t);
                data[i] = Mathf.Sin(phase) * amp * env;
            }
            var clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateSweep(string name, float f0, float f1, float duration, float amp)
        {
            const int sr = 22050;
            int samples = Mathf.Max(1, Mathf.RoundToInt(sr * duration));
            var data = new float[samples];
            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float freq = Mathf.Lerp(f0, f1, Mathf.Sqrt(t));
                phase += 2f * Mathf.PI * freq / sr;
                float env = Mathf.Pow(1f - t, 1.5f);
                float wave = Mathf.Sign(Mathf.Sin(phase)) * 0.35f + Mathf.Sin(phase) * 0.65f;
                data[i] = wave * amp * env;
            }
            var clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateNoiseBurst(string name, float duration, float amp)
        {
            const int sr = 22050;
            int samples = Mathf.Max(1, Mathf.RoundToInt(sr * duration));
            var data = new float[samples];
            uint state = 1337u;
            for (int i = 0; i < samples; i++)
            {
                state = state * 1664525u + 1013904223u;
                float r = ((state & 0xFFFF) / 32768f) - 1f;
                float env = 1f - ((float)i / samples);
                data[i] = r * amp * env;
            }
            var clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateArpeggio(string name, float[] freqs, float noteDur, float amp)
        {
            const int sr = 22050;
            int perNote = Mathf.RoundToInt(sr * noteDur);
            var data = new float[perNote * freqs.Length];
            for (int n = 0; n < freqs.Length; n++)
            {
                float phase = 0f;
                for (int i = 0; i < perNote; i++)
                {
                    float t = (float)i / perNote;
                    phase += 2f * Mathf.PI * freqs[n] / sr;
                    float env = Mathf.Sin(t * Mathf.PI);
                    data[n * perNote + i] = Mathf.Sin(phase) * amp * env;
                }
            }
            var clip = AudioClip.Create(name, data.Length, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateEngineLoop(string name, float baseFreq, float duration, float amp)
        {
            const int sr = 22050;
            int samples = Mathf.RoundToInt(sr * duration);
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sr;
                float s1 = Mathf.Sin(2f * Mathf.PI * baseFreq * t);
                float s2 = Mathf.Sin(2f * Mathf.PI * baseFreq * 2f * t) * 0.45f;
                float s3 = Mathf.Sin(2f * Mathf.PI * baseFreq * 3f * t) * 0.20f;
                data[i] = (s1 + s2 + s3) * amp * 0.6f;
            }
            var clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateAmbientPad(string name, float duration, float amp)
        {
            const int sr = 22050;
            int samples = Mathf.RoundToInt(sr * duration);
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sr;
                float c1 = Mathf.Sin(2f * Mathf.PI * 110f * t);
                float c2 = Mathf.Sin(2f * Mathf.PI * 164.81f * t) * 0.6f;
                float lfo = 0.7f + 0.3f * Mathf.Sin(2f * Mathf.PI * 0.25f * t);
                data[i] = (c1 + c2) * amp * 0.5f * lfo;
            }
            var clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
