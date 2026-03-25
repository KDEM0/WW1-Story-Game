using System.Collections;
using TMPro;
using UnityEngine;

namespace Simulacrum.Scripts.UI
{
    public class ToastPopup : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private RectTransform rect;

        [SerializeField] private Vector2 shownPos = new(0.0f, -270.0f);
        [SerializeField] private Vector2 hiddenPos = new(0.0f, -90.0f);

        [SerializeField] private float inDuration = 0.34f;
        [SerializeField] private float holdDuration = 1.8f;
        [SerializeField] private float outDuration = 0.34f;

        private Coroutine _routine;

        private void Awake()
        {
            if (!rect) rect = transform as RectTransform;
            if (!canvasGroup) canvasGroup = transform.GetComponent<CanvasGroup>();

            canvasGroup.alpha = 0.0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;

            rect.anchoredPosition = hiddenPos;
        }

        private void Reset()
        {
            rect = transform as RectTransform;
            canvasGroup = GetComponent<CanvasGroup>();
            messageText = GetComponentInChildren<TMP_Text>();
        }

        public void Show(string message)
        {
            if (_routine != null) StopCoroutine(_routine);
            _routine = StartCoroutine(ShowRoutine(message));

            rect.anchoredPosition = hiddenPos;
            canvasGroup.alpha = 0.0f;
        }

        private IEnumerator ShowRoutine(string message)
        {
            messageText.text = message;

            yield return Animate(hiddenPos, shownPos, 0.0f, 1.0f, inDuration);

            var t = 0.0f;
            while (t < holdDuration)
            {
                t += Time.unscaledDeltaTime;
                yield return null;
            }

            yield return Animate(shownPos, hiddenPos, 1.0f, 0.0f, outDuration);

            canvasGroup.alpha = 0.0f;
            rect.anchoredPosition = hiddenPos;
            _routine = null;
        }

        private IEnumerator Animate(Vector2 fromPos, Vector2 toPos, float fromA, float toA, float duration)
        {
            rect.anchoredPosition = fromPos;
            canvasGroup.alpha = fromA;

            var t = 0.0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float k = duration <= 0.0f ? 1.0f : Mathf.Clamp01(t / duration);

                k = k * k * (3f - 2f * k);

                rect.anchoredPosition = Vector2.LerpUnclamped(fromPos, toPos, k);
                canvasGroup.alpha = Mathf.LerpUnclamped(fromA, toA, k);
                yield return null;
            }

            rect.anchoredPosition = toPos;
            canvasGroup.alpha = toA;
        }

#if UNITY_EDITOR
        [ContextMenu("Test: Journal Updated")]
        private void TestJournal()
        {
            Show("Journal bijgewerkt");
        }

        [ContextMenu("Test: Lore Obtained")]
        private void TestLore()
        {
            Show("Achtergrondinformatie verkregen");
        }
#endif
    }
}