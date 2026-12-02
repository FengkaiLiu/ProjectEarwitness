// EARWITNESS《耳证》— keeps the shared Text3D material pointed at the dynamic font atlas.
// TextMesh fills the font texture on demand; if the atlas is rebuilt, the material must follow it.
using UnityEngine;

namespace Earwitness
{
    public static class TextMeshTextureSync
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            Sync();
            Font.textureRebuilt -= OnRebuilt;
            Font.textureRebuilt += OnRebuilt;
        }

        static void OnRebuilt(Font _) => Sync();

        static void Sync()
        {
            foreach (var tm in Object.FindObjectsByType<TextMesh>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var r = tm.GetComponent<MeshRenderer>();
                if (tm.font == null || r == null || r.sharedMaterial == null || r.sharedMaterial.shader.name != "Earwitness/Text3D") continue;
                var tex = tm.font.material.mainTexture;
                if (r.sharedMaterial.mainTexture != tex) r.sharedMaterial.mainTexture = tex;
            }
        }
    }
}
