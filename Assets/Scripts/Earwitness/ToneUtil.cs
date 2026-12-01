// EARWITNESS《耳证》— tiny procedural UI sounds (M4 placeholders; no audio assets needed).
using UnityEngine;

namespace Earwitness
{
    public static class ToneUtil
    {
        const int Rate = 24000;
        static AudioClip _click, _alarm, _shutdown, _granted, _denied;

        public static AudioClip Click => Get(ref _click, () => Make("click", 0.03f, t => Mathf.Sin(2 * Mathf.PI * 1800 * t) * Env(t, 0.03f)));
        public static AudioClip Alarm => Get(ref _alarm, () => Make("alarm", 0.6f, t => Mathf.Sign(Mathf.Sin(2 * Mathf.PI * (t % 0.2f < 0.1f ? 880 : 660) * t)) * 0.35f * Env(t, 0.6f)));
        public static AudioClip Granted => Get(ref _granted, () => Make("granted", 0.35f, t => Mathf.Sin(2 * Mathf.PI * (t < 0.15f ? 880 : 1320) * t) * 0.5f * Env(t, 0.35f)));
        public static AudioClip Denied => Get(ref _denied, () => Make("denied", 0.3f, t => Mathf.Sin(2 * Mathf.PI * 220 * t) * 0.5f * Env(t, 0.3f)));
        // A falling tone plus a little hiss: the AI agent's speaker powering down.
        public static AudioClip Shutdown => Get(ref _shutdown, () => Make("shutdown", 1.0f, t =>
            (Mathf.Sin(2 * Mathf.PI * Mathf.Lerp(600, 60, t) * t) * 0.5f + (Random.value - 0.5f) * 0.15f * (1 - t)) * Env(t, 1.0f)));

        // Unity null check on purpose: a scene reload unloads these runtime clips, and a C# null-coalescing check cannot see a destroyed object.
        static AudioClip Get(ref AudioClip field, System.Func<AudioClip> make)
        {
            if (field == null) field = make();
            return field;
        }

        public static void PlayAt(AudioClip clip, Vector3 pos, float volume = 1f) => AudioSource.PlayClipAtPoint(clip, pos, volume);

        static float Env(float t, float dur) => Mathf.Clamp01(t / 0.005f) * Mathf.Clamp01((dur - t) / 0.05f);

        static AudioClip Make(string name, float seconds, System.Func<float, float> f)
        {
            int n = Mathf.CeilToInt(seconds * Rate);
            var data = new float[n];
            for (int i = 0; i < n; i++) data[i] = f(i / (float)Rate);
            var clip = AudioClip.Create("tone_" + name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
