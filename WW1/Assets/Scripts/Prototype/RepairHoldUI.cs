using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Prototype
{
    public class RepairHoldUI : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Slider progress;
        [SerializeField] private InputActionReference interactAction;
        [SerializeField] private KeyCode fallbackKey = KeyCode.E;

        private float _required = 2f;
        private float _t;
        private bool _active;
        private Action _onSuccess;
        private Action _onCancel;
        private PlayerInteractor _interactor;

        private void Awake()
        {
            if (!root) root = gameObject;
            root.SetActive(false);
            if (progress) progress.value = 0f;
        }

        private void OnEnable()
        {
            if (interactAction) interactAction.action.Enable();
        }
        private void OnDisable()
        {
            if (interactAction) interactAction.action.Disable();
        }

        public void Begin(float requiredSeconds, PlayerInteractor interactor, Action onSuccess, Action onCancel = null)
        {
            _required = Mathf.Max(0.1f, requiredSeconds);
            _t = 0f;
            _onSuccess = onSuccess;
            _onCancel = onCancel;
            _interactor = interactor;
            _active = true;
            root.SetActive(true);
            _interactor?.SetBusy(true);
            if (progress) progress.value = 0f;
        }

        private bool IsHeld() =>
            (interactAction && interactAction.action.IsPressed()) || Input.GetKey(fallbackKey);

        private void Update()
        {
            if (!_active) return;

            if (IsHeld()) _t += Time.deltaTime;
            else _t = 0f; // must be a continuous hold (tight and true ♥)

            if (progress) progress.value = Mathf.Clamp01(_t / _required);

            if (_t >= _required)
            {
                Complete();
            }

            // Optional: escape/cancel (add an InputAction if desired)
        }

        private void Complete()
        {
            _active = false;
            root.SetActive(false);
            _interactor?.SetBusy(false);
            _onSuccess?.Invoke();
        }
    }
}