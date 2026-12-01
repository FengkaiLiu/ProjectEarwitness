// EARWITNESS《耳证》— M2 spatial audio (Chunk 7 M2): HRTF sources + Meta XR Acoustic Ray Tracing on the whitebox.
//  - Booth 1 / 2: voices at the figures' mouths, room acoustics ON → they carry the booth's reverb through the glass.
//  - "Booth 3": the voice really plays from the control-room monitor speaker (left end of the console), acoustics OFF → dry.
//    Booth 3 sits on the right, so the voice comes from the wrong side AND has no booth reverb (the two M2 clues).
//  - Acoustic geometry = whitebox Environment only (WORKFLOW D16); figures excluded by tag; Chisel props never included.
//  - Booths are hard-walled (D17) so honest voices have audible reverb; the control room is carpeted with a tile ceiling.
// Meta XR Audio 209: MetaXRAcousticGeometry / MetaXRAcousticMap / MetaXRAcousticMaterialProperties are `internal`,
// so they are set up through reflection + SerializedObject, mirroring what their inspectors do (read from the package source).
// Menus: Earwitness > M2 > Set Up Spatial Audio, Earwitness > M2 > Bake Acoustics. M1SceneBuilder.Build runs both.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Earwitness;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Earwitness.EditorTools
{
    public static class M2AudioSetup
    {
        const string ClipDir = "Assets/Audio/M2_Test";
        const string M3Dir = "Assets/Audio/M3_Voices";
        const string MatDir = "Assets/Audio/AcousticMaterials";
        // Mixer with the "Meta XR Audio Reflection" effect (Refl. Enable = 1, Reverb Enable = 1, Reverb Level = 0 dB).
        // Meta docs: "To enable Acoustics, you must create a mixer channel and add the MetaXRAudioReflection plug-in effect".
        // Without it the global reflections flag reads 0 and every voice is dry. Structure copied from the SDK sample SpatializerMixer.
        const string MixerPath = "Assets/Audio/Earwitness_SpatializerMixer.mixer";
        public const string IgnoreTag = "AcousticIgnore";
        const int AcousticRayTracing = 3;                       // Meta.XR.Acoustics.AcousticModel.AcousticRayTracing
        const int MeshSimplifyAndDiffract = (1 << 0) | (1 << 1); // MeshFlags.ENABLE_SIMPLIFICATION | ENABLE_DIFFRACTION
        const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        static Type T(string name) => Type.GetType(name + ", Meta.XR.Audio") ?? throw new Exception($"Meta XR Audio type {name} not found");

        // (anchor under AudioAnchors/, clip, room acoustics on?, volume)
        static readonly (string anchor, string clip, bool acoustics, float volume)[] Voices =
        {
            ("Booth1_Voice", "m2_test_booth1", true, 1.0f),
            ("Booth2_Voice", "m2_test_booth2", true, 1.0f),
            ("MonitorSpeaker_Source", "m2_test_booth3", false, 0.8f), // booth 3's voice: from the speaker, dry
        };

        [MenuItem("Earwitness/M2/Set Up Spatial Audio")]
        public static void SetupMenu()
        {
            if (SceneManager.GetActiveScene().path != M1SceneBuilder.ScenePath) { Debug.LogError($"[Earwitness] Open {M1SceneBuilder.ScenePath} first."); return; }
            if (Setup()) EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        }

        [MenuItem("Earwitness/M2/Bake Acoustics")]
        public static void BakeMenu() => BakeAcoustics();

        /// <summary>Adds sources, acoustic materials, geometry and map to the open M1 scene. Returns false if the test clips are missing.</summary>
        public static bool Setup()
        {
            var clips = Voices.Select(v => AssetDatabase.LoadAssetAtPath<AudioClip>($"{ClipDir}/{v.clip}.wav")).ToArray();
            if (clips.Any(c => c == null)) { Debug.Log($"[Earwitness] M2 test clips not found in {ClipDir}; skipping audio setup."); return false; }

            var log = new List<string>();
            EnsureTag(IgnoreTag);
            ConfigureProjectAcoustics(log);

            var env = GameObject.Find("Environment");
            foreach (var n in new[] { "Witness1_Placeholder", "Witness2_Placeholder", "Booth3_Mannequin" })
            {
                var fig = env.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == n);
                if (fig == null) continue;
                foreach (var t in fig.GetComponentsInChildren<Transform>(true)) t.gameObject.tag = IgnoreTag; // a source sits inside the head sphere
            }
            AssignAcousticMaterials(env, log);
            AddGeometry(env, log);
            AddMap(log);

            var mixer = AssetDatabase.LoadAssetAtPath<UnityEngine.Audio.AudioMixer>(MixerPath);
            var master = mixer != null ? mixer.FindMatchingGroups("Master").FirstOrDefault() : null;
            if (master == null) Debug.LogError($"[Earwitness] {MixerPath} missing: room acoustics will be silent.");
            var sources = new AudioSource[Voices.Length];
            for (int i = 0; i < Voices.Length; i++) { sources[i] = AddVoice(Voices[i], clips[i], log); sources[i].outputAudioMixerGroup = master; }
            log.Add($"all voices → {MixerPath} / Master (Meta XR Audio Reflection)");

            var old = GameObject.Find("M2_AudioTest");
            if (old != null) Object.DestroyImmediate(old);
            var test = new GameObject("M2_AudioTest").AddComponent<M2AudioTest>();
            test.voices = sources;
            // M3 lines (if generated): one per script beat, so the listening test uses the real voices in the real space.
            AudioClip[] M3(string spk) => new[] { "open", "who", "how", "code", "end" }
                .Select(b => AssetDatabase.LoadAssetAtPath<AudioClip>($"{M3Dir}/{spk}_{b}.wav")).Where(c => c != null).ToArray();
            test.booth1Lines = M3("w1");
            test.booth2Lines = M3("w2");
            test.booth3Lines = M3("ai");   // AI has no closing line: silent on the last beat
            log.Add($"M3 lines in test: booth1 {test.booth1Lines.Length}, booth2 {test.booth2Lines.Length}, booth3 {test.booth3Lines.Length}");

            var rig = GameObject.Find("OVRCameraRig");
            if (rig != null && rig.GetComponent<DesktopHeadLook>() == null) rig.AddComponent<DesktopHeadLook>();

            AssetDatabase.SaveAssets();
            Debug.Log("[Earwitness] M2 spatial audio set up:\n" + string.Join("\n", log));
            return true;
        }

        // ---------------------------------------------------------------- project settings
        static void ConfigureProjectAcoustics(List<string> log)
        {
            var so = new SerializedObject(MetaXRAcousticSettings.Instance);
            so.FindProperty("acousticModel").intValue = AcousticRayTracing;   // explicit instead of "Automatic"
            var tags = so.FindProperty("excludeTags");
            tags.arraySize = 1;
            tags.GetArrayElementAtIndex(0).stringValue = IgnoreTag;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(MetaXRAcousticSettings.Instance);
            log.Add($"acoustic model = AcousticRayTracing, exclude tag = {IgnoreTag}; spatializer plugin = '{AudioSettings.GetSpatializerPluginName()}'");
        }

        static void EnsureTag(string tag)
        {
            var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var tags = tm.FindProperty("tags");
            for (int i = 0; i < tags.arraySize; i++) if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
            tags.InsertArrayElementAtIndex(tags.arraySize);
            tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
            tm.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------------------------------------------------------------- materials
        static string PresetFor(Transform t, string path)
        {
            if (path.Contains("FrostedGlass")) return "Glass";
            if (path.StartsWith("Environment/Booths/")) return t.name == "Floor" ? "Concrete" : "GypsumBoard";   // hard booths (D17)
            if (path == "Environment/ControlRoom/Floor") return "Carpet";                                        // carpet tiles
            if (path == "Environment/ControlRoom/Ceiling") return "AcousticTile";                                // office drop ceiling
            if (path.Contains("Console/Desk")) return "WoodThick";
            return "GypsumBoard";                                                                                // painted drywall
        }

        static void AssignAcousticMaterials(GameObject env, List<string> log)
        {
            Directory.CreateDirectory(MatDir);
            var counts = new Dictionary<string, int>();
            foreach (var mf in env.GetComponentsInChildren<MeshFilter>(true))
            {
                var t = mf.transform;
                if (t.CompareTag(IgnoreTag)) continue;
                string preset = PresetFor(t, PathOf(t));
                var am = GetOrAdd<MetaXRAcousticMaterial>(t.gameObject);
                var so = new SerializedObject(am);
                so.FindProperty("properties").objectReferenceValue = MaterialAsset(preset);
                so.ApplyModifiedPropertiesWithoutUndo();
                counts[preset] = counts.TryGetValue(preset, out var c) ? c + 1 : 1;
            }
            log.Add("acoustic materials: " + string.Join(", ", counts.Select(kv => $"{kv.Key}×{kv.Value}")));
        }

        static Object MaterialAsset(string preset)
        {
            string path = $"{MatDir}/AM_{preset}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
            if (existing != null) return existing;
            var type = T("MetaXRAcousticMaterialProperties");
            var asset = ScriptableObject.CreateInstance(type);
            var presetType = type.GetNestedType("BuiltinPreset", Any);
            type.GetProperty("Preset", Any).SetValue(asset, Enum.Parse(presetType, preset));   // same call the inspector's preset dropdown makes
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        // ---------------------------------------------------------------- geometry + map
        static void AddGeometry(GameObject env, List<string> log)
        {
            var type = T("MetaXRAcousticGeometry");
            var geo = GetOrAdd(env, type);
            var so = new SerializedObject(geo);
            so.FindProperty("IncludeChildMeshes").boolValue = true;
            so.FindProperty("FileEnabled").boolValue = true;
            so.FindProperty("Flags").intValue = MeshSimplifyAndDiffract;
            so.ApplyModifiedPropertiesWithoutUndo();
            log.Add("acoustic geometry on Environment (children included, simplification + diffraction)");
        }

        static void AddMap(List<string> log)
        {
            var type = T("MetaXRAcousticMap");
            var go = GameObject.Find("AcousticMap") ?? new GameObject("AcousticMap");
            var map = GetOrAdd(go, type);
            var so = new SerializedObject(map);
            so.FindProperty("customPointsEnabled").boolValue = false;
            so.FindProperty("MinSpacing").floatValue = 0.5f;   // booths are ~1.5 m wide: make sure each gets points
            so.FindProperty("MaxSpacing").floatValue = 3f;
            so.FindProperty("HeadHeight").floatValue = 1.5f;
            so.FindProperty("MaxHeight").floatValue = 2.8f;
            so.ApplyModifiedPropertiesWithoutUndo();
            log.Add("acoustic map: auto points, spacing 0.5–3 m, head height 1.5 m");
        }

        // ---------------------------------------------------------------- sources
        static AudioSource AddVoice((string anchor, string clip, bool acoustics, float volume) v, AudioClip clip, List<string> log)
        {
            var go = GameObject.Find("AudioAnchors/" + v.anchor) ?? throw new Exception("Missing anchor AudioAnchors/" + v.anchor);
            var src = GetOrAdd<AudioSource>(go);
            src.clip = clip;
            src.playOnAwake = false;
            src.loop = false;
            src.volume = v.volume;
            src.spatialBlend = 1f;
            src.spatialize = true;
            src.dopplerLevel = 0f;
            src.rolloffMode = AudioRolloffMode.Logarithmic;
            src.minDistance = 1f;
            src.maxDistance = 15f;
            var meta = GetOrAdd<MetaXRAudioSource>(go);
            meta.EnableSpatialization = true;
            meta.EnableAcoustics = v.acoustics;
            meta.ReverbSendDb = 0f;
            EditorUtility.SetDirty(meta);
            log.Add($"{v.anchor}: {clip.name}, HRTF on, room acoustics {(v.acoustics ? "ON" : "OFF (dry)")}, volume {v.volume} at {go.transform.position}");
            return src;
        }

        // ---------------------------------------------------------------- bake
        /// <summary>Bakes the acoustic map (and, per project setting, the geometry file) asynchronously, then saves the scene.</summary>
        public static void BakeAcoustics(Action onDone = null)
        {
            var type = T("MetaXRAcousticMap");
            var map = Object.FindObjectsByType(type, FindObjectsSortMode.None).FirstOrDefault();
            if (map == null) { Debug.LogError("[Earwitness] No MetaXRAcousticMap in the scene; run Earwitness > M2 > Set Up Spatial Audio."); return; }
            var started = (bool)type.GetMethod("Compute", Any).Invoke(map, new object[] { false });
            if (!started) { Debug.LogError("[Earwitness] MetaXRAcousticMap.Compute did not start (see console)."); return; }
            var t0 = EditorApplication.timeSinceStartup;
            Debug.Log("[Earwitness] Acoustic bake started.");
            void Poll()
            {
                if (map == null) { EditorApplication.update -= Poll; return; }
                if (!(bool)type.GetProperty("ComputeFinished", Any).GetValue(map)) return;
                EditorApplication.update -= Poll;
                type.GetMethod("FinishCompute", Any).Invoke(map, null);
                bool ok = (bool)type.GetProperty("ComputeSucceeded", Any).GetValue(map);
                if (ok) type.GetMethod("UpdateHash", Any).Invoke(map, null);
                var scene = SceneManager.GetActiveScene();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.Refresh();
                string dir = "Assets/StreamingAssets/Acoustics";
                string files = Directory.Exists(dir)
                    ? string.Join(", ", Directory.GetFiles(dir).Where(f => !f.EndsWith(".meta")).Select(f => $"{Path.GetFileName(f)} {new FileInfo(f).Length / 1024} KB"))
                    : "none";
                Debug.Log($"[Earwitness] Acoustic bake {(ok ? "succeeded" : "FAILED")} in {EditorApplication.timeSinceStartup - t0:F1} s. Files: {files}");
                onDone?.Invoke();
            }
            EditorApplication.update += Poll;
        }

        // Unity returns a "fake null" from GetComponent in the editor, so `??` cannot be used here.
        static C GetOrAdd<C>(GameObject go) where C : Component { var c = go.GetComponent<C>(); return c != null ? c : go.AddComponent<C>(); }
        static Component GetOrAdd(GameObject go, Type type) { var c = go.GetComponent(type); return c != null ? c : go.AddComponent(type); }

        static string PathOf(Transform t)
        {
            var parts = new List<string>();
            for (var x = t; x != null; x = x.parent) parts.Add(x.name);
            parts.Reverse();
            return string.Join("/", parts);
        }
    }
}
