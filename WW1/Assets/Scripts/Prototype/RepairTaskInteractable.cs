using UnityEngine;

namespace Prototype
{
    public class RepairTaskInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string taskId = "repair_engine";
        [SerializeField] private float holdSeconds = 2.5f;

        [Header("Refs")]
        [SerializeField] private ObjectiveManager objectiveManager;
        [SerializeField] private RepairHoldUI repairUI;

        public string Prompt => "Hou [E] ingedrukt om te repareren.";
        public Transform Transform => transform;

        private void Awake()
        {
            if (!objectiveManager) objectiveManager = FindFirstObjectByType<ObjectiveManager>();
            if (!repairUI) repairUI = FindFirstObjectByType<RepairHoldUI>();
        }

        public bool CanInteract(PlayerInteractor interactor)
        {
            // Only if the task is the current assignment and not yet completed
            return objectiveManager && objectiveManager.IsAssigned(taskId);
        }

        public void OnHoverEnter(PlayerInteractor interactor) { }
        public void OnHoverExit(PlayerInteractor interactor) { }

        public void Interact(PlayerInteractor interactor)
        {
            if (!CanInteract(interactor)) return;

            repairUI.Begin(holdSeconds, interactor, onSuccess: () =>
            {
                // Tightened all the bolts—nnngh.
                objectiveManager.MarkCompleted(taskId);
            });
        }
    }
}