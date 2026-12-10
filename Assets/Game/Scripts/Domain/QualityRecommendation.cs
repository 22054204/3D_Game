using System;

namespace ProjectFreedom.Domain
{
    public struct QualityPresetParams
    {
        public QualityPresetLevel preset;
        public float renderScale;
        public int targetFps;
        public bool shadowsEnabled;
        public float shadowDistance;
        public bool antiAliasing;
        public bool bloomEnabled;
        public float viewDistance;
        public float vegetationDensity;
        public float particleMultiplier;
    }

    public static class QualityRecommendation
    {
        public static QualityPresetLevel RecommendPreset(string gpuName, int systemMemoryMb)
        {
            string lower = (gpuName ?? string.Empty).ToLowerInvariant();
            if (lower.Contains("iris") || lower.Contains("uhd") || lower.Contains("hd graphics")
                || lower.Contains("mali") || lower.Contains("adreno 6") || systemMemoryMb < 6000)
            {
                return QualityPresetLevel.Low;
            }
            if (lower.Contains("rtx") || lower.Contains("rx 6") || lower.Contains("rx 7") || lower.Contains("apple m"))
            {
                return QualityPresetLevel.High;
            }
            return QualityPresetLevel.Medium;
        }

        public static QualityPresetParams GetPresetParams(QualityPresetLevel level)
        {
            switch (level)
            {
                case QualityPresetLevel.High:
                    return new QualityPresetParams
                    {
                        preset = QualityPresetLevel.High,
                        renderScale = 1.0f,
                        targetFps = 60,
                        shadowsEnabled = true,
                        shadowDistance = 90f,
                        antiAliasing = true,
                        bloomEnabled = true,
                        viewDistance = 420f,
                        vegetationDensity = 1.0f,
                        particleMultiplier = 1.0f
                    };
                case QualityPresetLevel.Medium:
                    return new QualityPresetParams
                    {
                        preset = QualityPresetLevel.Medium,
                        renderScale = 0.85f,
                        targetFps = 60,
                        shadowsEnabled = true,
                        shadowDistance = 55f,
                        antiAliasing = true,
                        bloomEnabled = false,
                        viewDistance = 300f,
                        vegetationDensity = 0.65f,
                        particleMultiplier = 0.7f
                    };
                default:
                    return new QualityPresetParams
                    {
                        preset = QualityPresetLevel.Low,
                        renderScale = 0.7f,
                        targetFps = 30,
                        shadowsEnabled = false,
                        shadowDistance = 25f,
                        antiAliasing = false,
                        bloomEnabled = false,
                        viewDistance = 200f,
                        vegetationDensity = 0.35f,
                        particleMultiplier = 0.4f
                    };
            }
        }
    }
}
