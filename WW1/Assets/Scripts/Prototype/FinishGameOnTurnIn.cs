using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Prototype
{
    public class FinishGameOnTurnIn : MonoBehaviour
    {
        [Header("Wiring")]
        [SerializeField] private ObjectiveManager objectiveManager;

        [Header("Config")]
        [Tooltip("The objective that, once turned in, ends the game.")]
        [SerializeField] private string finalTaskID = "end_game";
        [SerializeField] private string mainMenuSceneName = "MainMenu";
        [SerializeField] private float delayBeforeLoad = 0.35f;

        [Header("Optional Fade")]
        [SerializeField] private CanvasGroup fadeCanvas; // optional full-screen black Image + CanvasGroup
        [SerializeField] private float fadeDuration = 0.35f;

        private bool _sawFinalCompleted;   // we saw MarkCompleted(finalTaskID)
        private bool _done;                // guard against double load

        private void Awake()
        {
            if (!objectiveManager) objectiveManager = FindAnyObjectByType<ObjectiveManager>(FindObjectsInactive.Include);
            if (fadeCanvas) { fadeCanvas.alpha = 0f; fadeCanvas.gameObject.SetActive(true); }
        }

        private void OnEnable()
        {
            if (objectiveManager) objectiveManager.OnObjectiveTextChanged += OnObjectiveTextChanged;
        }

        private void OnDisable()
        {
            if (objectiveManager) objectiveManager.OnObjectiveTextChanged -= OnObjectiveTextChanged;
        }

        private void OnObjectiveTextChanged(string display)
        {
            if (_done || objectiveManager == null) return;

            // Step 1: detect final objective has reached Completed
            if (objectiveManager.IsCompleted(finalTaskID))
            {
                _sawFinalCompleted = true;
                return;
            }

            // Step 2: after TurnIn, ObjectiveManager broadcasts "" (no active objective)
            if (_sawFinalCompleted && string.IsNullOrEmpty(display))
            {
                _done = true;
                StartCoroutine(FinishRoutine());
            }
        }

        private IEnumerator FinishRoutine()
        {
            // safety: restore controls/time
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.Confined;
            Time.timeScale = 1f;

            if (delayBeforeLoad > 0f) yield return new WaitForSecondsRealtime(delayBeforeLoad);
            if (fadeCanvas && fadeDuration > 0f)
                yield return FadeTo(1f, fadeDuration);

            SceneManager.LoadScene(mainMenuSceneName);
        }

        private IEnumerator FadeTo(float target, float duration)
        {
            float start = fadeCanvas.alpha;
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                fadeCanvas.alpha = Mathf.Lerp(start, target, t / duration);
                yield return null;
            }
            fadeCanvas.alpha = target;
        }
    }
}

