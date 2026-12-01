// EARWITNESS《耳证》— M5 voice analyser ("声纹鉴定仪", Chunk 7 M5).
// Hold it and aim at a sound source: the screen shows that source's most recent line as a waveform plus two bars,
// BREATH and MICRO-JITTER. Values are computed offline (Tools/VoiceGen/gen_voice_features.py → Resources JSON).
//  - MICRO-JITTER is measured (Praat jitter local). The AI reads low; both humans read clearly higher.
//  - BREATH comes from the breath tags used to generate each line (generation metadata, see the generator header).
//  - Aiming at booth 3's figure gives NO SIGNAL: its voice really comes from the console speaker (the M2 clue, again).
// Holding: Quest / XR Simulator → right-controller grip near the analyser; any time → hold V and it is raised in front of
// your eyes (works with the XR Simulator too, whose controllers are fiddly with a mouse).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace Earwitness
{
    [Serializable]
    public class VoiceClipFeatures
    {
        public string id, speaker;
        public float duration_s, jitter_local_pct, shimmer_local_pct, hnr_db, f0_mean_hz, jitter_bar, breath_bar;
        public int breath_tags;
        public float[] envelope;
    }

    [Serializable]
    class VoiceFeatureDoc { public VoiceClipFeatures[] clips; }

    public class VoiceAnalyzer : MonoBehaviour
    {
        [Header("Data")]
        public TextAsset featuresJson;

        [Header("Targets (same order; a null source = nothing actually plays from there)")]
        public Transform[] targets;
        public AudioSource[] targetSources;
        public string[] targetNames;
        public float aimConeDegrees = 12f;

        [Header("Holding")]
        public Transform controller;          // RightControllerAnchor
        public Transform head;                // CenterEyeAnchor
        public float grabRadius = 0.2f;
        public KeyCode desktopHoldKey = KeyCode.V;

        [Header("Display")]
        public Transform[] waveBars;
        public float waveMaxHeight = 0.05f;
        public Transform playhead;
        public float waveHalfWidth = 0.085f;
        public Transform breathFill, jitterFill;  // pivots, scale X = 0..1
        public TextMesh statusText, readoutText;

        readonly Dictionary<string, VoiceClipFeatures> _features = new Dictionary<string, VoiceClipFeatures>();
        Vector3 _dockPos;
        Quaternion _dockRot;
        bool _heldXR;
        float _shownBreath, _shownJitter;

        public bool Held { get; private set; }
        public int CurrentTarget { get; private set; } = -1;

        void Awake()
        {
            _dockPos = transform.position;
            _dockRot = transform.rotation;
            if (featuresJson != null)
                foreach (var c in JsonUtility.FromJson<VoiceFeatureDoc>(featuresJson.text).clips) _features[c.id] = c;
            ShowIdle(XRSettings.isDeviceActive ? $"GRIP OR HOLD {desktopHoldKey}" : $"HOLD {desktopHoldKey} TO SCAN");
        }

        void Update()
        {
            bool xr = XRSettings.isDeviceActive;
            if (xr && controller != null)
            {
                if (OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger, OVRInput.Controller.RTouch) &&
                    Vector3.Distance(controller.position, transform.position) < grabRadius) _heldXR = true;
                if (OVRInput.GetUp(OVRInput.Button.PrimaryHandTrigger, OVRInput.Controller.RTouch)) _heldXR = false;
            }
            bool keyHold = Input.GetKey(desktopHoldKey);
            Held = (xr && _heldXR) || keyHold;

            if (Held && !keyHold && xr && controller != null)
                transform.SetPositionAndRotation(controller.position + controller.forward * 0.06f, controller.rotation);
            else if (Held && head != null)
                transform.SetPositionAndRotation(head.position + head.forward * 0.34f - head.up * 0.09f, Quaternion.LookRotation(head.forward, head.up));
            else
                transform.SetPositionAndRotation(Vector3.Lerp(transform.position, _dockPos, 12f * Time.deltaTime),
                                                 Quaternion.Slerp(transform.rotation, _dockRot, 12f * Time.deltaTime));

            if (!Held) { CurrentTarget = -1; ShowIdle(xr ? $"GRIP OR HOLD {desktopHoldKey}" : $"HOLD {desktopHoldKey} TO SCAN"); return; }
            Scan();
        }

        /// <summary>Analyse whatever the analyser points at. Public so tests can drive it.</summary>
        public void Scan()
        {
            CurrentTarget = PickTarget();
            if (CurrentTarget < 0) { ShowIdle("NO TARGET - AIM AT A VOICE"); return; }
            string name = targetNames != null && CurrentTarget < targetNames.Length ? targetNames[CurrentTarget] : $"TARGET {CurrentTarget + 1}";
            var src = targetSources != null && CurrentTarget < targetSources.Length ? targetSources[CurrentTarget] : null;
            if (src == null) { ShowIdle($"{name}: NO SIGNAL"); return; }
            if (src.clip == null || !_features.TryGetValue(src.clip.name, out var f)) { ShowIdle($"{name}: NO RECENT SPEECH"); return; }

            Status($"{name}: {(src.isPlaying ? "LIVE" : "LAST LINE")}");
            if (readoutText != null) readoutText.text = $"JITTER {f.jitter_local_pct:0.00}%";
            for (int i = 0; i < waveBars.Length; i++)
            {
                float e = f.envelope != null && f.envelope.Length > 0 ? f.envelope[i * f.envelope.Length / waveBars.Length] : 0f;
                SetHeight(waveBars[i], Mathf.Max(0.04f, e));
            }
            if (playhead != null)
            {
                playhead.gameObject.SetActive(src.isPlaying);
                if (src.isPlaying && src.clip.length > 0f)
                {
                    var p = playhead.localPosition;
                    p.x = Mathf.Lerp(-waveHalfWidth, waveHalfWidth, src.time / src.clip.length);
                    playhead.localPosition = p;
                }
            }
            SetBars(f.breath_bar, f.jitter_bar);
        }

        int PickTarget()
        {
            int best = -1;
            float bestAngle = aimConeDegrees;
            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] == null) continue;
                float a = Vector3.Angle(transform.forward, targets[i].position - transform.position);
                if (a < bestAngle) { bestAngle = a; best = i; }
            }
            return best;
        }

        void ShowIdle(string status)
        {
            Status(status);
            if (readoutText != null) readoutText.text = "";
            foreach (var b in waveBars) SetHeight(b, 0.04f);
            if (playhead != null) playhead.gameObject.SetActive(false);
            SetBars(0f, 0f);
        }

        void SetBars(float breath, float jitter)
        {
            _shownBreath = Mathf.MoveTowards(_shownBreath, breath, 3f * Time.deltaTime + (Application.isPlaying ? 0f : 1f));
            _shownJitter = Mathf.MoveTowards(_shownJitter, jitter, 3f * Time.deltaTime + (Application.isPlaying ? 0f : 1f));
            Fill(breathFill, _shownBreath);
            Fill(jitterFill, _shownJitter);
        }

        void SetHeight(Transform bar, float normalized)
        {
            if (bar == null) return;
            var s = bar.localScale;
            s.y = waveMaxHeight * normalized;
            bar.localScale = s;
        }

        static void Fill(Transform pivot, float v)
        {
            if (pivot == null) return;
            var s = pivot.localScale;
            s.x = Mathf.Max(0.001f, v);
            pivot.localScale = s;
        }

        void Status(string s) { if (statusText != null) statusText.text = s; }
    }
}
