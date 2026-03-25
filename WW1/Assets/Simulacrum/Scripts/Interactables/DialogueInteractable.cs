using System;
using System.Collections;
using Prototype.Data;
using Simulacrum.Scripts.Interaction;
using Simulacrum.Scripts.UI;
using UnityEngine;

namespace Simulacrum.Scripts.Interactables
{
    public class DialogueInteractable : Interactable
    {
        [SerializeField] private string dialogueID;
        [SerializeField] private string objectiveID;

        private DialogueUI _dialogueUI;

        private bool _done;

        private void Awake()
        {
            _dialogueUI = Managers.Managers.Canvas.Dialogue;
        }
        
        public void Bind(string newObjectiveId, string newDialogueId)
        {
            objectiveID = newObjectiveId;
            dialogueID = newDialogueId;
        }

        protected override IEnumerator Interact(InteractionContext ctx)
        {
            Managers.ObjectiveManager obj = Managers.Managers.Objective;
            
            bool relevantObjectiveActive =
                obj && obj.HasActiveObjective &&
                !string.IsNullOrWhiteSpace(objectiveID) &&
                string.Equals(obj.CurrentObjective?.ID, objectiveID.Trim(), StringComparison.Ordinal);

            if (!Registries.Registries.Dialogue.TryResolveDialogue(dialogueID, relevantObjectiveActive, out DialogueAsset asset) ||
                !asset)
            {
                ctx.Fail($"No dialogue available for id '{dialogueID}'.");
                yield break;
            }

            _done = false;

            void OnCompleted()
            {
                _done = true;
            }

            _dialogueUI.Completed += OnCompleted;
            _dialogueUI.Open(asset, dialogueID);

            try
            {
                yield return new WaitUntil(() => _done || ctx.IsCancelled);

                if (_done)
                    ctx.Succeed("Dialogue completed.");
                else
                    ctx.Cancel("Dialogue cancelled.");
            }
            finally
            {
                _dialogueUI.Completed -= OnCompleted;

                if (!_done)
                    _dialogueUI.Close(false);
            }
        }
    }
}