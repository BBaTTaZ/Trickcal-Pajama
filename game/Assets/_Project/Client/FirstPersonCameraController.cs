using UnityEngine;
using UnityEngine.InputSystem;

namespace TrickalPajama.Client
{
    [DisallowMultipleComponent]
    public sealed class FirstPersonCameraController : MonoBehaviour
    {
        [SerializeField] private Transform cameraPivot;
        [SerializeField, Min(0f)] private float lookSensitivity = 0.1f;
        [SerializeField, Range(0f, 89f)] private float maxPitch = 85f;

        private InputAction lookAction;
        private float pitch;

        private void OnEnable()
        {
            var actions = InputSystem.actions;
            lookAction = actions == null ? null : actions.FindAction("Player/Look");

            if (cameraPivot == null || lookAction == null)
            {
                Debug.LogError("Camera Pivot and Player/Look Input Action are required.", this);
                enabled = false;
                return;
            }

            pitch = Mathf.Clamp(
                Mathf.DeltaAngle(0f, cameraPivot.localEulerAngles.x),
                -maxPitch,
                maxPitch);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void LateUpdate()
        {
            ApplyLook(lookAction.ReadValue<Vector2>());
        }

        public void ApplyLook(Vector2 lookInput)
        {
            var yaw = lookInput.x * lookSensitivity;
            transform.rotation = Quaternion.AngleAxis(yaw, transform.up) * transform.rotation;

            pitch = Mathf.Clamp(
                pitch - lookInput.y * lookSensitivity,
                -maxPitch,
                maxPitch);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void OnValidate()
        {
            lookSensitivity = Mathf.Max(0f, lookSensitivity);
            maxPitch = Mathf.Clamp(maxPitch, 0f, 89f);
        }
    }
}
