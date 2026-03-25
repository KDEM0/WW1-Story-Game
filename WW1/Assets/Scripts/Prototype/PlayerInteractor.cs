using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Prototype
{
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Camera cam;
        [SerializeField] private float maxDistance = 3.0f;
        [SerializeField] private LayerMask interactLayers = ~0;


        [SerializeField] private InputActionReference interactAction;
        [SerializeField] private KeyCode fallbackKey = KeyCode.E;

        [SerializeField] private InteractPromptUI promptUI;

        private IInteractable _current;
        private bool _busy;

        public event Action<bool> BusyChanged;          // NEW
        public bool IsBusy => _busy;                    // NEW

        private void Awake()
        {
            if (!cam && Camera.main) cam = Camera.main;
        }

        private void OnEnable()
        {
            if (interactAction) interactAction.action.Enable();
        }
        private void OnDisable()
        {
            if (interactAction) interactAction.action.Disable();
        }

        public void SetBusy(bool busy)
        {
            _busy = busy;
            if (busy) promptUI?.Hide();
            BusyChanged?.Invoke(_busy);                 // NEW
        }

        private bool InteractPressedThisFrame()
        {
            bool inputSystemPressed = interactAction && interactAction.action.WasPressedThisFrame();
            return inputSystemPressed || Input.GetKeyDown(fallbackKey);
        }

        private void Update()
        {
            if (_busy || !cam) return;

            IInteractable hitInteractable = null;
            if (Physics.Raycast(cam.transform.position, cam.transform.forward, out var hit, maxDistance, interactLayers, QueryTriggerInteraction.Collide))
            {
                hitInteractable = hit.collider.GetComponentInParent<IInteractable>();
            }

            if (_current != hitInteractable)
            {
                _current?.OnHoverExit(this);
                _current = hitInteractable;
                if (_current != null && _current.CanInteract(this))
                {
                    _current.OnHoverEnter(this);
                    promptUI?.Show(_current.Prompt);
                }
                else
                {
                    promptUI?.Hide();
                }
            }

            if (_current != null && _current.CanInteract(this) && InteractPressedThisFrame())
            {
                GameManager.Instance.PlayerControl.UseMovement = false;
                GameManager.Instance.LookControl.enabled = false;
                _current.Interact(this);

            }
            else
            {
                GameManager.Instance.PlayerControl.UseMovement = true;
                GameManager.Instance.LookControl.enabled = true;
            }
        }
    }
}