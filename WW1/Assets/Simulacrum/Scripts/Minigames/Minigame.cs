using System;
using UnityEngine;

namespace Simulacrum.Scripts.Minigames
{
    public abstract class Minigame : MonoBehaviour
    {
        [SerializeField] protected CanvasGroup canvasGroup;

        public event Action Completed;

        public void Show(bool show)
        {
            if (canvasGroup == null) return;

            canvasGroup.alpha = show ? 1f : 0f;
            canvasGroup.interactable = show;
            canvasGroup.blocksRaycasts = show;

            OnShow(show);
        }

        protected void Complete()
        {
            Completed?.Invoke();
        }

        protected virtual void OnShow(bool show)
        {
        }
    }
}