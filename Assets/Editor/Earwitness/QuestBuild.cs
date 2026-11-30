// EARWITNESS《耳证》— Quest 3 APK build.
// Batch: -executeMethod Earwitness.EditorTools.QuestBuild.BuildApkBatch
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Earwitness.EditorTools
{
    public static class QuestBuild
    {
        public const string OutputPath = "Builds/Earwitness_Quest.apk";

        [MenuItem("Earwitness/Build Quest APK")]
        public static BuildReport BuildApk()
        {
            Directory.CreateDirectory("Builds");
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length == 0) throw new Exception("No scenes in Build Settings.");
            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = OutputPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(options);
            var s = report.summary;
            Debug.Log($"[Earwitness] Build {s.result}: {OutputPath}, {s.totalSize / (1024f * 1024f):F1} MB, {s.totalTime.TotalSeconds:F0}s, errors={s.totalErrors}, warnings={s.totalWarnings}");
            return report;
        }

        public static void BuildApkBatch()
        {
            try
            {
                var report = BuildApk();
                if (report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
            }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }
    }
}
