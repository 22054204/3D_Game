using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ProjectFreedom.Editor
{
    public static class ProjectFreedomBuildMethods
    {
        private static string[] GetEnabledScenes()
        {
            return EditorBuildSettings.scenes
                .Where(s => s.enabled && !string.IsNullOrEmpty(s.path))
                .Select(s => s.path)
                .ToArray();
        }

        public static void BuildWindows64()
        {
            ProjectFreedomProjectGenerator.GenerateAllMenu();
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
            ProjectFreedomProjectGenerator.GenerateAllMenu();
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
            ProjectFreedomProjectGenerator.GenerateAllMenu();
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
            ProjectFreedomProjectGenerator.GenerateAllMenu();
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
            ProjectFreedomProjectGenerator.GenerateAllMenu();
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
