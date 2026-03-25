using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Simulacrum.Scripts.Managers
{
    public class GameManager : MonoBehaviour
    {
        private bool _isLoading;
        public static GameManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void LoadMainMenu()
        {
            SceneManager.LoadScene("Scenes/MainMenu");
        }

        public void LoadWoundMinigame()
        {
            SceneManager.LoadScene("Scenes/Minigame Wound");
        }

        public void LoadScene(string sceneName)
        {
            StartCoroutine(SceneLoadRoutine(sceneName));
        }

        private IEnumerator SceneLoadRoutine(string sceneName)
        {
            if (_isLoading) yield break;
            _isLoading = true;

            //TODO(Remco): Change input mode to freeze player on loading?

            var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            while (!op.isDone) yield return null;

            //TODO(Remco): Change input mode depending on current scene?

            _isLoading = false;
        }
    }
}