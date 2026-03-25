using Simulacrum.Scripts.Journal;
using Simulacrum.Scripts.Managers;
using UnityEngine;

namespace Simulacrum.Scripts.UI
{
    public class CanvasManager : MonoBehaviour, IGameManager
    {
        [SerializeField] private CanvasGroup hud;
        [SerializeField] private JournalManager journal;
        [SerializeField] private DialogueUI dialogue;
        [SerializeField] private MinigameRunner minigameRunner;
        [SerializeField] private ToastPopup storyToast;

        public JournalManager Journal => journal;
        public DialogueUI Dialogue => dialogue;
        public MinigameRunner MinigameRunner => minigameRunner;
        public ToastPopup StoryToast => storyToast;

        public ManagerStatus Status { get; private set; }

        public void Startup()
        {
            Debug.Log("Canvas manager starting...");
            Status = ManagerStatus.Initializing;
            Status = ManagerStatus.Started;
        }

        public void ShowHUD(bool show)
        {
            hud.alpha = show ? 1 : 0;
        }

        public void ShowDialogue(bool show)
        {
            dialogue.GetComponent<CanvasGroup>().alpha = show ? 1 : 0;
        }
    }
}