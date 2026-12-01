// EARWITNESS《耳证》— desktop stand-in for head tracking, so spatial audio can be checked with headphones before a headset
// is available. Only runs while no XR device is active (with a headset or the XR Simulator it disables itself).
// Raises the rig to standing eye height; hold the right mouse button and move to look, or use Q / E and the arrow keys.
using UnityEngine;
using UnityEngine.XR;

namespace Earwitness
{
    public class DesktopHeadLook : MonoBehaviour
    {
        public float eyeHeight = 1.6f;
        public float mouseDegreesPerUnit = 3f;
        public float keyDegreesPerSecond = 90f;

        bool _raised;
        float _yaw, _pitch;
        Vector3 _floorPos;

        void Start()
        {
            _floorPos = transform.position;
            _yaw = transform.eulerAngles.y;
        }

        void Update()
        {
            if (XRSettings.isDeviceActive)
            {
                if (_raised) { transform.position = _floorPos; _raised = false; }
                return;
            }
            if (!_raised)
            {
                transform.position = _floorPos + Vector3.up * eyeHeight;
                _raised = true;
                Debug.Log("[Earwitness] No XR device: desktop head look on (right mouse / Q E / arrows).");
            }

            if (Input.GetMouseButton(1))
            {
                _yaw += Input.GetAxis("Mouse X") * mouseDegreesPerUnit;
                _pitch -= Input.GetAxis("Mouse Y") * mouseDegreesPerUnit;
            }
            float turn = (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.RightArrow) ? 1f : 0f)
                       - (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);
            float tilt = (Input.GetKey(KeyCode.DownArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.UpArrow) ? 1f : 0f);
            _yaw += turn * keyDegreesPerSecond * Time.deltaTime;
            _pitch = Mathf.Clamp(_pitch + tilt * keyDegreesPerSecond * Time.deltaTime, -70f, 70f);
            transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }
    }
}
