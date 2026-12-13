using UnityEditor;

namespace ProjectFreedom.Editor
{
    // Source MP3s stay intact in Git. Decode on demand on both targets.
    public sealed class HorizonImports : AssetPostprocessor
    {
        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith("Assets/Game/Resources/Score/")) return;
            var a = (AudioImporter)assetImporter;
            a.loadInBackground = true;
            var settings = a.defaultSampleSettings;
            settings.loadType = UnityEngine.AudioClipLoadType.Streaming;
            settings.compressionFormat = UnityEngine.AudioCompressionFormat.Vorbis;
            settings.quality = .65f;
            a.defaultSampleSettings = settings;
        }

        private void OnPreprocessTexture()
        {
            if (assetPath != "Assets/Game/Resources/SunsetValley.png") return;
            var t = (TextureImporter)assetImporter;
            t.mipmapEnabled = false;
            t.npotScale = TextureImporterNPOTScale.None;
            t.maxTextureSize = 2048;
            t.textureCompression = TextureImporterCompression.CompressedHQ;
            t.isReadable = false;
        }
    }
}
