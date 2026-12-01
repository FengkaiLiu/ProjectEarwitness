// EARWITNESS《耳证》— Quest controller ray (M4): right controller points, index trigger presses.
// Uses OVRInput from Meta XR Core SDK (WORKFLOW D30); only active while an XR device is active.
using UnityEngine;
using UnityEngine.XR;

namespace Earwitness
{
    [RequireComponent(typeof(LineRenderer))]
    public class ControllerRayPointer : MonoBehaviour
    {
        public Transform controller;                 // OVRCameraRig/…/RightControllerAnchor
        public float maxDistance = 6f;
        public OVRInput.Controller hand = OVRInput.Controller.RTouch;

        LineRenderer _line;
        PressableButton _hover;

        void Awake()
        {
            _line = GetComponent<LineRenderer>();
            _line.positionCount = 2;
            _line.useWorldSpace = true;
        }

        void Update()
        {
            bool on = XRSettings.isDeviceActive && controller != null;
            _line.enabled = on;
            if (!on) { SetHover(null); return; }

            var ray = new Ray(controller.position, controller.forward);
            PressableButton hit = null;
            float len = maxDistance;
            if (Physics.Raycast(ray, out var info, maxDistance))
            {
                len = info.distance;
                hit = info.collider.GetComponent<PressableButton>();
            }
            _line.SetPosition(0, ray.origin);
            _line.SetPosition(1, ray.origin + ray.direction * len);
            SetHover(hit);
            if (hit != null && OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, hand))
            {
                OVRInput.SetControllerVibration(0.5f, 0.3f, hand);
                hit.Press();
                Invoke(nameof(StopBuzz), 0.05f);
            }
        }

        void StopBuzz() => OVRInput.SetControllerVibration(0f, 0f, hand);

        void SetHover(PressableButton b)
        {
            if (b == _hover) return;
            if (_hover != null) _hover.SetHover(false);
            _hover = b;
            if (_hover != null) _hover.SetHover(true);
        }
    }
}
