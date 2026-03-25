using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour
{
    public event Action<Vector2> OnMove;

    private DefaultInputActions _inputActions;
    private InputAction _moveAction;

    private void Awake()
    {
        _inputActions = new DefaultInputActions();
    }

    private void OnEnable()
    {
        _moveAction = _inputActions.Player.Move;
        _moveAction.performed += HandleMove;
        _moveAction.started += HandleMove;
        _moveAction.canceled += HandleMove;
        _moveAction.Enable();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void HandleMove(InputAction.CallbackContext ctx)
    {
        OnMove?.Invoke(ctx.ReadValue<Vector2>());
    }
}
