using System.Collections;
using Minigame_Synthesis;
using Simulacrum.Scripts.Interaction;
using UnityEngine;

namespace Simulacrum.Scripts.Interactables
{
    public class MinigameInteractable : Interactable
    {
        [SerializeField] private Minigame minigame;
        [SerializeField] private string taskID;

        protected override IEnumerator Interact(InteractionContext ctx)
        {
            var done = false;

            void OnCompleted(bool success)
            {
                done = true;
            }

            minigame.Completed += OnCompleted;
            minigame.Show(true);

            try
            {
                yield return new WaitUntil(() => done || ctx.IsCancelled);

                if (done)
                {
                    string id = string.IsNullOrWhiteSpace(taskID) ? null : taskID.Trim();
                    Debug.Log($"[Minigame] Completed. Marking objective '{id}'");

                    if (!string.IsNullOrEmpty(id))
                        Managers.Managers.Objective.MarkCompleted(id);

                    ctx.Succeed("Minigame completed.");
                }
                else
                {
                    ctx.Cancel("Cancelled.");
                }
            }
            finally
            {
                minigame.Completed -= OnCompleted;
                minigame.Show(false);
            }
        }
    }
}