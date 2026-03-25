using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MovementController : MonoBehaviour
{
    private CharacterController _controller;
    public float speed = 8.0f;
    private Vector3 _velocity;
    private const float Gravity = -20.0f;

    private bool IsGrounded() => _controller.isGrounded;

    public void SetDirection(Vector3 input)
    {
        if (IsGrounded() && _velocity.y < 0)
        {
            _velocity.y = 0.0f;
        }

        if (input != Vector3.zero)
        {
            transform.forward = input;
        }

        _velocity.y += Gravity * Time.deltaTime;

        var finalVelocity = (input * speed) + (_velocity.y * Vector3.up);
        _controller.Move(finalVelocity * Time.deltaTime);
    }

    private void Awake() => _controller = GetComponent<CharacterController>();
}
