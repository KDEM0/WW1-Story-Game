using System;
using UnityEngine;
using UnityEngine.UI;

namespace Minigame_Synthesis
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button), typeof(CanvasGroup))]
    public class MinigameItemSource : MonoBehaviour
    {
        [SerializeField] private PlaceableDef def;

        private Button _button;
        private CanvasGroup _cg;
        private Image _icon;
        public Action<MinigameItemSource> Clicked;

        public PlaceableDef Def => def;

        private void Awake()
        {
            Cache();
            _button.onClick.AddListener(HandleClick);
            ApplyDefToIcon();
        }

        private void OnDestroy()
        {
            if (_button) _button.onClick.RemoveListener(HandleClick);
        }

        private void OnValidate()
        {
            Cache();
            ApplyDefToIcon();
        }

        private void Cache()
        {
            if (!_button) _button = GetComponent<Button>();
            if (!_cg) _cg = GetComponent<CanvasGroup>();
            if (!_icon) _icon = GetComponent<Image>();
        }

        private void ApplyDefToIcon()
        {
            if (_icon && def) _icon.sprite = def.icon;
        }

        private void HandleClick()
        {
            Clicked?.Invoke(this);
        }

        public void SetAvailable(bool available)
        {
            Cache();
            _button.interactable = available;
            _cg.blocksRaycasts = available;
            _cg.interactable = available;
            _cg.alpha = available ? 1.0f : 0.35f;
        }
    }
}