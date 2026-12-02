// EARWITNESS《耳证》— M4 scene setup: intercom question/accuse buttons, door keypad, door hinge, wipe-screen texts,
// GameFlow wiring, mouse + controller pointers (Chunk 7 M4). Labels are English/digits only (WORKFLOW D14).
// Menu: Earwitness > M4 > Set Up Game Flow. M1SceneBuilder.Build runs it (before the lighting bake).
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Earwitness.EditorTools
{
    public static class M4FlowSetup
    {
        const string MatDir = "Assets/Materials/M4";
        const string M3Dir = "Assets/Audio/M3_Voices";
        static Font _font;

        [MenuItem("Earwitness/M4/Set Up Game Flow")]
        public static void SetupMenu()
        {
            if (SceneManager.GetActiveScene().path != M1SceneBuilder.ScenePath) { Debug.LogError($"[Earwitness] Open {M1SceneBuilder.ScenePath} first."); return; }
            if (Setup()) EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        }

        public static bool Setup()
        {
            string[] beats = { "open", "who", "how", "code", "end" };
            AudioClip[] Lines(string spk) => beats.Select(b => AssetDatabase.LoadAssetAtPath<AudioClip>($"{M3Dir}/{spk}_{b}.wav")).Where(c => c != null).ToArray();
            var w1 = Lines("w1"); var w2 = Lines("w2"); var ai = Lines("ai");
            if (w1.Length < 5 || w2.Length < 5 || ai.Length < 4) { Debug.Log("[Earwitness] M3 lines missing; skipping M4 setup."); return false; }

            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            System.IO.Directory.CreateDirectory(MatDir);
            foreach (var n in new[] { "M4_GameFlow", "M4_UI", "DoorKeypad_Keys", "IntercomLabels" })
            {
                var old = GameObject.Find(n);
                if (old != null) Object.DestroyImmediate(old);
            }
            var interact = GameObject.Find("Interactables").transform;
            var ui = new GameObject("M4_UI").transform;

            var question = Mat("M4_Button_Question", new Color(0.62f, 0.64f, 0.68f));
            var accuse = Mat("M4_Button_Accuse", new Color(0.92f, 0.92f, 0.9f));
            var key = Mat("M4_Button_Key", new Color(0.2f, 0.21f, 0.23f));
            var ray = Unlit("M4_Ray", new Color(0.55f, 0.85f, 1f));

            // ---- intercom panel: booth buttons (already built in M1) + WHO / HOW / CODE / ACCUSE
            var panel = interact.Find("IntercomPanel");
            var labels = new GameObject("IntercomLabels").transform;
            labels.SetParent(interact, false);
            var booths = new PressableButton[3];
            for (int i = 0; i < 3; i++)
            {
                var b = panel.Find($"Intercom_Button_Booth{i + 1}").gameObject;
                booths[i] = Pressable(b, "booth", i + 1);
                CapLabel(labels, panel, b.transform, (i + 1).ToString(), 0.022f, Color.black);
            }
            (string text, string cmd, int v, float x, Material m)[] row =
            {
                ("WHO", "ask", 0, -0.33f, question), ("HOW", "ask", 1, -0.11f, question),
                ("CODE", "ask", 2, 0.11f, question), ("ACCUSE", "accuse", 0, 0.36f, accuse),
            };
            foreach (var r in row)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Cube);
                b.name = $"Intercom_{r.text}";
                b.transform.SetParent(panel, false);
                b.transform.localPosition = new Vector3(r.x, 0.6f, -0.3f);                      // front row, toward the player
                b.transform.localScale = new Vector3((r.text == "ACCUSE" ? 0.11f : 0.075f) / 0.9f, 0.02f / 0.05f, 0.05f / 0.3f);
                b.GetComponent<Renderer>().sharedMaterial = r.m;
                Pressable(b, r.cmd, r.v);
                CapLabel(labels, panel, b.transform, r.text, r.text == "ACCUSE" ? 0.017f : 0.02f, r.text == "ACCUSE" ? Color.black : Color.white);
            }

            // ---- door: hinge on the handle-free edge so it swings into the room
            var door = interact.GetComponentsInChildren<Transform>(true).First(t => t.name == "Door");   // may already sit under DoorHinge
            var hinge = door.parent != null && door.parent.name == "DoorHinge" ? door.parent : null;
            if (hinge == null)
            {
                hinge = new GameObject("DoorHinge").transform;
                hinge.SetParent(interact, false);
                hinge.position = new Vector3(door.position.x + door.lossyScale.x / 2f, 0f, door.position.z);
                door.SetParent(hinge, true);
            }

            // ---- door keypad: 1–9, C, 0, OK + a small display
            var pad = interact.Find("DoorKeypad");
            var keys = new GameObject("DoorKeypad_Keys").transform;
            keys.SetParent(interact, false);
            float face = pad.position.z + pad.lossyScale.z / 2f;                                  // keypad front, facing +Z (the room)
            string[] glyph = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "C", "0", "OK" };
            int[] value = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 0, 11 };
            for (int i = 0; i < 12; i++)
            {
                var k = GameObject.CreatePrimitive(PrimitiveType.Cube);
                k.name = $"Key_{glyph[i]}";
                k.transform.SetParent(keys, false);
                // The player faces -Z here, so their right hand side is world -X: "1 2 3" must run toward -X.
                k.transform.position = new Vector3(pad.position.x - (i % 3 - 1) * 0.042f, pad.position.y + 0.05f - (i / 3) * 0.033f, face + 0.006f);
                k.transform.rotation = Quaternion.Euler(90, 0, 0);                                  // local up = +Z, so a press pushes into the wall
                k.transform.localScale = new Vector3(0.032f, 0.012f, 0.026f);
                k.GetComponent<Renderer>().sharedMaterial = key;
                Pressable(k, "key", value[i]);
                Text(keys, $"Label_{glyph[i]}", glyph[i], k.transform.position + new Vector3(0, 0, 0.0075f), Quaternion.Euler(0, 180, 0), 0.012f, Color.white);
            }
            var display = Text(keys, "Keypad_Display", "LOCKED", new Vector3(pad.position.x, pad.position.y + 0.09f, face + 0.002f), Quaternion.Euler(0, 180, 0), 0.02f, new Color(0.45f, 1f, 0.6f));

            // ---- wipe screen (the server's red monitor on the right wall, D35): percentage next to the title.
            //      Red is allowed here: it is the evidence wipe / server alarm (ART_BRIEF §3).
            var screen = GameObject.Find("Environment/ControlRoom/WipeProgressScreen");
            var pivot = screen.transform.Find("Bar_FillPivot");
            foreach (var t in pivot.GetComponentsInChildren<Transform>(true)) GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0);   // static batching would freeze the bar
            var frame = screen.transform.Find("Frame");
            var percent = Text(screen.transform, "Wipe_Percent", "5%", screen.transform.TransformPoint(new Vector3(0.29f, 0.11f, -0.013f)), screen.transform.rotation, 0.06f, new Color(0.95f, 0.25f, 0.2f), TextAnchor.MiddleRight);
            GameObjectUtility.SetStaticEditorFlags(percent.gameObject, 0);
            // ---- status line: on the intercom panel's back edge, where the player is looking while pressing buttons
            //      (the wipe screen is behind the player's right shoulder now).
            var status = Text(labels, "Intercom_Status", "", panel.TransformPoint(new Vector3(0f, 0.5f, 0.38f)) + panel.up * 0.001f, panel.rotation * Quaternion.Euler(90, 0, 0), 0.02f, new Color(0.92f, 0.92f, 0.92f));   // 40 chars ≈ 0.48 m on a 0.9 m panel

            // ---- game flow
            var flowGo = new GameObject("M4_GameFlow");
            var flow = flowGo.AddComponent<GameFlow>();
            flow.voices = new[] { "Booth1_Voice", "Booth2_Voice", "MonitorSpeaker_Source" }.Select(n => GameObject.Find("AudioAnchors/" + n).GetComponent<AudioSource>()).ToArray();
            flow.booth1Lines = w1; flow.booth2Lines = w2; flow.booth3Lines = ai;
            var narr = new GameObject("Narrator").AddComponent<AudioSource>();
            narr.transform.SetParent(flowGo.transform, false);
            narr.playOnAwake = false; narr.spatialBlend = 0f;                                         // narrator is not in the room
            flow.narrator = narr;
            flow.narration = AssetDatabase.LoadAssetAtPath<AudioClip>($"{M3Dir}/narr_end.wav");
            flow.barPivot = pivot;
            flow.percentText = percent; flow.statusText = status;
            flow.boothButtons = booths;
            flow.doorHinge = hinge;
            flow.keypadDisplay = display;
            flow.alarmSpeaker = frame;

            // ---- pointers: mouse when there is no headset, right-controller ray in the headset
            flowGo.AddComponent<DesktopPointer>();
            var rayGo = new GameObject("RightControllerRay");
            rayGo.transform.SetParent(flowGo.transform, false);
            var line = rayGo.AddComponent<LineRenderer>();
            line.sharedMaterial = ray;
            line.widthMultiplier = 0.004f;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.enabled = false;                                                                     // ControllerRayPointer turns it on in the headset
            var rp = rayGo.AddComponent<ControllerRayPointer>();
            rp.controller = GameObject.Find("OVRCameraRig").GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "RightControllerAnchor");

            // The M2/M3 listening loop would talk over the game: keep it in the scene, switched off.
            var test = GameObject.Find("M2_AudioTest");
            if (test != null) test.SetActive(false);

            Debug.Log($"[Earwitness] M4 game flow set up: 7 intercom buttons, 12 keypad keys, door hinge at {hinge.position}, controller anchor {(rp.controller != null ? "found" : "MISSING")}.");
            return true;
        }

        static PressableButton Pressable(GameObject go, string cmd, int value)
        {
            var p = go.GetComponent<PressableButton>();
            if (p == null) p = go.AddComponent<PressableButton>();
            p.command = cmd;
            p.value = value;
            GameObjectUtility.SetStaticEditorFlags(go, 0);                                           // pressed buttons move
            return p;
        }

        // A label lying on top of a button on the tilted intercom panel, readable by the standing player.
        static void CapLabel(Transform parent, Transform panel, Transform button, string text, float size, Color c)
        {
            float top = button.lossyScale.y / 2f + 0.001f;
            Text(parent, $"Label_{text}", text, button.position + panel.up * top, panel.rotation * Quaternion.Euler(90, 0, 0), size, c);
        }

        static TextMesh Text(Transform parent, string name, string text, Vector3 pos, Quaternion rot, float charHeight, Color c, TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(pos, rot);
            var tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.font = _font;
            tm.fontSize = 64;
            tm.characterSize = charHeight / 6.4f;
            tm.anchor = anchor;
            tm.alignment = TextAlignment.Center;
            tm.color = c;
            go.GetComponent<MeshRenderer>().sharedMaterial = TextMaterial.Get(_font);   // depth-tested (GUI/Text drew through the door)
            return tm;
        }

        static Material Mat(string name, Color c)
        {
            var path = $"{MatDir}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Simple Lit")); AssetDatabase.CreateAsset(m, path); }
            m.SetColor("_BaseColor", c);
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material Unlit(string name, Color c)
        {
            var path = $"{MatDir}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(m, path); }
            m.SetColor("_BaseColor", c);
            EditorUtility.SetDirty(m);
            return m;
        }
    }
}
