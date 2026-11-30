// EARWITNESS《耳证》— M0 project configuration for Quest 3.
// Run from the menu (Earwitness > M0 > Configure Project For Quest) or in batch mode:
//   Unity -batchmode -projectPath . -buildTarget Android -executeMethod Earwitness.EditorTools.ProjectSetup.ConfigureForQuestBatch -quit
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEditor.XR.OpenXR.Features;

namespace Earwitness.EditorTools
{
    public static class ProjectSetup
    {
        const string SettingsDir = "Assets/Settings";
        const string UrpAssetPath = SettingsDir + "/Earwitness_URP_Quest.asset";
        const string UrpRendererPath = SettingsDir + "/Earwitness_URP_Quest_Renderer.asset";
        const string XRSettingsDir = "Assets/XR";
        const string OpenXRLoader = "UnityEngine.XR.OpenXR.OpenXRLoader";

        // OpenXR features to enable, matched by type name so we do not hard-depend on assembly names.
        static readonly HashSet<string> AndroidFeatures = new HashSet<string>
        {
            "MetaQuestFeature",              // Unity OpenXR: Meta Quest support
            "OculusTouchControllerProfile",  // Touch controller interaction profile
            "MetaXRFeature",                 // Meta XR Core SDK OpenXR feature
        };
        static readonly HashSet<string> StandaloneFeatures = new HashSet<string>
        {
            "OculusTouchControllerProfile",
            "MetaXRFeature",
        };

        [MenuItem("Earwitness/M0/Configure Project For Quest")]
        public static void ConfigureForQuest()
        {
            var log = new List<string>();
            ConfigurePlayer(log);
            ConfigureUrp(log);
            ConfigureXR(BuildTargetGroup.Android, AndroidFeatures, log);
            ConfigureXR(BuildTargetGroup.Standalone, StandaloneFeatures, log);
            TryMetaProjectSetupFixAll(log);
            AssetDatabase.SaveAssets();
            Debug.Log("[Earwitness] ConfigureForQuest done:\n - " + string.Join("\n - ", log));
        }

        public static void ConfigureForQuestBatch()
        {
            try { ConfigureForQuest(); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        static void ConfigurePlayer(List<string> log)
        {
            PlayerSettings.companyName = "Earwitness";
            PlayerSettings.productName = "EARWITNESS";
            var android = NamedBuildTarget.Android;
            PlayerSettings.SetApplicationIdentifier(android, "com.earwitness.demo");
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel32; // Quest OS baseline
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan });
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetMobileMTRendering(android, true);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC; // per-user (Library), not serialized
            // Project-level default texture format (serialized). The setter is internal in 6000.3, so use reflection.
            typeof(PlayerSettings).GetMethod("SetDefaultTextureCompressionFormat", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                ?.Invoke(null, new object[] { BuildTarget.Android, TextureCompressionFormat.ASTC });
            // Link / XR Simulator: Meta Project Setup Tool marks "manual D3D11" as Required for Standalone.
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.Direct3D11 });
            log.Add("Player: IL2CPP, ARM64, API 32+, Vulkan, Linear, ASTC, id com.earwitness.demo; Standalone D3D11");
        }

        static void ConfigureUrp(List<string> log)
        {
            Directory.CreateDirectory(SettingsDir);
            var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(UrpAssetPath);
            if (asset == null)
            {
                var rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(rendererData, UrpRendererPath);
                asset = UniversalRenderPipelineAsset.Create(rendererData);
                AssetDatabase.CreateAsset(asset, UrpAssetPath);
            }
            // Mobile VR budget: 4x MSAA, no HDR, no post, short shadows (Chunk 3 观点 1: 帧率优先).
            asset.msaaSampleCount = 4;
            asset.supportsHDR = false;
            asset.renderScale = 1f;
            asset.shadowDistance = 15f;
            asset.supportsCameraDepthTexture = false;
            asset.supportsCameraOpaqueTexture = false;
            EditorUtility.SetDirty(asset);

            GraphicsSettings.defaultRenderPipeline = asset;
            int current = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = asset;
            }
            QualitySettings.SetQualityLevel(current, false);
            log.Add($"URP: {UrpAssetPath} assigned to Graphics + {QualitySettings.names.Length} quality levels (MSAA 4x, HDR off)");
        }

        static void ConfigureXR(BuildTargetGroup group, HashSet<string> wanted, List<string> log)
        {
            Directory.CreateDirectory(XRSettingsDir);
            if (!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out XRGeneralSettingsPerBuildTarget perTarget) || perTarget == null)
            {
                perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(perTarget, XRSettingsDir + "/XRGeneralSettingsPerBuildTarget.asset");
                EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perTarget, true);
            }
            if (!perTarget.HasSettingsForBuildTarget(group)) perTarget.CreateDefaultSettingsForBuildTarget(group);
            if (!perTarget.HasManagerSettingsForBuildTarget(group)) perTarget.CreateDefaultManagerSettingsForBuildTarget(group);

            var general = perTarget.SettingsForBuildTarget(group);
            general.InitManagerOnStart = true;
            var manager = perTarget.ManagerSettingsForBuildTarget(group);
            bool assigned = XRPackageMetadataStore.AssignLoader(manager, OpenXRLoader, group);
            EditorUtility.SetDirty(perTarget);

            FeatureHelpers.RefreshFeatures(group);
            var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(group);
            var enabled = new List<string>();
            if (settings != null)
            {
                settings.renderMode = OpenXRSettings.RenderMode.SinglePassInstanced;
                foreach (var f in settings.GetFeatures())
                {
                    if (wanted.Contains(f.GetType().Name))
                    {
                        f.enabled = true;
                        enabled.Add(f.GetType().Name);
                    }
                }
                EditorUtility.SetDirty(settings);
            }
            var missing = wanted.Except(enabled).ToList();
            log.Add($"XR {group}: OpenXR loader assigned={assigned}; features on=[{string.Join(", ", enabled)}]" +
                    (missing.Count > 0 ? $"; NOT FOUND=[{string.Join(", ", missing)}]" : ""));
        }

        // Meta's Project Setup Tool (OVRProjectSetup) — call its fix-all if the API is reachable; otherwise ask the human.
        static void TryMetaProjectSetupFixAll(List<string> log)
        {
            try
            {
                var type = AppDomain.CurrentDomain.GetAssemblies()
                    .Select(a => a.GetType("OVRProjectSetup", false))
                    .FirstOrDefault(t => t != null);
                if (type == null) { log.Add("Meta Project Setup Tool: type not found — run Meta > Tools > Project Setup Tool > Fix All manually"); return; }
                var methods = type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                    .Where(m => m.Name.IndexOf("FixAll", StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                log.Add("Meta Project Setup Tool: FixAll-like methods = [" + string.Join(", ", methods.Select(m => m.Name + "(" + string.Join(",", m.GetParameters().Select(p => p.ParameterType.Name)) + ")")) + "] — not invoked automatically; review in Meta > Tools > Project Setup Tool");
            }
            catch (Exception e) { log.Add("Meta Project Setup Tool probe failed: " + e.Message); }
        }
    }
}
