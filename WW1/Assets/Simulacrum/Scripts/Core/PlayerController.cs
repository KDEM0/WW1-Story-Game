using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Simulacrum.Scripts.Core
{
    public struct PlayerInputFrame
    {
        public readonly Vector2 Move, Look;
        public readonly bool SprintHeld, JumpPressed;
        public readonly bool InteractDown, InteractUp;

        public PlayerInputFrame(Vector2 move, Vector2 look, bool sprintHeld, bool jumpPressed, bool interactDown,
            bool interactUp)
        {
            Move = move;
            Look = look;
            SprintHeld = sprintHeld;
            JumpPressed = jumpPressed;
            InteractDown = interactDown;
            InteractUp = interactUp;
        }
    }

    public class PlayerController : MonoBehaviour
    {
        public PlayerMotor motor;
        public PlayerInteractor interactor;
        public CinemachineCamera cmCamera;

        private readonly HashSet<object> _locks = new();
        private bool _interactDown;
        private bool _interactUp;
        private bool _jumpPressed;

        private Vector2 _look;
        private Vector2 _move;
        private bool _sprintHeld;

        public bool CanMove => _locks.Count == 0;

        private void Start()
        {
            motor.Bind(cmCamera);
        }

        private void Update()
        {
            var frame = new PlayerInputFrame(
                CanMove ? _move : Vector2.zero,
                CanMove ? _look : Vector2.zero,
                _sprintHeld,
                _jumpPressed,
                _interactDown,
                _interactUp
            );

            motor.SetInput(frame);
            interactor.SetInput(frame);
        }

        private void LateUpdate()
        {
            _jumpPressed = false;
            _interactDown = false;
            _interactUp = false;
        }

        public void LockControl(object o)
        {
            _locks.Add(o);
        }

        public void UnlockControl(object o)
        {
            _locks.Remove(o);
        }

        public void OnLook(InputAction.CallbackContext ctx)
        {
            _look = ctx.ReadValue<Vector2>();
        }

        public void OnMove(InputAction.CallbackContext ctx)
        {
            _move = ctx.ReadValue<Vector2>();
        }

        public void OnSprint(InputAction.CallbackContext ctx)
        {
            _sprintHeld = ctx.ReadValueAsButton();
        }

        public void OnJump(InputAction.CallbackContext ctx)
        {
            _jumpPressed = ctx.ReadValueAsButton();
        }

        public void OnInteract(InputAction.CallbackContext ctx)
        {
            if (ctx.started) _interactDown = true;
            else if (ctx.canceled) _interactUp = true;
        }
    }
}