using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Xianmen.EditorTools
{
    public static class BuildScript
    {
        [MenuItem("Build/Windows")]
        public static void BuildWindows()
        {
            var scenePath = "Assets/Scenes/Main.unity";
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(scenePath, true)
            };

            var options = new BuildPlayerOptions
            {
                scenes = new[] { scenePath },
                locationPathName = "Builds/Windows/xianmen.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log("Build succeeded, size: " + report.summary.totalSize);
            }
            else
            {
                Debug.LogError("Build failed: " + report.summary.result);
                EditorApplication.Exit(1);
            }
        }
    }
}
