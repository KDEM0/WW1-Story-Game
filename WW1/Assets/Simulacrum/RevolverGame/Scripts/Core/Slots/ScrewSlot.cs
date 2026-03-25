using UnityEngine;
using UnityEngine.UI;

namespace Minigame_Synthesis
{
    public class ScrewSlot : MinigameSlot
    {
        [Header("View")]
        [SerializeField] private Image image;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform indicator;
        
        [Header("Sprites")]
        [SerializeField] private Sprite emptySprite;
        [SerializeField] private Sprite previewSprite;
        
        [Header("Fastening")]
        [SerializeField, Min(1)] private int clicksToFasten = 3;
        [SerializeField] private float degreesPerClick = -45.0f;
        [SerializeField, Range(0f, 1f)] private float previewAlpha = 0.25f;

        private RectTransform _rect;
        private Quaternion _baseRotation;
        private int _progress;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            _baseRotation = _rect.localRotation;
            
            if (!image) image = GetComponent<Image>();
            if (!canvasGroup) canvasGroup = GetComponent<CanvasGroup>() ?? gameObject.AddComponent<CanvasGroup>();

            ApplyVisual();
            ShowIndicator(false);
        }

        public override void Preview(bool on, CylinderControl cylinder = null)
        {

            if (IsFilled) return;

            if (canvasGroup) canvasGroup.alpha = on ? previewAlpha : 1.0f;
            if (image && previewSprite) image.sprite = on ? previewSprite : emptySprite;
        }

        public override void Place(PlaceableDef def, CylinderControl _ = null)
        {
            base.Place(def, _);
            _progress = 0;
            IsFastened = false;
            _rect.localRotation = _baseRotation;

            ApplyVisual();
        }
        
        public override bool TryFasten()
        {
            if (!IsFilled || IsFastened) return false;

            _progress++;
            _rect.localRotation = _baseRotation * Quaternion.Euler(0.0f, 0.0f, degreesPerClick * _progress);

            if (_progress < clicksToFasten) return false;

            IsFastened = true;
            ShowIndicator(false);
            return true;
        }
        
        public override void ShowIndicator(bool show)
        {
            if (!indicator) return;
            if (IsFastened) { indicator.gameObject.SetActive(false); return; }
            indicator.gameObject.SetActive(show);
        }
        
        private void ApplyVisual()
        {
            if (!image || !canvasGroup) return;

            if (!IsFilled)
            {
                image.sprite = emptySprite;
                canvasGroup.alpha = 1.0f;
                return;
            }

            image.sprite = PlacedItem ? previewSprite : emptySprite;
            canvasGroup.alpha = 1.0f;
        }
    }
}