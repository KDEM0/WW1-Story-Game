using Prototype;
using UnityEngine;

public class PlayerRouter : MonoBehaviour
{
    private MovementController _motor;
    private IDirectionProvider _direction;
    private PlayerInteractor _interactor;

    public bool UseMovement { get; set; }

    private void Awake()
    {
        _motor = GetComponent<MovementController>();
        _direction = GetComponent<IDirectionProvider>();
        _interactor = GetComponent<PlayerInteractor>();
    }

    private void Update()
    {
        var d = _direction?.GetDirection(transform) ?? Vector3.zero;

        if (UseMovement)
        {
            _motor.SetDirection(d);
        }
    }
}
