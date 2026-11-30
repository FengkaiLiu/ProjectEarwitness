// EARWITNESS《耳证》— builds the M0 bootstrap scene: OVRCameraRig + floor + reference objects.
// Batch: -executeMethod Earwitness.EditorTools.M0SceneBuilder.BuildBatch
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Earwitness.EditorTools
{
    public static class M0SceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/M0_Bootstrap.unity";
        const string MatDir = "Assets/Materials";

        [MenuItem("Earwitness/M0/Build Bootstrap Scene")]
        public static void Build()
        {
            System.IO.Directory.CreateDirectory("Assets/Scenes");
            System.IO.Directory.CreateDirectory(MatDir);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera rig from Meta XR Core SDK.
            var rigGuid = AssetDatabase.FindAssets("OVRCameraRig t:Prefab")
                .Select(AssetDatabase.GUIDToAssetPath)
                .FirstOrDefault(p => p.EndsWith("/OVRCameraRig.prefab"));
            if (rigGuid == null) throw new Exception("OVRCameraRig.prefab not found — is com.meta.xr.sdk.core installed?");
            var rig = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(rigGuid));
            rig.name = "OVRCameraRig";
            rig.transform.position = Vector3.zero;
            var ovrManager = rig.GetComponent<OVRManager>();
            if (ovrManager != null) ovrManager.trackingOriginType = OVRManager.TrackingOrigin.FloorLevel;

            // Light.
            var light = new GameObject("Directional Light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1f;
            light.shadows = LightShadows.None;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.45f, 0.5f);

            var grey = MakeMat("M0_Floor", new Color(0.35f, 0.35f, 0.38f));
            var white = MakeMat("M0_White", new Color(0.85f, 0.85f, 0.85f));
            var accent = MakeMat("M0_Accent", new Color(0.95f, 0.55f, 0.15f));

            // 6 m x 6 m floor (control-room scale).
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Floor";
            floor.transform.localScale = new Vector3(0.6f, 1f, 0.6f);
            floor.GetComponent<Renderer>().sharedMaterial = grey;

            // Scale references: 1 m cube 2 m ahead; 1.75 m pillar (average adult height) to the right.
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "Ref_1m_Cube";
            cube.transform.position = new Vector3(0f, 0.5f, 2f);
            cube.GetComponent<Renderer>().sharedMaterial = white;

            var pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pillar.name = "Ref_1.75m_Person";
            pillar.transform.localScale = new Vector3(0.45f, 1.75f, 0.3f);
            pillar.transform.position = new Vector3(1.5f, 0.875f, 2f);
            pillar.GetComponent<Renderer>().sharedMaterial = accent;

            // Front marker so the player knows which way the booths will be.
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.name = "Marker_Front";
            marker.transform.localScale = new Vector3(3f, 0.02f, 0.1f);
            marker.transform.position = new Vector3(0f, 0.01f, 1f);
            marker.GetComponent<Renderer>().sharedMaterial = accent;

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("[Earwitness] M0 scene saved: " + ScenePath + " (rig: " + rigGuid + ")");
        }

        public static void BuildBatch()
        {
            try { Build(); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        static Material MakeMat(string name, Color color)
        {
            var path = $"{MatDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Simple Lit") ?? Shader.Find("Universal Render Pipeline/Lit");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
