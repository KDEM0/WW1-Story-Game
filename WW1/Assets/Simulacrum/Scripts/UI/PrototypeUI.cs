using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Simulacrum.Scripts.UI
{
    public class PrototypeUI : MonoBehaviour
    {
        [Header("Modal UI")]
        [SerializeField] private GameObject modalPanel;
        [SerializeField] private Button modalButton;

        private Action _onPrimary;
        private bool _showing;
        private bool _pressed;

        public IEnumerator Confirm(Action<bool> onDone)
        {
            if (_showing) { onDone?.Invoke(false); yield break; }
            _showing = true;
            _pressed = false;

            modalPanel.SetActive(true);
            try
            {
                while (!_pressed) yield return null;
                onDone?.Invoke(true);
            }
            finally
            {
                modalPanel.SetActive(false);
                _showing = false;
            }
        }

        private void Awake()
        {
            modalPanel.SetActive(false);
            modalButton.onClick.AddListener(OnConfirm);
        }

        private void OnConfirm() => _pressed = true;
    }
}