// EARWITNESS《耳证》— M1 whitebox: tutorial level "声音工厂" (control room + three frosted-glass booths).
// Spec: docs/design/Chunk 7 (M1 + 场景布局). Real-world metres; player stands at origin facing +Z.
// Menu: Earwitness > M1 > Build Whitebox Scene. Batch: -executeMethod Earwitness.EditorTools.M1SceneBuilder.BuildBatch
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Earwitness.EditorTools
{
    public static class M1SceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/M1_SoundFactory.unity";
        const string MatDir = "Assets/Materials/M1";

        // ---- Layout constants (metres) ----
        const float RoomHalfW = 2.5f;     // control room x ∈ [-2.5, 2.5]
        const float RoomBackZ = -2.0f;    // door wall
        const float GlassZ = 2.05f;       // frosted-glass wall between control room and booths
        const float BoothBackZ = 4.1f;    // booths are 2 m deep
        const float Height = 2.8f;
        const float Wall = 0.1f;
        static readonly float[] BoothX = { -1.6f, 0f, 1.6f };      // booth 1, 2, 3 centres (left → right)
        const float WinW = 1.3f, WinBottom = 0.9f, WinTop = 2.2f;

        static Material _wall, _boothWall, _floor, _desk, _glass, _panelLight, _figure, _mannequin, _metal, _screen, _screenFill, _accent, _doorMat, _speaker;

        [MenuItem("Earwitness/M1/Build Whitebox Scene")]
        public static void Build()
        {
            System.IO.Directory.CreateDirectory("Assets/Scenes");
            System.IO.Directory.CreateDirectory(MatDir);
            MakeMaterials();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var env = new GameObject("Environment").transform;
            var control = Child(env, "ControlRoom");
            var booths = Child(env, "Booths");
            var interact = new GameObject("Interactables").transform;
            var audio = new GameObject("AudioAnchors").transform; // consumed by M2 (spatial audio)

            BuildRig();
            BuildControlRoomShell(control);
            BuildGlassWall(control);
            BuildConsole(control, interact, audio);
            BuildProgressScreen(control);
            BuildDoor(control, interact);
            for (int i = 0; i < 3; i++) BuildBooth(booths, audio, i);

            MarkStatic(env.gameObject);
            ChiselProps.Place();                                                                 // display-only props from Marble Chisel, if imported
            M1Lighting.Setup();                                                                  // baked lights + probes (Unity built-in only, WORKFLOW D21)
            bool hasAudio = M2AudioSetup.Setup();                                                   // M2: HRTF sources + acoustic geometry/map (needs the test clips)
            if (hasAudio) M4FlowSetup.Setup();                                                     // M4: intercom, keypad, door, game flow (needs the M3 lines)
            if (hasAudio) M5AnalyzerSetup.Setup();                                                 // M5: hand-held voice analyser (needs the features JSON)
            M1Lighting.AnchorOutsideProbes();                                                    // again, now that M4/M5 objects exist
            EditorSceneManager.SaveScene(scene, ScenePath);

            // M1 becomes the boot scene; keep M0 in the list but disabled.
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true),
                new EditorBuildSettingsScene(M0SceneBuilder.ScenePath, false),
            };
            AssetDatabase.SaveAssets();
            Debug.Log("[Earwitness] M1 scene saved: " + ScenePath + "\n" + Stats());
            M1Lighting.Bake(hasAudio ? () => M2AudioSetup.BakeAcoustics() : (Action)null);           // async in the editor; lighting, then acoustics
        }

        public static void BuildBatch()
        {
            try { Build(); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        // ---------------------------------------------------------------- rig (lighting lives in M1Lighting.cs)
        static void BuildRig()
        {
            var path = AssetDatabase.FindAssets("OVRCameraRig t:Prefab").Select(AssetDatabase.GUIDToAssetPath)
                .FirstOrDefault(p => p.EndsWith("/OVRCameraRig.prefab"));
            if (path == null) throw new Exception("OVRCameraRig.prefab not found");
            var rig = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));
            rig.name = "OVRCameraRig";
            var mgr = rig.GetComponent<OVRManager>();
            if (mgr != null) mgr.trackingOriginType = OVRManager.TrackingOrigin.FloorLevel;
        }

        // ---------------------------------------------------------------- control room
        static void BuildControlRoomShell(Transform parent)
        {
            float depth = GlassZ - RoomBackZ, midZ = (GlassZ + RoomBackZ) / 2f;
            Box(parent, "Floor", new Vector3(0, -0.05f, midZ), new Vector3(RoomHalfW * 2, 0.1f, depth), _floor);
            Box(parent, "Ceiling", new Vector3(0, Height + 0.05f, midZ), new Vector3(RoomHalfW * 2, 0.1f, depth), _wall);
            Box(parent, "Wall_Left", new Vector3(-RoomHalfW - Wall / 2, Height / 2, midZ), new Vector3(Wall, Height, depth), _wall);
            Box(parent, "Wall_Right", new Vector3(RoomHalfW + Wall / 2, Height / 2, midZ), new Vector3(Wall, Height, depth), _wall);
            // Back wall with a 1.0 m × 2.1 m door opening at x = 0.
            float bz = RoomBackZ - Wall / 2;
            Box(parent, "Wall_Back_L", new Vector3(-1.5f, Height / 2, bz), new Vector3(2.0f, Height, Wall), _wall);
            Box(parent, "Wall_Back_R", new Vector3(1.5f, Height / 2, bz), new Vector3(2.0f, Height, Wall), _wall);
            Box(parent, "Wall_Back_Lintel", new Vector3(0, (2.1f + Height) / 2, bz), new Vector3(1.0f, Height - 2.1f, Wall), _wall);
        }

        static void BuildGlassWall(Transform parent)
        {
            var wall = Child(parent, "GlassWall");
            float z = GlassZ;
            float winMidY = (WinBottom + WinTop) / 2, winH = WinTop - WinBottom;
            Box(wall, "Band_Bottom", new Vector3(0, WinBottom / 2, z), new Vector3(RoomHalfW * 2, WinBottom, Wall), _wall);
            Box(wall, "Band_Top", new Vector3(0, (WinTop + Height) / 2, z), new Vector3(RoomHalfW * 2, Height - WinTop, Wall), _wall);
            // Pillars between/outside the three windows.
            var edges = new List<float> { -RoomHalfW };
            foreach (var cx in BoothX) { edges.Add(cx - WinW / 2); edges.Add(cx + WinW / 2); }
            edges.Add(RoomHalfW);
            for (int i = 0; i < edges.Count; i += 2)
            {
                float a = edges[i], b = edges[i + 1];
                if (b - a < 0.01f) continue;
                Box(wall, $"Pillar_{i / 2}", new Vector3((a + b) / 2, winMidY, z), new Vector3(b - a, winH, Wall), _wall);
            }
            for (int i = 0; i < 3; i++)
            {
                var pane = Box(wall, $"FrostedGlass_Booth{i + 1}", new Vector3(BoothX[i], winMidY, z), new Vector3(WinW, winH, 0.02f), _glass);
                pane.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                // Booth number above each window (digits only; CJK font comes with M4 UI).
                Label(wall, $"Label_Booth{i + 1}", (i + 1).ToString(), new Vector3(BoothX[i], WinTop + 0.12f, z - Wall / 2 - 0.01f), 0.18f);
            }
        }

        static void BuildConsole(Transform parent, Transform interact, Transform audio)
        {
            var console = Child(parent, "Console");
            // Desk: 2.4 m wide, 0.75 m tall, front edge 0.55 m in front of the player (comfortable standing reach).
            Box(console, "Desk", new Vector3(0, 0.375f, 0.9f), new Vector3(2.4f, 0.75f, 0.7f), _desk);

            // Intercom panel, tilted towards the player, with one talk button per booth.
            var panel = Box(interact, "IntercomPanel", new Vector3(0, 0.79f, 0.75f), new Vector3(0.9f, 0.05f, 0.3f), _metal);
            panel.transform.rotation = Quaternion.Euler(-15f, 0, 0);
            for (int i = 0; i < 3; i++)
            {
                var btn = Box(panel.transform, $"Intercom_Button_Booth{i + 1}", Vector3.zero, Vector3.one, _accent);
                btn.transform.localPosition = new Vector3((i - 1) * 0.28f, 0.6f, 0f);           // local units of the 0.9×0.05×0.3 panel
                btn.transform.localScale = new Vector3(0.09f / 0.9f, 0.03f / 0.05f, 0.09f / 0.3f);
                btn.transform.localRotation = Quaternion.identity;
            }

            // Monitor speaker on the LEFT end of the console. Booth 3 is on the RIGHT → "声源位置不符" clue (Chunk 7 场景布局).
            var spk = Box(interact, "MonitorSpeaker", new Vector3(-1.0f, 0.75f + 0.175f, 1.05f), new Vector3(0.22f, 0.35f, 0.22f), _speaker);
            spk.transform.rotation = Quaternion.Euler(0, -40f, 0);                                  // local -Z (cone side) turned toward the player
            var cone = Cyl(spk.transform, "Cone", Vector3.zero, Vector3.one, _metal);
            cone.transform.localPosition = new Vector3(0, 0.1f, -0.51f);
            cone.transform.localRotation = Quaternion.Euler(90, 0, 0);
            cone.transform.localScale = new Vector3(0.6f, 0.02f, 0.35f);
            UnityEngine.Object.DestroyImmediate(cone.GetComponent<Collider>());
            Anchor(audio, "MonitorSpeaker_Source", spk.transform.position + new Vector3(0, 0.03f, 0)); // where booth 3's voice really plays (M2)
        }

        // The evidence-wipe screen IS the server's red warning monitor on the right wall, next to the rack (Fengkai 2026-12-01,
        // WORKFLOW D35): the server is what is deleting the evidence. Pose matches Chisel's "Warning Monitor Display Panel"
        // (centre x 2.42 / y 1.46 / z -0.52, 0.70 × 0.40 m, facing the room); our screen sits 1 cm in front of it.
        static readonly Vector3 WipeScreenPos = new Vector3(RoomHalfW - 0.1f, 1.46f, -0.52f);
        static readonly Quaternion WipeScreenRot = Quaternion.Euler(0, 90, 0);                   // local -Z (the face) → world -X, into the room
        const float WipeW = 0.66f, WipeH = 0.38f, WipeBarW = 0.58f;

        static void BuildProgressScreen(Transform parent)
        {
            var root = Child(parent, "WipeProgressScreen");
            root.SetPositionAndRotation(WipeScreenPos, WipeScreenRot);
            LocalBox(root, "Frame", Vector3.zero, new Vector3(WipeW, WipeH, 0.02f), _screen);
            LocalBox(root, "Bar_Back", new Vector3(0, 0f, -0.012f), new Vector3(WipeBarW, 0.07f, 0.005f), _metal);
            // Fill pivots from the left edge so M4 can drive progress by scaling X (0..1 of the bar).
            var pivot = new GameObject("Bar_FillPivot").transform;
            pivot.SetParent(root, false);
            pivot.localPosition = new Vector3(-WipeBarW / 2, 0f, -0.016f);
            var fill = LocalBox(pivot, "Bar_Fill", new Vector3(WipeBarW / 2, 0, 0), new Vector3(WipeBarW, 0.07f, 0.005f), _screenFill);
            pivot.localScale = new Vector3(0.05f, 1, 1);                                          // 5 % at start
            UnityEngine.Object.DestroyImmediate(fill.GetComponent<Collider>());
            LocalLabel(root, "Label_Title", "EVIDENCE WIPE", new Vector3(-WipeBarW / 2, 0.11f, -0.013f), 0.055f, TextAnchor.MiddleLeft, new Color(0.95f, 0.95f, 0.95f));
            LocalLabel(root, "Label_Server", "SERVER: DELETING RECORDINGS", new Vector3(0, -0.11f, -0.013f), 0.03f, TextAnchor.MiddleCenter, new Color(0.75f, 0.75f, 0.78f));
        }

        static GameObject LocalBox(Transform parent, string name, Vector3 localPos, Vector3 size, Material m)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go;
        }

        static void LocalLabel(Transform parent, string name, string text, Vector3 localPos, float charHeight, TextAnchor anchor, Color c)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;                                               // local identity: TextMesh faces the screen side (-Z)
            var tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.anchor = anchor;
            tm.fontSize = 64;
            tm.characterSize = charHeight / 6.4f;
            tm.color = c;
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tm.font = font;
            go.GetComponent<MeshRenderer>().sharedMaterial = TextMaterial.Get(font);   // depth-tested (GUI/Text drew through the door)
        }

        static void BuildDoor(Transform parent, Transform interact)
        {
            // Door behind the player (locked remotely); keypad on the wall beside it.
            var door = Box(interact, "Door", new Vector3(0, 1.04f, RoomBackZ + 0.03f), new Vector3(0.95f, 2.08f, 0.05f), _doorMat);
            var handle = Box(door.transform, "Handle", Vector3.zero, Vector3.one, _metal);
            handle.transform.localPosition = new Vector3(-0.38f, -0.02f, 0.9f);
            handle.transform.localScale = new Vector3(0.12f, 0.015f, 0.8f);
            Box(interact, "DoorKeypad", new Vector3(0.75f, 1.3f, RoomBackZ + 0.02f), new Vector3(0.15f, 0.22f, 0.04f), _metal);
        }

        // ---------------------------------------------------------------- booths
        static void BuildBooth(Transform parent, Transform audio, int i)
        {
            float cx = BoothX[i];
            float left = i == 0 ? -RoomHalfW : (BoothX[i - 1] + cx) / 2;
            float right = i == 2 ? RoomHalfW : (BoothX[i + 1] + cx) / 2;
            float w = right - left, mid = (left + right) / 2;
            float d = BoothBackZ - GlassZ, mz = (BoothBackZ + GlassZ) / 2;
            var booth = Child(parent, $"Booth{i + 1}");

            Box(booth, "Floor", new Vector3(mid, -0.05f, mz), new Vector3(w, 0.1f, d), _floor);
            Box(booth, "Ceiling", new Vector3(mid, Height + 0.05f, mz), new Vector3(w, 0.1f, d), _boothWall);
            Box(booth, "Wall_Back", new Vector3(mid, Height / 2, BoothBackZ + Wall / 2), new Vector3(w, Height, Wall), _boothWall);
            Box(booth, "Wall_Right", new Vector3(right + (i == 2 ? Wall / 2 : 0), Height / 2, mz), new Vector3(Wall, Height, d), _boothWall);
            if (i == 0) Box(booth, "Wall_Left", new Vector3(left - Wall / 2, Height / 2, mz), new Vector3(Wall, Height, d), _boothWall);

            // Emissive light panel on the back wall → silhouettes through frosted glass, zero real-time light cost.
            var lp = Box(booth, "LightPanel", new Vector3(mid, 1.45f, BoothBackZ - 0.01f), new Vector3(w - 0.15f, 2.1f, 0.02f), _panelLight); // full-width so side booths stay backlit from the centre
            UnityEngine.Object.DestroyImmediate(lp.GetComponent<Collider>());

            // Mic stand.
            var stand = Cyl(booth, "MicStand", new Vector3(cx - 0.3f, 0.75f, GlassZ + 0.6f), new Vector3(0.03f, 0.75f, 0.03f), _metal);
            Sphere(stand.transform.parent, "Mic", new Vector3(cx - 0.3f, 1.55f, GlassZ + 0.55f), 0.06f, _metal);

            // Figure: booths 1–2 hold human placeholders (真人证人); booth 3 holds a mannequin on a stand (AI 代理的"人影").
            var figPos = new Vector3(cx, 0, GlassZ + 1.0f);
            var fig = Child(booth, i < 2 ? $"Witness{i + 1}_Placeholder" : "Booth3_Mannequin");
            fig.position = figPos;
            fig.rotation = Quaternion.Euler(0, 180f, 0);                                          // face the glass / player
            bool mannequin = i == 2;
            var mat = mannequin ? _mannequin : _figure;
            if (mannequin)
            {
                Cyl(fig, "StandBase", figPos + new Vector3(0, 0.02f, 0), new Vector3(0.4f, 0.02f, 0.4f), _metal);
                Cyl(fig, "StandPole", figPos + new Vector3(0, 0.25f, 0), new Vector3(0.04f, 0.25f, 0.04f), _metal);
            }
            // Torso capsule 1.0 m tall from 0.5 → 1.5 m (mannequin starts at its pole top), head 0.22 m at ~1.62 m.
            var torso = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            torso.name = "Body"; torso.transform.SetParent(fig, false);
            torso.transform.localPosition = new Vector3(0, mannequin ? 1.0f : 0.78f, 0);
            torso.transform.localScale = mannequin ? new Vector3(0.42f, 0.5f, 0.28f) : new Vector3(0.44f, 0.78f, 0.3f);
            torso.GetComponent<Renderer>().sharedMaterial = mat;
            Sphere(fig, "Head", figPos + new Vector3(0, 1.62f, 0), 0.22f, mat);

            // Audio anchors at mouth height (M2). Booth 3's anchor is only where the player EXPECTS the voice.
            Anchor(audio, mannequin ? "Booth3_ApparentVoice" : $"Booth{i + 1}_Voice", figPos + new Vector3(0, 1.55f, 0));
        }

        // ---------------------------------------------------------------- helpers
        static void MakeMaterials()
        {
            // Colours follow the Chisel renders of the control room (blue-grey paint, charcoal carpet tiles, dark laminate desk;
            // see ART_BRIEF §3 and docs/art_ref). Booths: warm off-white per ART_BRIEF (the Chisel booth renders came out black).
            _wall = Mat("M1_Wall", new Color(0.38f, 0.47f, 0.56f));
            _boothWall = Mat("M1_BoothWall", new Color(0.72f, 0.68f, 0.6f));
            _floor = Mat("M1_Floor", new Color(0.2f, 0.2f, 0.21f));
            _desk = Mat("M1_Desk", new Color(0.2f, 0.18f, 0.16f));
            _speaker = Mat("M1_SpeakerBlack", new Color(0.06f, 0.06f, 0.065f));
            _metal = Mat("M1_Metal", new Color(0.4f, 0.42f, 0.45f));
            _accent = Mat("M1_Accent_Button", new Color(0.95f, 0.55f, 0.15f));
            _accent.EnableKeyword("_EMISSION");                                                   // amber talk buttons stay readable in the dark room
            _accent.SetColor("_EmissionColor", new Color(0.45f, 0.25f, 0.05f));
            _accent.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;  // URP keeps _EMISSION only if a flag is emissive; not static, so no bake impact
            _doorMat = Mat("M1_Door", new Color(0.35f, 0.3f, 0.28f));
            _figure = Mat("M1_Figure", new Color(0.3f, 0.28f, 0.27f));
            _mannequin = Mat("M1_Mannequin", new Color(0.33f, 0.3f, 0.28f));                     // near-identical on purpose
            _screen = Mat("M1_Screen", new Color(0.05f, 0.06f, 0.08f));
            _panelLight = Unlit("M1_BoothLightPanel", new Color(1.0f, 0.95f, 0.85f));
            _screenFill = Unlit("M1_ScreenFill", new Color(0.9f, 0.15f, 0.12f));
            _glass = Glass("M1_FrostedGlass", new Color(0.9f, 0.93f, 0.95f, 0.62f));
        }

        static Material Mat(string name, Color c)
        {
            var m = LoadOrCreate(name, "Universal Render Pipeline/Simple Lit");
            m.SetColor("_BaseColor", c);
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material Unlit(string name, Color c)
        {
            var m = LoadOrCreate(name, "Universal Render Pipeline/Unlit");
            m.SetColor("_BaseColor", c);
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material Glass(string name, Color c)
        {
            var m = LoadOrCreate(name, "Universal Render Pipeline/Simple Lit");
            m.SetFloat("_Surface", 1f);                // Transparent
            m.SetFloat("_Blend", 0f);                  // Alpha
            m.SetFloat("_SrcBlend", (float)BlendMode.One);          // URP default "preserve specular" premultiplies in-shader → One (URP's validator rewrites SrcAlpha to this anyway)
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetFloat("_Smoothness", 0.2f);           // frosted, not mirror
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.SetOverrideTag("RenderType", "Transparent");
            m.SetColor("_BaseColor", c);
            m.SetColor("_Color", c);                   // legacy property the lightmapper reads for transmission (alpha 0.62 → light passes partly)
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material LoadOrCreate(string name, string shader)
        {
            var path = $"{MatDir}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find(shader));
                AssetDatabase.CreateAsset(m, path);
            }
            else if (m.shader.name != shader) m.shader = Shader.Find(shader);
            return m;
        }

        static Transform Child(Transform parent, string name)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            return t;
        }

        static GameObject Box(Transform parent, string name, Vector3 worldPos, Vector3 size, Material m)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = worldPos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go;
        }

        static GameObject Cyl(Transform parent, string name, Vector3 worldPos, Vector3 scale, Material m)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = worldPos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go;
        }

        static GameObject Sphere(Transform parent, string name, Vector3 worldPos, float diameter, Material m)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = worldPos;
            go.transform.localScale = Vector3.one * diameter;
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go;
        }

        static void Anchor(Transform parent, string name, Vector3 worldPos)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.position = worldPos;
        }

        static void Label(Transform parent, string name, string text, Vector3 worldPos, float charHeight)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = worldPos;
            go.transform.rotation = Quaternion.identity;                                         // text faces -Z (toward player)
            var tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.fontSize = 64;
            tm.characterSize = charHeight / 6.4f;
            tm.color = new Color(0.95f, 0.95f, 0.95f);
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tm.font = font;
            go.GetComponent<MeshRenderer>().sharedMaterial = TextMaterial.Get(font);   // depth-tested (GUI/Text drew through the door)
        }

        static void MarkStatic(GameObject root)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic);
        }

        public static string Stats()
        {
            long tris = 0; int renderers = 0, colliders = 0;
            foreach (var mf in UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
            {
                if (mf.sharedMesh == null) continue;
                for (int s = 0; s < mf.sharedMesh.subMeshCount; s++) tris += mf.sharedMesh.GetIndexCount(s) / 3;
                renderers++;
            }
            colliders = UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsSortMode.None).Length;
            var mats = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).SelectMany(r => r.sharedMaterials).Where(m => m != null).Distinct().Count();
            return $"triangles={tris:N0} (Quest 3 budget 1.3–1.8M/frame), meshRenderers={renderers}, colliders={colliders}, materials={mats}";
        }
    }
}
