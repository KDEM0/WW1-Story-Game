using UnityEngine;

public class SpriteDirection : MonoBehaviour
{
    [SerializeField] private Camera _maincam;

    private void Awake()
    {
        if (!_maincam) _maincam = Camera.main;
    }

    private void LateUpdate()
    {
        var camPosition = _maincam.transform.position;

        camPosition.y = transform.position.y;

        transform.LookAt(camPosition);

        transform.Rotate(0f, 180f, 0f);
    }
}