// EARWITNESS《耳证》— export the M1 whitebox as OBJ (+MTL) for Marble Chisel (Chisel reads GLB/GLTF/OBJ/FBX; OBJ needs no extra package).
// Two files: the shell Chisel should restyle, and a full layout reference (incl. interactables and figures) for context only.
// Coordinates: world space, metres, Y-up. Unity is left-handed, OBJ is right-handed → X is negated and triangle winding flipped.
// Menu: Earwitness > M1 > Export Whitebox For Chisel (OBJ)
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Earwitness.EditorTools
{
    public static class WhiteboxObjExporter
    {
        const string OutDir = "Exports/Chisel";

        // Objects that are NOT part of the restyled shell (interactables stay in Unity; figures are characters, not set dressing).
        static readonly string[] ShellExcludes = { "Placeholder", "Mannequin", "Mic", "Label_" };

        [MenuItem("Earwitness/M1/Export Whitebox For Chisel (OBJ)")]
        public static void Export()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.path != M1SceneBuilder.ScenePath)
            {
                Debug.LogError($"[Earwitness] Open {M1SceneBuilder.ScenePath} first (active: {scene.path}).");
                return;
            }
            Directory.CreateDirectory(OutDir);
            var env = GameObject.Find("Environment");
            var all = scene.GetRootGameObjects().Where(g => g.name != "OVRCameraRig" && g.name != ChiselProps.RootName); // don't feed Chisel its own props

            var shell = Collect(new[] { env }, excludeShell: true);
            var layout = Collect(all, excludeShell: false);
            string a = Write("earwitness_m1_shell", shell);
            string b = Write("earwitness_m1_layout_reference", layout);
            AssetDatabase.Refresh();
            Debug.Log($"[Earwitness] Chisel export done:\n - {a}\n - {b}");
        }

        static List<MeshFilter> Collect(IEnumerable<GameObject> roots, bool excludeShell)
        {
            var list = new List<MeshFilter>();
            foreach (var root in roots)
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>(false))
            {
                if (mf.sharedMesh == null || mf.GetComponent<TextMesh>() != null) continue;
                if (excludeShell && mf.GetComponentsInParent<Transform>(true).Any(t => ShellExcludes.Any(x => t.name.Contains(x)))) continue;
                list.Add(mf);
            }
            return list;
        }

        static string Write(string baseName, List<MeshFilter> filters)
        {
            var inv = CultureInfo.InvariantCulture;
            var obj = new StringBuilder();
            var mtl = new StringBuilder();
            obj.AppendLine("# EARWITNESS M1 whitebox - metres, Y-up, right-handed (Unity X negated)"); // keep the file pure ASCII for picky importers
            obj.AppendLine($"mtllib {baseName}.mtl");
            var mats = new Dictionary<string, Color>();
            int vBase = 1, nBase = 1, tris = 0;

            foreach (var mf in filters)
            {
                var mesh = mf.sharedMesh;
                var m = mf.transform.localToWorldMatrix;
                var nm = m.inverse.transpose;
                obj.AppendLine($"o {Path(mf.transform)}");
                foreach (var v in mesh.vertices)
                {
                    var w = m.MultiplyPoint3x4(v);
                    obj.AppendLine(string.Format(inv, "v {0:F4} {1:F4} {2:F4}", -w.x, w.y, w.z));
                }
                foreach (var n in mesh.normals)
                {
                    var w = nm.MultiplyVector(n).normalized;
                    obj.AppendLine(string.Format(inv, "vn {0:F4} {1:F4} {2:F4}", -w.x, w.y, w.z));
                }
                var rends = mf.GetComponent<Renderer>();
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    var mat = rends != null && s < rends.sharedMaterials.Length ? rends.sharedMaterials[s] : null;
                    string mname = mat != null ? mat.name : "Default";
                    if (!mats.ContainsKey(mname))
                        mats[mname] = mat != null && mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : Color.gray;
                    obj.AppendLine($"usemtl {mname}");
                    var idx = mesh.GetTriangles(s);
                    for (int i = 0; i < idx.Length; i += 3)
                    {
                        // Flip winding (0,2,1) because X was mirrored.
                        int a = idx[i] , b = idx[i + 2], c = idx[i + 1];
                        obj.AppendLine($"f {a + vBase}//{a + nBase} {b + vBase}//{b + nBase} {c + vBase}//{c + nBase}");
                        tris++;
                    }
                }
                vBase += mesh.vertexCount;
                nBase += mesh.normals.Length;
            }

            foreach (var kv in mats)
            {
                var c = kv.Value;
                mtl.AppendLine($"newmtl {kv.Key}");
                mtl.AppendLine(string.Format(inv, "Kd {0:F3} {1:F3} {2:F3}", c.r, c.g, c.b));
                mtl.AppendLine(string.Format(inv, "d {0:F3}", c.a));
                mtl.AppendLine();
            }
            File.WriteAllText($"{OutDir}/{baseName}.obj", obj.ToString());
            File.WriteAllText($"{OutDir}/{baseName}.mtl", mtl.ToString());
            return $"{OutDir}/{baseName}.obj — objects={filters.Count}, triangles={tris}, materials={mats.Count}";
        }

        static string Path(Transform t)
        {
            var parts = new List<string>();
            for (var x = t; x != null; x = x.parent) parts.Add(x.name.Replace(' ', '_'));
            parts.Reverse();
            return string.Join("/", parts);
        }
    }
}
