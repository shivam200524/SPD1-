using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SPD1.EditorTools
{
    /// <summary>
    /// Command-line Android build for automation:
    /// Unity -batchmode -quit -projectPath . -buildTarget Android
    ///       -executeMethod SPD1.EditorTools.AndroidBuild.BuildApk
    /// Unity Build Automation (cloud) does not need this class.
    /// </summary>
    public static class AndroidBuild
    {
        private const string OutputPath = "Builds/Android/SPD1.apk";

        [MenuItem("SPD1/Build Android APK")]
        public static void BuildApk()
        {
            string[] scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
            if (scenes.Length == 0)
            {
                throw new BuildFailedException("No enabled scenes in ProjectSettings/EditorBuildSettings.asset.");
            }

            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));
            EditorUserBuildSettings.buildAppBundle = false;

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = OutputPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android
            });

            // Throwing makes the command line exit with an error code, so automation sees the failure.
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new BuildFailedException($"Android build {report.summary.result}: {report.summary.totalErrors} error(s).");
            }

            Debug.Log($"Android build written to {OutputPath}");
        }
    }
}
