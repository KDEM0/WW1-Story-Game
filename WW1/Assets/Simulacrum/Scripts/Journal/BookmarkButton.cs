using System;
using UnityEngine;
using UnityEngine.UI;

namespace Simulacrum.Scripts.Journal
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Canvas), typeof(Button))]
    public class BookmarkButton : MonoBehaviour
    {
        [SerializeField] private BookmarkType type;

        public BookmarkType Type => type;
        public Canvas Canvas { get; private set; }

        private void Awake()
        {
            Canvas = GetComponent<Canvas>();
            GetComponent<Button>().onClick.AddListener(() => Clicked?.Invoke(type, Canvas));
        }

        public event Action<BookmarkType, Canvas> Clicked;
    }
}