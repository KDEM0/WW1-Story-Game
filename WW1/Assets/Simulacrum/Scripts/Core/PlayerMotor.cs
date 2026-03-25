using Unity.Cinemachine;
using UnityEngine;

namespace Simulacrum.Scripts.Core
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotor : MonoBehaviour
    {
        [Header("Mouse Look")] public float apexSensitivity = 2.0f;

        public float apexYaw = 0.22f;
        public float apexPitch = 0.22f;
        public bool invertY;
        public float pitchAngle = 90.0f;

        [Header("Movement")] public float walkSpeed = 5.0f;

        public float sprintSpeed = 7.5f;
        public CharacterController controller;
        public Transform cameraTransform;

        public float jumpHeight = 1.5f;
        public float gravity = -20.0f;
        private PlayerInputFrame _input;
        private CinemachinePanTilt _panTilt;
        private float _pitch;
        private float _verticalVelocity;

        private void Awake()
        {
            if (!cameraTransform)
            {
                Camera cam = Camera.main;
                if (cam) cameraTransform = cam.transform;
                else Debug.LogWarning("CameraTransform is null!");
            }

            if (controller) return;
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            Look(_input.Look);
            Move(_input.Move, _input.SprintHeld, _input.JumpPressed);
        }

        public void Bind(CinemachineCamera cam)
        {
            _panTilt = cam ? cam.GetComponent<CinemachinePanTilt>() : null;
            if (!_panTilt)
            {
                Debug.LogWarning("Cinemachine PanTilt is null!");
                return;
            }

            _panTilt.ReferenceFrame = CinemachinePanTilt.ReferenceFrames.TrackingTarget;
            _panTilt.PanAxis.Value = 0.0f;
            _panTilt.TiltAxis.Value = _pitch;
        }

        public void SetInput(in PlayerInputFrame input)
        {
            _input = input;
        }

        public void Look(Vector2 mouseDelta)
        {
            float yawMouseDeg = mouseDelta.x * apexSensitivity * apexYaw;
            float pitchMouseDeg = mouseDelta.y * apexSensitivity * apexPitch;

            if (invertY) pitchMouseDeg = -pitchMouseDeg;

            transform.Rotate(Vector3.up, yawMouseDeg, Space.World);

            _pitch -= pitchMouseDeg;
            _pitch = Mathf.Clamp(_pitch, -pitchAngle, pitchAngle);
            _panTilt.TiltAxis.Value = _pitch;
        }

        public void Move(Vector2 moveInput, bool sprintHeld, bool jumpPressed)
        {
            if (!controller) return;
            var input = new Vector3(moveInput.x, 0.0f, moveInput.y);
            Vector3 camForward = cameraTransform ? cameraTransform.forward : transform.forward;
            Vector3 camRight = cameraTransform ? cameraTransform.right : transform.right;

            camForward.y = 0.0f;
            camRight.y = 0.0f;
            camForward.Normalize();
            camRight.Normalize();

            Vector3 moveDir = camForward * input.z + camRight * input.x;
            moveDir = Vector3.ClampMagnitude(moveDir, 1.0f);

            float targetSpeed = sprintHeld ? sprintSpeed : walkSpeed;
            Vector3 horizontalVelocity = moveDir * targetSpeed;

            if (controller.isGrounded)
            {
                if (_verticalVelocity < 0.0f) _verticalVelocity = -2.0f; // Make character stick slighty to ground
                if (jumpPressed) _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            _verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = horizontalVelocity + Vector3.up * _verticalVelocity;

            controller.Move(velocity * Time.deltaTime);
        }
    }
}