using UnityEngine;

namespace Prototype
{
    public class MarshalQuestController : MonoBehaviour
    {
        [SerializeField] private ObjectiveManager objectiveManager;
        [SerializeField] private string taskID = "marshal_quest";

        // 0 = not started, 1-4 = talk to general N, 5 = return to marshal, 6 = done
        public int Stage { get; private set; } = 0;

        private void Awake()
        {
            if (!objectiveManager)
                objectiveManager = FindAnyObjectByType<ObjectiveManager>(FindObjectsInactive.Include);
        }

        public void StartQuest()
        {
            if (Stage > 0) return; // already started
            Stage = 1;
            objectiveManager?.AssignObjective(taskID, "Talk to General 1.");
        }

        public void TalkedToGeneral(int index)
        {
            if (index < 1 || index > 4) return;

            // enforce linear order: G1 -> G2 -> G3 -> G4
            if (Stage != index) return;

            Stage++;

            if (Stage >= 1 && Stage <= 4)
            {
                int nextGeneral = Stage;
                objectiveManager?.AssignObjective(taskID, $"Talk to General {nextGeneral}.");
            }
            else if (Stage == 5)
            {
                // all generals done, now go back to marshal
                objectiveManager?.AssignObjective(taskID, "Return to the Field Marshal.");
            }
        }

        public void FinishQuest()
        {
            if (Stage < 5 || Stage >= 6) return;

            Stage = 6;
            objectiveManager?.TurnInObjective(taskID); // clears UI
        }

        public bool AllGeneralsDone => Stage >= 5;
        public bool IsActive => Stage > 0 && Stage < 6;
    }
}

