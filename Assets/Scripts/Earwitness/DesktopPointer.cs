// EARWITNESS《耳证》— mouse pointer for playing the M4 flow without a headset (pairs with DesktopHeadLook).
// Left click presses the PressableButton under the cursor. Disabled while an XR device is active.
using UnityEngine;
using UnityEngine.XR;

namespace Earwitness
{
    public class DesktopPointer : MonoBehaviour
    {
        public float maxDistance = 6f;
        PressableButton _hover;

        void Update()
        {
            if (XRSettings.isDeviceActive) { SetHover(null); return; }
            var cam = Camera.main;
            if (cam == null) return;
            PressableButton hit = null;
            if (Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition), out var info, maxDistance))
                hit = info.collider.GetComponent<PressableButton>();
            SetHover(hit);
            if (hit != null && Input.GetMouseButtonDown(0)) hit.Press();
        }

        void SetHover(PressableButton b)
        {
            if (b == _hover) return;
            if (_hover != null) _hover.SetHover(false);
            _hover = b;
            if (_hover != null) _hover.SetHover(true);
        }
    }
}
