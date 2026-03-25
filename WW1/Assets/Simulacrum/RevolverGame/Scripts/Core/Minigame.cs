using System;
using UnityEngine;

namespace Minigame_Synthesis
{
    public class Minigame : MonoBehaviour
    {
        [SerializeField] protected RectTransform controller;

        public event Action<bool> Completed;

        public void Show(bool show)
        {
            if (!controller)
            {
                Debug.LogWarning("[Minigame] Minigame Controller is missing");
                return;
            }

            controller.gameObject.SetActive(show);

            OnShow(show);
        }

        protected void Complete(bool success)
        {
            Completed?.Invoke(success);
        }

        protected virtual void OnShow(bool show)
        {
        }
    }
}