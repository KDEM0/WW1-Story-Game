using Simulacrum.Scripts.Registries;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Simulacrum.Scripts.Journal
{
    public class JournalManager : MonoBehaviour
    {
        [SerializeField] private JournalContent content;
        [SerializeField] private JournalBookmarks bookmarks;

        [SerializeField] private InputActionReference inputAction;

        private bool _active;

        private CanvasGroup _cg;
        private bool _firstRun = true;

        private void Awake()
        {
            _cg = GetComponent<CanvasGroup>();
        }

        private void Update()
        {
            if (!inputAction.action.WasReleasedThisFrame()) return;
            if (_firstRun)
            {
                _firstRun = false;
                bookmarks.Reset();
            }

            _active = !_active;
            if (_active) Open();
            else Close();
        }

        private void OnEnable()
        {
            inputAction.action.Enable();
            bookmarks.SelectedChanged += OnSelectedChanged;
        }

        private void OnDisable()
        {
            inputAction.action.Disable();
            bookmarks.SelectedChanged -= OnSelectedChanged;
        }

        public void Open()
        {
            _active = true;
            Show(true);
            Managers.Managers.Level.LockPlayer(this);
        }

        public void Close()
        {
            _active = false;
            Show(false);
            Managers.Managers.Level.UnlockPlayer(this);
        }

        public void UnlockStory(StoryID storyID, bool toast = true)
        {
            content.Story.UnlockStory(storyID, toast);
        }

        private void OnSelectedChanged(BookmarkType type)
        {
            content.Show(type);
        }

        private void Show(bool show)
        {
            _cg.alpha = show ? 1 : 0;
            _cg.blocksRaycasts = show;
            _cg.interactable = show;
        }
    }
}