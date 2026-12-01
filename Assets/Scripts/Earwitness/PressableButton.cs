// EARWITNESS《耳证》— a physical button on the intercom panel or the door keypad (M4).
// Pressed by DesktopPointer (mouse, no headset) or ControllerRayPointer (Quest controller ray + trigger).
// The button only reports to GameFlow; all game rules live there.
using UnityEngine;

namespace Earwitness
{
    [RequireComponent(typeof(Collider))]
    public class PressableButton : MonoBehaviour
    {
        [Tooltip("What this button does: booth, ask, accuse, key, restart.")]
        public string command;
        [Tooltip("booth: 1–3; ask: 0 who / 1 how / 2 code; key: 0–9, 10 clear, 11 enter.")]
        public int value;
        public Color hoverTint = new Color(1f, 1f, 1f, 1f);
        public float pressDepth = 0.004f;   // metres, along the button's local -Y

        Renderer _r;
        MaterialPropertyBlock _mpb;
        Color _base;
        bool _hover, _selected;
        float _pressT;
        Vector3 _rest;

        void Awake()
        {
            _r = GetComponent<Renderer>();
            _mpb = new MaterialPropertyBlock();
            if (_r != null && _r.sharedMaterial != null && _r.sharedMaterial.HasProperty("_BaseColor")) _base = _r.sharedMaterial.GetColor("_BaseColor");
            _rest = transform.localPosition;
        }

        public void SetHover(bool on) { _hover = on; Refresh(); }
        public void SetSelected(bool on) { _selected = on; Refresh(); }

        public void Press()
        {
            _pressT = 0.12f;
            ToneUtil.PlayAt(ToneUtil.Click, transform.position, 0.5f);
            if (GameFlow.Instance != null) GameFlow.Instance.OnButton(this);
        }

        void Update()
        {
            if (_pressT <= 0f) return;
            _pressT -= Time.deltaTime;
            float down = _pressT > 0f ? pressDepth : 0f;
            // pressDepth is in metres; convert into the parent's local units along the button's up axis.
            var worldOffset = -transform.up * down;
            transform.localPosition = _rest + (transform.parent != null ? transform.parent.InverseTransformVector(worldOffset) : worldOffset);
        }

        void Refresh()
        {
            if (_r == null) return;
            _r.GetPropertyBlock(_mpb);
            var c = _base;
            if (_selected) c = Color.Lerp(_base, Color.white, 0.55f);
            else if (_hover) c = Color.Lerp(_base, hoverTint, 0.3f);
            _mpb.SetColor("_BaseColor", c);
            _r.SetPropertyBlock(_mpb);
        }
    }
}
