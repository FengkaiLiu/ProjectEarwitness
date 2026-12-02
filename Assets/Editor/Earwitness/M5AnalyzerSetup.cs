// EARWITNESS《耳证》— M5 scene setup: builds the hand-held voice analyser on the console and wires its targets/data.
// Whitebox prop (Chunk 7 规则 7): a dark box with a screen on its back face (toward the holder), a sensor nub on the front,
// a 48-bar waveform, BREATH and MICRO-JITTER bars, a status line and a jitter readout (English only: WORKFLOW D14).
// Menu: Earwitness > M5 > Set Up Voice Analyser. M1SceneBuilder.Build runs it after the M4 setup.
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Earwitness.EditorTools
{
    public static class M5AnalyzerSetup
    {
        const string JsonPath = "Assets/Resources/Earwitness/voice_features.json";
        const string MatDir = "Assets/Materials/M5";
        const int Bars = 48;
        // Screen layout (analyser local space, metres). The screen is the -Z face, which faces whoever holds it.
        const float W = 0.22f, H = 0.14f, D = 0.03f, ScreenZ = -D / 2 - 0.0012f, WaveY = 0.022f, WaveHalf = 0.085f;
        static Font _font;

        [MenuItem("Earwitness/M5/Set Up Voice Analyser")]
        public static void SetupMenu()
        {
            if (SceneManager.GetActiveScene().path != M1SceneBuilder.ScenePath) { Debug.LogError($"[Earwitness] Open {M1SceneBuilder.ScenePath} first."); return; }
            if (Setup()) EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        }

        public static bool Setup()
        {
            var json = AssetDatabase.LoadAssetAtPath<TextAsset>(JsonPath);
            if (json == null) { Debug.Log($"[Earwitness] {JsonPath} missing (run Tools/VoiceGen/gen_voice_features.py); skipping M5 setup."); return false; }
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            System.IO.Directory.CreateDirectory(MatDir);
            var old = GameObject.Find("Interactables/VoiceAnalyzer");
            if (old != null) Object.DestroyImmediate(old);

            var body = Lit("M5_Body", new Color(0.12f, 0.13f, 0.15f));
            var trim = Lit("M5_Trim", new Color(0.45f, 0.47f, 0.5f));
            var screen = Unlit("M5_Screen", new Color(0.02f, 0.03f, 0.035f));
            var wave = Unlit("M5_Wave", new Color(0.35f, 1f, 0.55f));
            var track = Unlit("M5_Track", new Color(0.12f, 0.14f, 0.16f));
            var breath = Unlit("M5_Breath", new Color(0.4f, 0.85f, 1f));
            var jitter = Unlit("M5_Jitter", new Color(1f, 0.72f, 0.25f));
            var white = Unlit("M5_Playhead", new Color(0.95f, 0.95f, 0.95f));

            // Dock: on the desk, left of the intercom panel and clear of the monitor speaker; screen tilted up toward the player.
            var root = new GameObject("VoiceAnalyzer").transform;
            root.SetParent(GameObject.Find("Interactables").transform, false);
            root.position = new Vector3(-0.55f, 0.80f, 0.70f);
            root.rotation = Quaternion.LookRotation(new Vector3(0f, -0.8f, 0.6f), new Vector3(0f, 0.6f, 0.8f));

            Box(root, "Body", Vector3.zero, new Vector3(W, H, D), body);
            Box(root, "Screen", new Vector3(0, 0, -D / 2 - 0.0005f), new Vector3(W - 0.014f, H - 0.014f, 0.001f), screen);
            var nub = GameObject.CreatePrimitive(PrimitiveType.Cylinder);                       // the "microphone" it aims with
            nub.name = "SensorNub";
            Object.DestroyImmediate(nub.GetComponent<Collider>());
            nub.transform.SetParent(root, false);
            nub.transform.localPosition = new Vector3(0, 0.03f, D / 2 + 0.02f);
            nub.transform.localRotation = Quaternion.Euler(90, 0, 0);
            nub.transform.localScale = new Vector3(0.03f, 0.02f, 0.03f);
            nub.GetComponent<Renderer>().sharedMaterial = trim;

            var bars = new Transform[Bars];
            float step = 2 * WaveHalf / Bars;
            for (int i = 0; i < Bars; i++)
                bars[i] = Box(root, $"Wave_{i:00}", new Vector3(-WaveHalf + step * (i + 0.5f), WaveY, ScreenZ), new Vector3(step * 0.6f, 0.002f, 0.0008f), wave).transform;
            var playhead = Box(root, "Playhead", new Vector3(-WaveHalf, WaveY, ScreenZ - 0.0004f), new Vector3(0.0012f, 0.056f, 0.0008f), white).transform;

            Transform Bar(string name, float y, Material fill)
            {
                const float x0 = -0.012f, len = 0.097f;
                Box(root, name + "_Track", new Vector3(x0 + len / 2, y, ScreenZ), new Vector3(len, 0.011f, 0.0008f), track);
                var pivot = new GameObject(name + "_FillPivot").transform;
                pivot.SetParent(root, false);
                pivot.localPosition = new Vector3(x0, y, ScreenZ - 0.0004f);
                var f = Box(pivot, name + "_Fill", Vector3.zero, Vector3.one, fill).transform;
                f.localPosition = new Vector3(len / 2, 0, 0);
                f.localScale = new Vector3(len, 0.011f, 0.0008f);
                pivot.localScale = new Vector3(0.001f, 1, 1);
                return pivot;
            }
            var breathPivot = Bar("Breath", -0.026f, breath);
            var jitterPivot = Bar("Jitter", -0.047f, jitter);
            Text(root, "Label_Breath", "BREATH", new Vector3(-0.095f, -0.026f, ScreenZ), 0.0095f, Color.white, TextAnchor.MiddleLeft);
            Text(root, "Label_Jitter", "MICRO-JITTER", new Vector3(-0.095f, -0.047f, ScreenZ), 0.0095f, Color.white, TextAnchor.MiddleLeft);
            var status = Text(root, "Status", "", new Vector3(-0.095f, 0.058f, ScreenZ), 0.0105f, Color.white, TextAnchor.MiddleLeft);
            var readout = Text(root, "Readout", "", new Vector3(0.095f, -0.062f, ScreenZ), 0.0095f, new Color(1f, 0.72f, 0.25f), TextAnchor.MiddleRight);

            var an = root.gameObject.AddComponent<VoiceAnalyzer>();
            an.featuresJson = json;
            var anchors = GameObject.Find("AudioAnchors").transform;
            an.targets = new[] { "Booth1_Voice", "Booth2_Voice", "Booth3_ApparentVoice", "MonitorSpeaker_Source" }.Select(n => anchors.Find(n)).ToArray();
            an.targetSources = an.targets.Select(t => t != null ? t.GetComponent<AudioSource>() : null).ToArray();   // booth 3's figure has no source
            an.targetNames = new[] { "BOOTH 1", "BOOTH 2", "BOOTH 3", "CONSOLE SPEAKER" };
            var rig = GameObject.Find("OVRCameraRig").GetComponentsInChildren<Transform>(true);
            an.controller = rig.FirstOrDefault(t => t.name == "RightControllerAnchor");
            an.head = rig.FirstOrDefault(t => t.name == "CenterEyeAnchor");
            an.waveBars = bars;
            an.waveMaxHeight = 0.05f;
            an.waveHalfWidth = WaveHalf;
            an.playhead = playhead;
            an.breathFill = breathPivot;
            an.jitterFill = jitterPivot;
            an.statusText = status;
            an.readoutText = readout;

            Debug.Log($"[Earwitness] M5 voice analyser set up at {root.position}: {Bars} wave bars, targets " +
                      string.Join(", ", an.targetNames.Select((n, i) => $"{n}={(an.targetSources[i] != null ? "audio" : "silent")}")));
            return true;
        }

        static GameObject Box(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material m)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());                                // no colliders: it must not block the pointer rays
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            go.GetComponent<Renderer>().sharedMaterial = m;
            go.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go;
        }

        static TextMesh Text(Transform parent, string name, string text, Vector3 localPos, float charHeight, Color c, TextAnchor anchor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.identity;                                   // TextMesh faces -Z = the screen side
            var tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.font = _font;
            tm.fontSize = 64;
            tm.characterSize = charHeight / 6.4f;
            tm.anchor = anchor;
            tm.color = c;
            go.GetComponent<MeshRenderer>().sharedMaterial = TextMaterial.Get(_font);   // depth-tested (GUI/Text drew through the door)
            return tm;
        }

        static Material Lit(string name, Color c) => MakeMat(name, "Universal Render Pipeline/Simple Lit", c);
        static Material Unlit(string name, Color c) => MakeMat(name, "Universal Render Pipeline/Unlit", c);

        static Material MakeMat(string name, string shader, Color c)
        {
            var path = $"{MatDir}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(m, path); }
            m.SetColor("_BaseColor", c);
            EditorUtility.SetDirty(m);
            return m;
        }
    }
}
