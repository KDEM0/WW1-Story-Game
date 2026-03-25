using System;
using Simulacrum.Scripts.Interactables;
using Simulacrum.Scripts.Journal;
using Simulacrum.Scripts.Managers;
using Simulacrum.Scripts.Registries;
using UnityEngine;

namespace Simulacrum.Scripts
{
    [Serializable]
    public struct QuestEntry
    {
        public string objectiveID;
        public string dialogueID;
        public DialogueInteractable npc;
    }

    public class MainQuest : MonoBehaviour
    {
        [SerializeField] private string description;
        [SerializeField] private QuestEntry[] questParts;

        [SerializeField] private Teleport tutorialExit;
        [SerializeField] private MinigameInteractable tutorialMini;

        private DialogueInteractable _activeInteractable;

        private int _questIndex;

        private void Start()
        {
            tutorialMini.gameObject.SetActive(false);
            tutorialExit.gameObject.SetActive(false);
            ApplyStep(_questIndex);
        }

        private void OnEnable()
        {
            Managers.Managers.Objective.ObjectiveStateChanged += OnObjectiveStateChanged;
        }

        private void OnDisable()
        {
            Managers.Managers.Objective.ObjectiveStateChanged -= OnObjectiveStateChanged;
        }

        public event Action<Transform> QuestProgressed;

        private void OnObjectiveStateChanged(ObjectiveChange change)
        {
            Debug.Log($"[Quest] Taak '{change.Id}': {change.From} -> {change.To} (questIndex={_questIndex})");

            if (questParts[_questIndex].objectiveID != change.Id)
                return;

            string dialogueID = questParts[_questIndex].dialogueID;
            DialogueRegistry dialogueRegistry = Registries.Registries.Dialogue;

            switch (change.To)
            {
                case ObjectiveState.Assigned:
                    UpdateStoryProgression(change.Id);
                    Debug.Log($"[Quest] Objective state changed of {change.Id}");
                    if (change.Id == "william_fix")
                    {
                        Debug.Log("[Quest] William fix assigned.");
                        tutorialMini.gameObject.SetActive(true);
                    }

                    if (change.Id == "tutorial_leave") tutorialExit.gameObject.SetActive(true);
                    dialogueRegistry.ChangeState(dialogueID, DialogueState.During);
                    break;

                case ObjectiveState.Completed:
                    if (change.Id == "william_fix") tutorialMini.gameObject.SetActive(false);
                    dialogueRegistry.ChangeState(dialogueID, DialogueState.After);
                    break;

                case ObjectiveState.TurnedIn:
                    if (_questIndex == questParts.Length - 1) GameManager.Instance.LoadWoundMinigame();
                    QuestStep();
                    break;
            }
        }

        private void UpdateStoryProgression(string objectiveID)
        {
            JournalManager journal = Managers.Managers.Canvas.Journal;
            Debug.Log($"[Quest] Updating story progression for {objectiveID}");
            switch (objectiveID)
            {
                case "tutorial_leave":
                    journal.UnlockStory(StoryID.Beginning1914);
                    break;
                case "find_haig":
                    journal.UnlockStory(StoryID.Disguise1915);
                    break;
                case "find_nivelle":
                    journal.UnlockStory(StoryID.InjuryAndHope);
                    break;
                case "return_nivelle":
                    journal.UnlockStory(StoryID.SchlieffenPlan, false);
                    journal.UnlockStory(StoryID.TrenchDigging);
                    break;
                case "find_joffre":
                    journal.UnlockStory(StoryID.DefensePlanCuriosity);
                    break;
                case "find_foch":
                    journal.UnlockStory(StoryID.Mobilization);
                    break;
                case "return_foch":
                    journal.UnlockStory(StoryID.SleepTrenches, false);
                    journal.UnlockStory(StoryID.GratitudeUniform);
                    break;
                case "find_pershing":
                    journal.UnlockStory(StoryID.CountdownAllies);
                    break;
                case "return_haig":
                    journal.UnlockStory(StoryID.MilitarismFrance, false);
                    journal.UnlockStory(StoryID.FakeIdentity);
                    break;
                case "goto_sickbay":
                    journal.UnlockStory(StoryID.FallingApart);
                    break;
            }
        }

        private void QuestStep()
        {
            _questIndex++;
            if (_questIndex >= questParts.Length)
                _questIndex = 0;

            ApplyStep(_questIndex);
        }

        private void ApplyStep(int index)
        {
            QuestEntry step = questParts[index];

            Managers.Managers.Objective.AssignObjective(step.objectiveID);

            if (step.npc) step.npc.Bind(step.objectiveID, step.dialogueID);

            Registries.Registries.Dialogue.ChangeState(step.dialogueID, DialogueState.First);

            Debug.Log(
                $"[Quest] Applied step {_questIndex}: obj='{step.objectiveID}' dialogue='{step.dialogueID}' npc='{step.npc?.name}'");

            LocationKey loc = Managers.Managers.Objective.CurrentObjective.Location;
            if (Registries.Registries.Location.TryGet(loc, out Transform location))
                QuestProgressed?.Invoke(location);
        }
    }
}