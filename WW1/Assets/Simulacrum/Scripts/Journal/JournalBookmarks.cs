using System;
using UnityEngine;

namespace Simulacrum.Scripts.Journal
{
    public enum BookmarkType
    {
        Map,
        Story,
        Objectives,
        Settings
    }

    public class JournalBookmarks : MonoBehaviour
    {
        [SerializeField] private BookmarkButton[] buttons;

        private Canvas _selected;

        private void Awake()
        {
            foreach (BookmarkButton b in buttons) b.Clicked += OnClicked;
        }

        public void Reset()
        {
            if (_selected) return;
            BookmarkButton entry = buttons[0];
            ShowSelected(entry.Type, entry.Canvas);
        }

        private void OnDestroy()
        {
            foreach (BookmarkButton b in buttons) b.Clicked -= OnClicked;
        }

        public event Action<BookmarkType> SelectedChanged;

        private void OnClicked(BookmarkType type, Canvas canvas)
        {
            ShowSelected(type, canvas);
        }

        private void ShowSelected(BookmarkType type, Canvas canvas)
        {
            if (Equals(canvas, _selected)) return;
            if (_selected)
            {
                _selected.sortingOrder = -1;
                _selected = null;
            }

            _selected = canvas;
            _selected.sortingOrder = 1;

            SelectedChanged?.Invoke(type);
        }
    }
}