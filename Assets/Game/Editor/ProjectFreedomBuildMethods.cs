using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ProjectFreedom.Editor
{
    // Runtime-created UI modules can bind simulated devices even with the native backend disabled.
    // Block both interactive editor builds and CLI releases in that configuration.
    internal sealed class InputBackendGuard : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
#if !ENABLE_INPUT_SYSTEM || ENABLE_LEGACY_INPUT_MANAGER
            throw new BuildFailedException("Set Active Input Handling to Input System Package (New) and restart Unity.");
#else
            Debug.Log($"[ProjectFreedomBuild] {report.summary.platform} uses native Input System only.");
#endif
        }
    }

    public static class ProjectFreedomBuildMethods
    {
        private static void PrepareContent()
        {
            if (!System.Environment.GetCommandLineArgs().Contains("-pf-reuse-scenes"))
            {
                ProjectFreedomProjectGenerator.GenerateAllMenu();
                return;
            }

            var expected = new[] { "Bootstrap", "MainMenu", "OpenWorld", "RacingArena", "CombatArena", "Garage" };
            if (!GetEnabledScenes().SequenceEqual(expected.Select(name => $"Assets/Game/Scenes/{name}.unity"))
                || GetEnabledScenes().Any(path => !File.Exists(path)))
                throw new BuildFailedException("Missing generated scenes or incorrect build order. Run Setup first.");
            Debug.Log("[ProjectFreedomBuild] Reusing generated scenes.");
        }

        private static string[] GetEnabledScenes()
        {
            return EditorBuildSettings.scenes
                .Where(s => s.enabled && !string.IsNullOrEmpty(s.path))
                .Select(s => s.path)
                .ToArray();
        }

        public static void BuildWindows64()
        {
            PrepareContent();
            Directory.CreateDirectory("Builds/Windows");
            var opts = new BuildPlayerOptions
            {
                scenes = GetEnabledScenes(),
                locationPathName = "Builds/Windows/ProjectFreedom.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            ExecuteAndReport(opts);
        }

        public static void BuildAndroidApk()
        {
            PrepareContent();
            Directory.CreateDirectory("Builds/Android");
            EditorUserBuildSettings.buildAppBundle = false;
            var opts = new BuildPlayerOptions
            {
                scenes = GetEnabledScenes(),
                locationPathName = "Builds/Android/ProjectFreedom.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            ExecuteAndReport(opts);
        }

        public static void BuildAndroidAab()
        {
            PrepareContent();
            Directory.CreateDirectory("Builds/Android");
            EditorUserBuildSettings.buildAppBundle = true;
            var opts = new BuildPlayerOptions
            {
                scenes = GetEnabledScenes(),
                locationPathName = "Builds/Android/ProjectFreedom.aab",
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            ExecuteAndReport(opts);
        }

        public static void BuildMacOS()
        {
            PrepareContent();
            Directory.CreateDirectory("Builds/macOS");
            var opts = new BuildPlayerOptions
            {
                scenes = GetEnabledScenes(),
                locationPathName = "Builds/macOS/ProjectFreedom.app",
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.None
            };
            ExecuteAndReport(opts);
        }

        public static void ExportIosXcode()
        {
            PrepareContent();
            Directory.CreateDirectory("Builds/iOS/XcodeProject");
            var opts = new BuildPlayerOptions
            {
                scenes = GetEnabledScenes(),
                locationPathName = "Builds/iOS/XcodeProject",
                target = BuildTarget.iOS,
                options = BuildOptions.None
            };
            ExecuteAndReport(opts);
        }

        private static void ExecuteAndReport(BuildPlayerOptions opts)
        {
            BuildReport report = BuildPipeline.BuildPlayer(opts);
            BuildSummary summary = report.summary;
            Debug.Log($"[ProjectFreedomBuild] Target={summary.platform} Result={summary.result} Size={summary.totalSize} Errors={summary.totalErrors} Warnings={summary.totalWarnings} Output={summary.outputPath}");

            if (Application.isBatchMode)
            {
                EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
            }
        }
    }
}
