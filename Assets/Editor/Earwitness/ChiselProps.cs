// EARWITNESS《耳证》— place the Marble Chisel prop geometry (GLB, imported by glTFast) into the M1 scene.
// The GLB also contains our own whitebox shell (Chisel echoes its input) and Chisel's camera bookmarks: both are skipped.
// Props are display-only: no colliders, whitebox keeps collision + acoustic geometry (ART_BRIEF §7, WORKFLOW D16).
// Menu: Earwitness > M1 > Place Chisel Props. Also called by M1SceneBuilder.Build when the GLB exists.
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Earwitness.EditorTools
{
    public static class ChiselProps
    {
        public const string GlbPath = "Assets/Art/Chisel/earwitness_chisel_props_v1.glb";
        public const string RootName = "Environment_ChiselProps";
        const string MatPath = "Assets/Materials/M1/M1_ChiselProp.mat";
        const float GlassZ = 2.05f;
        static readonly float[] BoothX = { -1.6f, 0f, 1.6f };

        // Subtrees we never place.
        static readonly string[] SkipRoots = { "earwitness_m1_shell.obj", "Placed cameras", "Hero cameras" };

        // Hidden (SetActive false, still in the hierarchy) because they duplicate a Unity interactable or break ART_BRIEF §2.
        static readonly Dictionary<string, string> Hide = new Dictionary<string, string>
        {
            { "Studio Monitor Speaker", "duplicates Interactables/MonitorSpeaker" },
            { "Booth Selector Switchbox", "a second, non-interactive set of booth buttons next to IntercomPanel" },
            { "Console Mixing Panel", "intersects Interactables/IntercomPanel" },
            { "Ajar Door Leaf", "the door is locked in the story; Interactables/Door is the door" },
            { "Wall Access Keypad Housing", "duplicates Interactables/DoorKeypad" },
            { "Wall Access Keypad Screen", "duplicates Interactables/DoorKeypad" },
            { "Warning Monitor Progress Bar Frame", "a second progress bar; WipeProgressScreen must be the only one" },
            { "Under Center Window Crooked Foam", "covers the bottom of booth 2's window only; the three booths must look alike" },
            { "Under Center Window Crooked Foam Tape Strip", "belongs to the foam above" },
        };

        // Small world-space nudges (metres) for props that overlap an interactable.
        static readonly Dictionary<string, (Vector3 offset, string why)> Nudge = new Dictionary<string, (Vector3, string)>
        {
            { "Back Left Wall Call-Center Script Chart", (new Vector3(0.15f, 0, 0), "covered a corner of Interactables/DoorKeypad") },
            { "Operator Swivel Chair", (new Vector3(0.496f, 0, -1.724f), "Fengkai moved it against the door wall (2026-12-01); it stood 0.24 m beside the player's spot") },
        };

        [MenuItem("Earwitness/M1/Place Chisel Props")]
        public static void PlaceInActiveScene()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != M1SceneBuilder.ScenePath)
            {
                Debug.LogError($"[Earwitness] Open {M1SceneBuilder.ScenePath} first (active: {scene.path}).");
                return;
            }
            var old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);
            if (Place() == null) return;
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[Earwitness] Scene after Chisel props: " + M1SceneBuilder.Stats());
        }

        /// <summary>Instantiates the Chisel props into the active scene. Returns null if the GLB is not in the project.</summary>
        public static GameObject Place()
        {
            var src = AssetDatabase.LoadAssetAtPath<GameObject>(GlbPath);
            if (src == null) { Debug.Log($"[Earwitness] No Chisel GLB at {GlbPath}; whitebox only."); return null; }

            var root = (GameObject)PrefabUtility.InstantiatePrefab(src);
            PrefabUtility.UnpackPrefabInstance(root, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            root.name = RootName;

            foreach (var t in root.GetComponentsInChildren<Transform>(true).Where(t => SkipRoots.Contains(t.name)).ToList())
                if (t != null) Object.DestroyImmediate(t.gameObject);

            var log = new List<string>();
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                if (Hide.TryGetValue(t.name, out var why)) { t.gameObject.SetActive(false); log.Add($"hidden  {t.name}: {why}"); }
                if (Nudge.TryGetValue(t.name, out var n)) { t.position += n.offset; log.Add($"moved   {t.name} by {n.offset}: {n.why}"); }
            }

            RenumberBooths(root, log);

            var mat = PropMaterial();
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                r.sharedMaterials = Enumerable.Repeat(mat, r.sharedMaterials.Length).ToArray();
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // the scene has no shadowing light
            }
            foreach (var c in root.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);

            // Chisel's booth mic setups replace the whitebox mic stands (same role, better silhouette).
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
                if ((t.name == "MicStand" || t.name == "Mic") && t.parent != null && t.parent.name.StartsWith("Booth"))
                { t.gameObject.SetActive(false); log.Add($"hidden  whitebox {t.parent.name}/{t.name}: replaced by Chisel mic setup"); }

            long tris = root.GetComponentsInChildren<MeshFilter>(false).Where(f => f.sharedMesh != null)
                .Sum(f => Enumerable.Range(0, f.sharedMesh.subMeshCount).Sum(s => (long)f.sharedMesh.GetIndexCount(s) / 3));
            Debug.Log($"[Earwitness] Chisel props placed: {tris:N0} visible triangles.\n" + string.Join("\n", log));
            return root;
        }

        // Chisel numbered the booths from the mirrored side. Rename every "Booth N ..." node inside the booth area
        // by the booth it actually sits in (nearest centre in Unity X), so names match the whitebox and the audio anchors.
        static void RenumberBooths(GameObject root, List<string> log)
        {
            var rx = new Regex(@"^Booth (\d)(\b.*)$");
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                var m = rx.Match(t.name);
                if (!m.Success) continue;
                var rends = t.GetComponentsInChildren<Renderer>(true);
                if (rends.Length == 0) continue;
                var b = rends[0].bounds;
                foreach (var r in rends) b.Encapsulate(r.bounds);
                if (b.center.z <= GlassZ) continue; // console-side objects keep their names
                int k = Enumerable.Range(0, 3).OrderBy(i => Mathf.Abs(BoothX[i] - b.center.x)).First() + 1;
                string name = $"Booth{k}{m.Groups[2].Value}";
                if (m.Groups[1].Value != k.ToString()) log.Add($"renamed {t.name} → {name} (x={b.center.x:F2})");
                t.name = name;
            }
        }

        static Material PropMaterial()
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(MatPath);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Simple Lit"));
                AssetDatabase.CreateAsset(m, MatPath);
            }
            m.SetColor("_BaseColor", new Color(0.46f, 0.47f, 0.5f)); // untextured Chisel "Graybox"; real materials come later
            EditorUtility.SetDirty(m);
            return m;
        }
    }
}
