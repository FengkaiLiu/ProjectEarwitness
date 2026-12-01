// EARWITNESS《耳证》— M2/M3 listening test driver (not the M4 gameplay flow).
// Booth 1 and 2 play from the figures with booth acoustics; "booth 3" plays from the control-room monitor speaker, dry.
// With M3 lines assigned, each round plays one script beat (开场 → 你是谁 → 怎么来的 → 门禁密码 → 结尾) for booth 1, 2, 3;
// without them it plays each source's own clip. Auto-cycles so it also works in the headset with no input.
// Keyboard (editor): 1/2/3 play that booth's current line, N skips to the next beat, Space toggles auto.
using UnityEngine;

namespace Earwitness
{
    public class M2AudioTest : MonoBehaviour
    {
        [Tooltip("Booth 1, booth 2, booth 3 (the last one is the monitor speaker source).")]
        public AudioSource[] voices = new AudioSource[3];
        [Tooltip("Optional M3 script lines per booth, in beat order. Empty → play each source's own clip.")]
        public AudioClip[] booth1Lines, booth2Lines, booth3Lines;
        public bool autoCycle = true;
        [Tooltip("Silence between two voices, seconds.")]
        public float gap = 1.2f;

        int _next, _beat;
        float _wait = 1.0f;

        AudioClip[] Lines(int i) => i == 0 ? booth1Lines : i == 1 ? booth2Lines : booth3Lines;

        void Update()
        {
            for (int i = 0; i < voices.Length; i++)
                if (Input.GetKeyDown(KeyCode.Alpha1 + i)) { autoCycle = false; Play(i); }
            if (Input.GetKeyDown(KeyCode.N)) { _beat++; _next = 0; }
            if (Input.GetKeyDown(KeyCode.Space)) autoCycle = !autoCycle;

            if (!autoCycle || AnyPlaying()) return;
            _wait -= Time.deltaTime;
            if (_wait > 0f) return;
            Play(_next);
            _next = (_next + 1) % voices.Length;
            if (_next == 0) _beat++;
            _wait = gap;
        }

        bool AnyPlaying()
        {
            foreach (var v in voices) if (v != null && v.isPlaying) return true;
            return false;
        }

        void Play(int i)
        {
            foreach (var v in voices) if (v != null) v.Stop();
            var src = voices[i];
            if (src == null) return;
            var lines = Lines(i);
            if (lines != null && lines.Length > 0)
            {
                int beats = Mathf.Max(booth1Lines?.Length ?? 0, booth2Lines?.Length ?? 0, booth3Lines?.Length ?? 0);
                var clip = lines[_beat % beats < lines.Length ? _beat % beats : lines.Length - 1];
                if (_beat % beats >= lines.Length) { Debug.Log($"[Earwitness M2] Booth {i + 1}: (silent this beat)"); return; }
                src.clip = clip;
            }
            src.Play();
            Debug.Log($"[Earwitness M2] Booth {i + 1} speaking from {src.name}: {src.clip.name}");
        }
    }
}
