using UnityEngine;

public interface IDirectionProvider
{
    Vector3 GetDirection(Transform self);
}