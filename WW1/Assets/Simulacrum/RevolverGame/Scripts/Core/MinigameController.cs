using System.Collections;
using TMPro;
using UnityEngine;

namespace Minigame_Synthesis
{
    public class MinigameController : Minigame
    {
        [SerializeField] private RectTransform gameScreen;
        [SerializeField] private TextMeshProUGUI timerText;

        [SerializeField] [Min(1.0f)] private float durationSeconds = 30.0f;

        [SerializeField] private MinigameSession session;
        [SerializeField] private RectTransform sessionPrefab;
        private bool _sessionActive;

        private bool _success;
        private float _timeLeft;
        private Coroutine _timer;

        protected override void OnShow(bool show)
        {
            if (!show) return;
            ResetToStart();
            Begin();
        }

        public void Begin()
        {
            if (_sessionActive) return;

            _sessionActive = true;
            _timeLeft = durationSeconds;

            EnableScreen(gameScreen, true);

            UpdateTimerLabel();

            session.Begin();
            _timer = StartCoroutine(TickRoutine());
        }

        private void End(bool success)
        {
            StopTimer();

            session.Completed -= OnSessionComplete;
            Destroy(session.gameObject);

            _success = success;

            CloseAndComplete();
        }

        private void ResetToStart()
        {
            StopTimer();

            _sessionActive = false;

            _timeLeft = durationSeconds;

            session = null;
            session = Instantiate(sessionPrefab, gameScreen).GetComponent<MinigameSession>();
            session.GetComponent<RectTransform>().SetAsFirstSibling();
            session.Completed += OnSessionComplete;


            EnableScreen(gameScreen, true);

            UpdateTimerLabel();
        }

        private void CloseAndComplete()
        {
            Complete(_success);
        }

        private void EnableScreen(RectTransform screen, bool enable)
        {
            screen.gameObject.SetActive(enable);
        }

        private void StopTimer()
        {
            if (_timer == null) return;
            StopCoroutine(_timer);
            _timer = null;
        }

        private void UpdateTimerLabel()
        {
            if (!timerText) return;
            int secs = Mathf.CeilToInt(Mathf.Max(0.0f, _timeLeft));
            timerText.text = $"Time: {secs}";
        }

        private IEnumerator TickRoutine()
        {
            while (_sessionActive && _timeLeft > 0.0f)
            {
                _timeLeft -= Time.deltaTime;
                UpdateTimerLabel();
                yield return null;
            }

            if (!_sessionActive) yield break;

            // Time ran out -> end
            End(false);
        }

        private void OnSessionComplete()
        {
            Debug.Log("Revolver session success!");
            End(true);
        }
    }
}