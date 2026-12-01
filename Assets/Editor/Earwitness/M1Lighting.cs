// EARWITNESS《耳证》— M1 lighting with Unity's built-in tools only (no Bakery / Magic Light Probes: WORKFLOW D21).
// Fully baked (Progressive GPU lightmapper): real light sources at the fixtures that exist in the scene, bounce light,
// soft shadows, zero real-time light cost on Quest. Dynamic/interactable objects read the baked light from light probes.
// Menu: Earwitness > M1 > Bake Lighting. M1SceneBuilder.Build calls Setup() and Bake().
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Earwitness.EditorTools
{
    public static class M1Lighting
    {
        const string SettingsPath = "Assets/Settings/Earwitness_M1_Lighting.lighting";
        const string LightsRoot = "Lighting";
        const string ProbesName = "LightProbes";

        // Light colours (ART_BRIEF §3): control room cool, booths warm, red only for the server alarm.
        static readonly Color Fluorescent = new Color(0.86f, 0.93f, 1f);
        static readonly Color BoothWarm = new Color(1f, 0.88f, 0.72f);
        static readonly Color MonitorBlue = new Color(0.55f, 0.7f, 1f);
        static readonly Color AlarmRed = new Color(1f, 0.15f, 0.1f);
        static readonly Color RackGreen = new Color(0.45f, 1f, 0.65f);

        [MenuItem("Earwitness/M1/Bake Lighting")]
        public static void SetupAndBake()
        {
            if (SceneManager.GetActiveScene().path != M1SceneBuilder.ScenePath)
            {
                Debug.LogError($"[Earwitness] Open {M1SceneBuilder.ScenePath} first.");
                return;
            }
            Setup();
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            Bake();
        }

        /// <summary>Idempotent: removes previous lights/probes, then rebuilds lights, probes, GI flags and lighting settings.</summary>
        public static void Setup()
        {
            foreach (var n in new[] { LightsRoot, ProbesName, "Directional Light" })
            {
                var old = GameObject.Find(n);
                if (old != null) Object.DestroyImmediate(old);
            }

            // No sun in a windowless room: a dim flat ambient keeps the darkest corners from going pure black.
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.05f, 0.055f, 0.065f);
            RenderSettings.skybox = null;
            RenderSettings.fog = false;

            Lightmapping.lightingSettings = Settings();
            SetGIFlags(GameObject.Find("Environment"));
            SetGIFlags(GameObject.Find(ChiselProps.RootName));

            var root = new GameObject(LightsRoot).transform;
            var log = new List<string>();

            // 1. Control room: the one working tube of the half-broken fluorescent fixture (the other fixture is dead).
            var tube = FindInProps("Fluorescent Tube Intact");
            var tb = tube != null ? Bounds(tube) : new Bounds(new Vector3(0.05f, 2.74f, 0.08f), new Vector3(1.15f, 0.03f, 0.04f));
            Area(root, "Ceiling_Fluorescent", new Vector3(tb.center.x, tb.min.y - 0.02f, tb.center.z), Quaternion.Euler(90, 0, 0),
                 new Vector2(tb.size.x, 0.12f), Fluorescent, 45f, 8f, log);   // small emitter (~0.14 m²) → high intensity

            // 2. Booths: one warm area light on each back-wall light box, facing the glass → backlit silhouettes.
            //    Identical in all three booths (booth 3 must not look different: ART_BRIEF §2).
            for (int i = 1; i <= 3; i++)
            {
                var panel = GameObject.Find($"Environment/Booths/Booth{i}/LightPanel");
                if (panel == null) continue;
                var pb = Bounds(panel.transform);
                Area(root, $"Booth{i}_LightBox", new Vector3(pb.center.x, pb.center.y, pb.min.z - 0.06f), Quaternion.Euler(0, 180, 0),
                     new Vector2(pb.size.x, pb.size.y), BoothWarm, 1.1f, 5f, log);
            }

            // 3. Operator monitor left on (cool blue spill on the desk), server alarm screen (red), rack status LEDs (green).
            var mon = FindInProps("Operator Monitor Display");
            if (mon != null)
            {
                var mb = Bounds(mon);
                Area(root, "Monitor_Glow", new Vector3(mb.center.x, mb.center.y, mb.min.z - 0.01f), Quaternion.Euler(0, 180, 0),
                     new Vector2(mb.size.x * 0.9f, mb.size.y * 0.8f), MonitorBlue, 2f, 2.5f, log);
            }
            var alarm = FindInProps("Warning Monitor Display Panel");
            if (alarm != null)
            {
                var ab = Bounds(alarm);
                Area(root, "ServerAlarm_Glow", new Vector3(ab.min.x - 0.04f, ab.center.y, ab.center.z), Quaternion.Euler(0, -90, 0),   // in front of the wipe screen mounted on this monitor (D35)
                     new Vector2(ab.size.z * 0.9f, ab.size.y * 0.8f), AlarmRed, 1.2f, 2f, log);
            }
            var rack = FindInProps("Rack Units Guide");
            if (rack != null)
            {
                var rb = Bounds(rack);
                Point(root, "Rack_StatusLEDs", new Vector3(rb.center.x, rb.center.y, rb.max.z + 0.15f), RackGreen, 0.35f, 1.2f, log);
            }

            BuildProbes();
            Debug.Log("[Earwitness] M1 lighting set up (baked only):\n" + string.Join("\n", log));
        }

        static System.Action _afterBake;

        /// <summary>Bakes lighting (async in the editor), saves the scene, then runs <paramref name="onDone"/>.</summary>
        public static void Bake(System.Action onDone = null)
        {
            _afterBake = onDone;
            if (Application.isBatchMode)
            {
                Lightmapping.Bake();
                OnBaked();
                return;
            }
            Lightmapping.bakeCompleted -= OnBaked;
            Lightmapping.bakeCompleted += OnBaked;
            if (!Lightmapping.BakeAsync()) Debug.LogError("[Earwitness] Lightmapping.BakeAsync did not start.");
        }

        static void OnBaked()
        {
            Lightmapping.bakeCompleted -= OnBaked;
            var scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            var maps = LightmapSettings.lightmaps;
            string sizes = string.Join(", ", maps.Where(m => m.lightmapColor != null).Select(m => $"{m.lightmapColor.width}×{m.lightmapColor.height}"));
            Debug.Log($"[Earwitness] M1 lighting baked: {maps.Length} lightmap(s) [{sizes}], light probes={LightmapSettings.lightProbes?.count ?? 0}. Scene saved.");
            var next = _afterBake;
            _afterBake = null;
            next?.Invoke();
        }

        static LightingSettings Settings()
        {
            var s = AssetDatabase.LoadAssetAtPath<LightingSettings>(SettingsPath);
            if (s == null)
            {
                s = new LightingSettings { name = "Earwitness_M1_Lighting" };
                AssetDatabase.CreateAsset(s, SettingsPath);
            }
            s.bakedGI = true;
            s.realtimeGI = false;
            s.lightmapper = LightingSettings.Lightmapper.ProgressiveGPU;   // RTX 5080 on the dev PC
            s.lightmapResolution = 40f;                                     // texels per metre; the whole shell fits one 1024 atlas
            s.lightmapPadding = 2;
            s.lightmapMaxSize = 1024;
            s.lightmapCompression = LightmapCompression.NormalQuality;
            s.directionalityMode = LightmapsMode.NonDirectional;            // cheaper on Quest
            s.ao = true;
            s.aoMaxDistance = 0.4f;
            s.maxBounces = 3;
            s.directSampleCount = 32;
            s.indirectSampleCount = 512;
            s.environmentSampleCount = 256;
            s.filteringMode = LightingSettings.FilterMode.Auto;
            EditorUtility.SetDirty(s);
            return s;
        }

        // Static meshes contribute to GI. Meshes with a lightmap UV (Unity primitives) get lightmaps; meshes without one
        // (Chisel GLB imports) and transparent glass read light probes instead. Text labels are left out.
        static void SetGIFlags(GameObject root)
        {
            if (root == null) return;
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                var go = r.gameObject;
                var flags = GameObjectUtility.GetStaticEditorFlags(go);
                if (go.GetComponent<TextMesh>() != null)
                {
                    GameObjectUtility.SetStaticEditorFlags(go, flags & ~StaticEditorFlags.ContributeGI);
                    continue;
                }
                var mf = go.GetComponent<MeshFilter>();
                var mesh = mf != null ? mf.sharedMesh : null;
                bool uv2 = mesh != null && mesh.HasVertexAttribute(VertexAttribute.TexCoord1);
                bool uv0 = mesh != null && mesh.HasVertexAttribute(VertexAttribute.TexCoord0);
                if (!uv0 && !uv2)
                {
                    // Some Chisel meshes carry no UVs at all; the lightmapper rejects them ("Missing required channels").
                    // Keep them out of the bake and let them read light probes.
                    GameObjectUtility.SetStaticEditorFlags(go, flags & ~StaticEditorFlags.ContributeGI);
                    r.receiveGI = ReceiveGI.LightProbes;
                    continue;
                }
                GameObjectUtility.SetStaticEditorFlags(go, flags | StaticEditorFlags.ContributeGI);
                bool transparent = r.sharedMaterial != null && r.sharedMaterial.renderQueue >= (int)RenderQueue.Transparent;
                r.receiveGI = uv2 && !transparent ? ReceiveGI.Lightmaps : ReceiveGI.LightProbes;
            }
        }

        static void BuildProbes()
        {
            // The grid must reach close to every wall, floor and ceiling: objects outside the probe hull (door, keypad and
            // posters on the back wall) get badly extrapolated light and render almost black.
            var pts = new List<Vector3>();
            foreach (float x in new[] { -2.4f, -1.2f, 0f, 1.2f, 2.4f })
            foreach (float y in new[] { 0.15f, 1.3f, 2.65f })
            foreach (float z in new[] { -1.9f, -0.95f, 0f, 0.95f, 1.9f })
                pts.Add(new Vector3(x, y, z));
            foreach (float cx in new[] { -1.6f, 0f, 1.6f })                 // booth centres (M1SceneBuilder.BoothX); inner width ≈ 1.5 m
            foreach (float dx in new[] { -0.65f, 0.65f })
            foreach (float y in new[] { 0.15f, 1.3f, 2.65f })
            foreach (float z in new[] { 2.2f, 3.1f, 3.95f })
                pts.Add(new Vector3(cx + dx, y, z));
            var go = new GameObject(ProbesName);
            go.AddComponent<LightProbeGroup>().probePositions = pts.ToArray();
            Debug.Log($"[Earwitness] Light probes: {pts.Count}.");
            AnchorOutsideProbes();
        }

        /// <summary>Re-run after adding objects (M1SceneBuilder calls it once everything is built).</summary>
        public static void AnchorOutsideProbes()
        {
            var go = GameObject.Find(ProbesName);
            if (go == null) return;
            var oldAnchors = go.transform.Find("ProbeAnchors");
            if (oldAnchors != null) Object.DestroyImmediate(oldAnchors.gameObject);

            // Objects mounted on a wall (door, keypad, posters) have their centre a few cm outside the probe hull, where
            // Unity falls back to ambient only (measured: 0.004 vs 0.09 just inside). Give each such renderer a probe anchor
            // clamped back inside the hull so it samples the room's light.
            var hullMin = new Vector3(-2.4f, 0.15f, -1.9f) + Vector3.one * 0.03f;
            var hullMax = new Vector3(2.4f, 2.65f, 3.95f) - Vector3.one * 0.03f;
            var anchors = new GameObject("ProbeAnchors").transform;
            anchors.SetParent(go.transform, false);
            int n = 0;
            foreach (var rootName in new[] { "Interactables", "Environment", ChiselProps.RootName })
            {
                var root = GameObject.Find(rootName);
                if (root == null) continue;
                foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    bool lightmapped = r.receiveGI == ReceiveGI.Lightmaps &&
                                       GameObjectUtility.GetStaticEditorFlags(r.gameObject).HasFlag(StaticEditorFlags.ContributeGI);
                    if (lightmapped || r.GetComponent<TextMesh>() != null) continue;
                    var c = r.bounds.center;
                    var clamped = Vector3.Max(hullMin, Vector3.Min(hullMax, c));
                    if ((clamped - c).sqrMagnitude < 1e-6f) continue;
                    var a = new GameObject($"Anchor_{r.name}").transform;
                    a.SetParent(anchors, false);
                    a.position = clamped;
                    r.probeAnchor = a;
                    n++;
                }
            }
            Debug.Log($"[Earwitness] Probe anchors for {n} renderers outside the probe hull.");
        }

        static void Area(Transform parent, string name, Vector3 pos, Quaternion rot, Vector2 size, Color c, float intensity, float range, List<string> log)
        {
            var l = NewLight(parent, name, pos, rot, LightType.Rectangle, c, intensity, range);
            l.areaSize = size;
            log.Add($"{name}: rectangle {size.x:F2}×{size.y:F2} m at {pos}, intensity {intensity}");
        }

        static void Point(Transform parent, string name, Vector3 pos, Color c, float intensity, float range, List<string> log)
        {
            NewLight(parent, name, pos, Quaternion.identity, LightType.Point, c, intensity, range);
            log.Add($"{name}: point at {pos}, intensity {intensity}, range {range}");
        }

        static Light NewLight(Transform parent, string name, Vector3 pos, Quaternion rot, LightType type, Color c, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(pos, rot);
            var l = go.AddComponent<Light>();
            l.type = type;
            l.color = c;
            l.intensity = intensity;
            l.range = range;
            l.lightmapBakeType = LightmapBakeType.Baked;
            l.shadows = LightShadows.Soft;
            return l;
        }

        static Transform FindInProps(string name)
        {
            var root = GameObject.Find(ChiselProps.RootName);
            return root == null ? null : root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name);
        }

        static Bounds Bounds(Transform t)
        {
            var rs = t.GetComponentsInChildren<Renderer>(true);
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }
    }
}
