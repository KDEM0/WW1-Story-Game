using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Prototype
{
    public class DigMinigameUI : MonoBehaviour
    {
        [Header("Wiring")]
        [SerializeField] private GameObject root;
        [SerializeField] private Slider progress;

        [Header("Input")]
        [SerializeField] private InputActionReference mashAction; // optional
        [SerializeField] private KeyCode fallbackKey = KeyCode.Mouse0;

        [Header("Tuning")]
        [Tooltip("Total work required to finish.")]
        [SerializeField] private float requiredWorkDefault = 10f;

        [Tooltip("Work added per button press (mash mode).")]
        [SerializeField] private float perPressWork = 0.25f;

        [Tooltip("Work added per second when holding (hold mode).")]
        [SerializeField] private float holdWorkPerSecond = 1.0f;

        private float _required;
        private float _work;
        private bool _active;
        private bool _useHoldMode;
        private Action _onSuccess;
        private Action _onCancel;
        private PlayerInteractor _interactor;

        private void Awake()
        {
            if (!root) root = gameObject;
            root.SetActive(false);
            if (progress) progress.value = 0f;
        }

        private void OnEnable() { if (mashAction) mashAction.action.Enable(); }
        private void OnDisable() { if (mashAction) mashAction.action.Disable(); }

        public void Begin(PlayerInteractor interactor, float requiredWork = -1f, bool useHoldMode = false,
                          Action onSuccess = null, Action onCancel = null)
        {
            _required = requiredWork > 0f ? requiredWork : Mathf.Max(0.1f, requiredWorkDefault);
            _useHoldMode = useHoldMode;
            _work = 0f;
            _onSuccess = onSuccess;
            _onCancel = onCancel;
            _interactor = interactor;

            _active = true;
            root.SetActive(true);
            _interactor?.SetBusy(true);
            if (progress) progress.value = 0f;
        }

        public void Cancel()
        {
            if (!_active) return;
            _active = false;
            root.SetActive(false);
            _interactor?.SetBusy(false);
            _onCancel?.Invoke();
        }

        private void Complete()
        {
            _active = false;
            root.SetActive(false);
            _interactor?.SetBusy(false);
            _onSuccess?.Invoke();
        }

        private bool PressedThisFrame()
        {
            bool pressed = false;
            if (mashAction)
                pressed |= mashAction.action.WasPressedThisFrame();
            pressed |= Input.GetKeyDown(fallbackKey);
            return pressed;
        }

        private bool IsHeld()
        {
            bool held = false;
            if (mashAction)
                held |= mashAction.action.IsPressed();
            held |= Input.GetKey(fallbackKey);
            return held;
        }

        private void Update()
        {
            if (!_active) return;

            // Soft-cancel
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cancel();
                return;
            }

            if (_useHoldMode)
            {
                if (IsHeld()) _work += holdWorkPerSecond * Time.deltaTime;
            }
            else
            {
                if (PressedThisFrame()) _work += perPressWork;
            }

            float t = Mathf.Clamp01(_work / _required);
            if (progress) progress.value = t;

            if (_work >= _required)
                Complete();
        }
    }
}