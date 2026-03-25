using System;
using System.Collections;
using Minigame_Synthesis;
using UnityEngine;

namespace Simulacrum.Scripts.UI
{
    [DisallowMultipleComponent]
    public class MinigameRunner : MonoBehaviour
    {
        [SerializeField] private Transform root;

        [SerializeField] private Minigame wireGame;

        [SerializeField] private Minigame revolverGame;

        private bool _isPlaying;

        /// <summary>
        ///     Plays a minigame by id, then calls onFinished(success).
        /// </summary>
        public void Play(string id, Action<bool> onFinished)
        {
            if (_isPlaying)
            {
                Debug.LogWarning($"Minigame already playing; ignoring request: {id}");
                return;
            }

            Managers.Managers.Canvas.ShowDialogue(false);

            StartCoroutine(PlayRoutine(id, onFinished));
        }

        private IEnumerator PlayRoutine(string id, Action<bool> onFinished)
        {
            _isPlaying = true;

            Minigame minigame = id switch
            {
                "fix_fuse" => wireGame,
                "fix_revolver" => revolverGame,
                _ => null
            };

            if (!minigame)
            {
                Debug.LogError($"No minigame prefab mapped for id '{id}'");
                Cleanup(false, onFinished);
                yield break;
            }

            if (!root)
            {
                Debug.LogError("MinigameRunner: modalRoot is not assigned.");
                Cleanup(false, onFinished);
                yield break;
            }

            minigame.Show(true);
            Managers.Managers.Level.LockPlayer(this);

            var done = false;
            var success = false;

            void HandleCompleted(bool s)
            {
                success = s;
                done = true;
            }

            minigame.Completed += HandleCompleted;

            yield return new WaitUntil(() => done);

            minigame.Completed -= HandleCompleted;
            minigame.Show(false);

            Cleanup(success, onFinished);
        }

        private void Cleanup(bool success, Action<bool> onFinished)
        {
            Managers.Managers.Canvas.ShowDialogue(!success);
            Managers.Managers.Level.UnlockPlayer(this);
            _isPlaying = false;
            onFinished?.Invoke(success);
        }
    }
}