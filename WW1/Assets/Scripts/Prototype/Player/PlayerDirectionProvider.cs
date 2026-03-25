using UnityEngine;

public class PlayerDirectionProvider : MonoBehaviour, IDirectionProvider
{
    [SerializeField] private Transform cam;
    [SerializeField] private InputController input;
    private Vector2 _v;

    private void Awake()
    {
        if (!cam && Camera.main) cam = Camera.main.transform;
        if (!input) input = GetComponent<InputController>();
    }

    private void OnEnable()
    {
        if (input) input.OnMove += HandleMove;
    }

    private void OnDisable()
    {
        if (input) input.OnMove -= HandleMove;
    }

    private void HandleMove(Vector2 v)
    {
        _v = v;
    }

    public Vector3 GetDirection(Transform self)
    {
        if (!cam) return Vector3.zero;
        var f = new Vector3(cam.forward.x, 0f, cam.forward.z).normalized;
        var r = new Vector3(cam.right.x, 0f, cam.right.z).normalized;
        var d = f * _v.y + r * _v.x;
        return d.sqrMagnitude > 1f ? d.normalized : d;
    }
}

