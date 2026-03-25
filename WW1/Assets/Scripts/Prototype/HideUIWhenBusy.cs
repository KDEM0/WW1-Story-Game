using UnityEngine;

namespace Prototype
{
    /// <summary>
    /// Hides a UI (and disables raycast blocking) whenever the PlayerInteractor is busy.
    /// </summary>
    public class HideUIWhenBusy : MonoBehaviour
    {
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private bool disableGameObject = false;

        private void Awake()
        {
            if (!interactor) interactor = FindAnyObjectByType<PlayerInteractor>(FindObjectsInactive.Include);
            if (!canvasGroup) canvasGroup = GetComponent<CanvasGroup>();
            if (!canvasGroup) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        private void OnEnable()
        {
            if (interactor) interactor.BusyChanged += Apply;
            // Initialize to current state
            Apply(interactor ? interactor.IsBusy : false);
        }

        private void OnDisable()
        {
            if (interactor) interactor.BusyChanged -= Apply;
        }

        private void Apply(bool busy)
        {
            if (canvasGroup)
            {
                canvasGroup.alpha = busy ? 0f : 1f;
                canvasGroup.interactable = !busy;
                canvasGroup.blocksRaycasts = !busy;
            }
            if (disableGameObject)
                gameObject.SetActive(!busy);
        }
    }
}