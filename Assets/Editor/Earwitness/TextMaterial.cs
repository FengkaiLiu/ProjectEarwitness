// EARWITNESS《耳证》— shared material for every 3D TextMesh label (booth numbers, intercom, keypad, wipe screen, analyser).
// Uses Earwitness/Text3D instead of the font's built-in GUI/Text material, so labels are hidden by nearer geometry
// (the opened door used to show the keypad digits through it on Quest).
using UnityEditor;
using UnityEngine;

namespace Earwitness.EditorTools
{
    public static class TextMaterial
    {
        public const string AssetPath = "Assets/Materials/M_Text3D.mat";

        public static Material Get(Font font)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(AssetPath);
            if (m == null)
            {
                var shader = Shader.Find("Earwitness/Text3D");
                if (shader == null) throw new System.Exception("Shader Earwitness/Text3D not found (Assets/Shaders/Text3D.shader).");
                m = new Material(shader);
                AssetDatabase.CreateAsset(m, AssetPath);
            }
            m.mainTexture = font.material.mainTexture;
            EditorUtility.SetDirty(m);
            return m;
        }
    }
}
