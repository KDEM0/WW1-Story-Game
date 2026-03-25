using UnityEngine;

namespace Prototype
{
    public interface IInteractable
    {
        string Prompt { get; }
        Transform Transform { get; }
        bool CanInteract(PlayerInteractor interactor);
        void OnHoverEnter(PlayerInteractor interactor);
        void OnHoverExit(PlayerInteractor interactor);
        void Interact(PlayerInteractor interactor);
    }
}
