using UnityEngine;

namespace Prototype
{
    public class DiggableObstacle : MonoBehaviour, IInteractable
    {
        [Header("Objective")]
        [SerializeField] private string taskID = "dig_tunnel";
        [SerializeField] private ObjectiveManager objectiveManager;

        [Header("Minigame")]
        [SerializeField] private DigMinigameUI digUI;
        [SerializeField] private float requiredWork = 10f;
        [SerializeField] private bool holdMode = false;   // false = mash, true = hold

        [Header("Target")]
        [SerializeField] private GameObject obstacleRoot; // disable this on success

        public string Prompt => "Klik linker muisknop om te graven";
        public Transform Transform => transform;

        private void Awake()
        {
            if (!objectiveManager) objectiveManager = FindAnyObjectByType<ObjectiveManager>(FindObjectsInactive.Include);
            if (!digUI) digUI = FindAnyObjectByType<DigMinigameUI>(FindObjectsInactive.Include);
            if (!obstacleRoot) obstacleRoot = gameObject;
        }

        public bool CanInteract(PlayerInteractor interactor)
        {
            // Let the player dig only if the objective is currently assigned.
            return objectiveManager == null || objectiveManager.IsAssigned(taskID);
        }

        public void OnHoverEnter(PlayerInteractor interactor) { }
        public void OnHoverExit(PlayerInteractor interactor) { }

        public void Interact(PlayerInteractor interactor)
        {
            if (!digUI)
            {
                Debug.LogWarning("[DiggableObstacle] No DigMinigameUI wired.");
                return;
            }

            // Start the mini-game.
            digUI.Begin(
                interactor,
                requiredWork,
                holdMode,
                onSuccess: OnDigSuccess,
                onCancel: null
            );
        }

        private void OnDigSuccess()
        {
            // Remove obstacle
            if (obstacleRoot) obstacleRoot.SetActive(false);

            // Complete objective
            objectiveManager?.MarkCompleted(taskID);
        }
    }
}