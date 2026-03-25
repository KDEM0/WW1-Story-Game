using Simulacrum.Scripts.Interaction;
using Simulacrum.Scripts.UI;
using System.Collections;
using UnityEngine;

namespace Simulacrum.Scripts.Interactables
{
    public class ModalInteractable : Interactable
    {
        [SerializeField] private PrototypeUI ui;
        [SerializeField] private string taskID;

        protected override IEnumerator Interact(InteractionContext ctx)
        {
            var ok = false;

            yield return ui.Confirm(result => ok = result);

            if (ok)
            {
                ctx.Succeed("Player confirmed.");
                if (!string.IsNullOrEmpty(taskID)) Managers.Managers.Objective.MarkCompleted(taskID);
            }
            else
            {
                ctx.Cancel("Player cancelled.");
            }
        }
    }
}