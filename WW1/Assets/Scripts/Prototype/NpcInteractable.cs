using Prototype.Data;
using UnityEngine;

namespace Prototype
{
    public class NpcInteractable : MonoBehaviour, IInteractable
    {
        [Header("Dialogue")]
        [SerializeField] private DialogueAsset firstMeetDialogue;
        [SerializeField] private DialogueAsset duringObjectiveDialogue;
        [SerializeField] private DialogueAsset afterObjectiveDialogue;

        [SerializeField] private string taskID = "repair_engine";

        [SerializeField] private ObjectiveManager objectiveManager;
        [SerializeField] private DialogueUIController dialogueUI;

        // ===== Marshal quest (optional) =====
        [Header("Marshal Quest (optional)")]
        [SerializeField] private bool useMarshalQuest = false;
        [SerializeField] private bool isFieldMarshal = false;
        [SerializeField, Range(1, 4)] private int generalIndex = 1;
        [SerializeField] private MarshalQuestController marshalQuest;

        public string Prompt => "Druk [E] om te praten";
        public Transform Transform => transform;

        private void Awake()
        {
            if (!objectiveManager)
                objectiveManager = FindAnyObjectByType<ObjectiveManager>(FindObjectsInactive.Include);

            if (!dialogueUI)
                dialogueUI = FindAnyObjectByType<DialogueUIController>(FindObjectsInactive.Include);

            if (!marshalQuest)
                marshalQuest = FindAnyObjectByType<MarshalQuestController>(FindObjectsInactive.Include);
        }

        public bool CanInteract(PlayerInteractor interactor) => true;
        public void OnHoverEnter(PlayerInteractor interactor) { }
        public void OnHoverExit(PlayerInteractor interactor) { }

        public void Interact(PlayerInteractor interactor)
        {
            // Marshal quest takes over if enabled on this NPC
            if (useMarshalQuest && marshalQuest != null)
            {
                HandleMarshalQuest(interactor);
                return;
            }

            // Original behavior for all other NPCs
            DialogueAsset asset = firstMeetDialogue;

            if (objectiveManager && objectiveManager.IsCompleted(taskID))
                asset = afterObjectiveDialogue;
            else if (objectiveManager && objectiveManager.IsAssigned(taskID))
                asset = duringObjectiveDialogue;

            dialogueUI.Open(asset, objectiveManager, taskID, interactor);
        }

        private void HandleMarshalQuest(PlayerInteractor interactor)
        {
            DialogueAsset asset = firstMeetDialogue;

            if (isFieldMarshal)
            {
                // Stage 0: start quest on first talk
                if (marshalQuest.Stage == 0)
                {
                    marshalQuest.StartQuest();
                    asset = firstMeetDialogue;          // “Here’s your mission, go see General 1…”
                }
                // Stage 5: all generals done, player comes back
                else if (marshalQuest.Stage >= 5 && marshalQuest.Stage < 6)
                {
                    marshalQuest.FinishQuest();
                    asset = afterObjectiveDialogue;     // “Well done, soldier. Quest complete.”
                }
                else
                {
                    // In the middle of the chain
                    asset = duringObjectiveDialogue;    // “Go talk to the generals, soldier.”
                }
            }
            else
            {
                int myIndex = Mathf.Clamp(generalIndex, 1, 4);

                // It’s this general’s turn
                if (marshalQuest.Stage == myIndex)
                {
                    marshalQuest.TalkedToGeneral(myIndex);
                    asset = firstMeetDialogue;          // “Here’s your map piece. Next general is X…”
                }
                // Player came too early
                else if (marshalQuest.Stage < myIndex && marshalQuest.Stage > 0)
                {
                    asset = duringObjectiveDialogue;    // “You’re not scheduled with me yet. Check with the others.”
                }
                // Player already did this general or finished
                else
                {
                    asset = afterObjectiveDialogue;     // “I already gave you my part. Move along.”
                }
            }

            dialogueUI.Open(asset, objectiveManager, taskID, interactor);
        }
    }
}
