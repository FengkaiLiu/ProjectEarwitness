// EARWITNESS《耳证》— M2 test driver: three playable test voices (Chunk 7 M2 deliverable).
// Booth 1 and 2 play from the figures with booth acoustics; "booth 3" plays from the control-room monitor speaker, dry.
// Auto-cycles 1 → 2 → 3 so it also works in the headset with no input. Keyboard (editor): 1/2/3 play one, Space toggles auto.
using UnityEngine;

namespace Earwitness
{
    public class M2AudioTest : MonoBehaviour
    {
        [Tooltip("Booth 1, booth 2, booth 3 (the last one is the monitor speaker source).")]
        public AudioSource[] voices = new AudioSource[3];
        public bool autoCycle = true;
        [Tooltip("Silence between two voices, seconds.")]
        public float gap = 1.5f;

        int _next;
        float _wait = 1.0f;

        void Update()
        {
            for (int i = 0; i < voices.Length; i++)
                if (Input.GetKeyDown(KeyCode.Alpha1 + i)) { autoCycle = false; Play(i); }
            if (Input.GetKeyDown(KeyCode.Space)) autoCycle = !autoCycle;

            if (!autoCycle || AnyPlaying()) return;
            _wait -= Time.deltaTime;
            if (_wait > 0f) return;
            Play(_next);
            _next = (_next + 1) % voices.Length;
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
            if (voices[i] == null) return;
            voices[i].Play();
            Debug.Log($"[Earwitness M2] Booth {i + 1} speaking from {voices[i].name}");
        }
    }
}
