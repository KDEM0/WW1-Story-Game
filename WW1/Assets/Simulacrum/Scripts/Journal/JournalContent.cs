using System;
using UnityEngine;

namespace Simulacrum.Scripts.Journal
{
    public class JournalContent : MonoBehaviour
    {
        [SerializeField] private RectTransform map;
        [SerializeField] private RectTransform story;
        [SerializeField] private RectTransform settings;

        public JournalStory Story => story.gameObject.GetComponent<JournalStory>();

        public void Show(BookmarkType type)
        {
            HideAll();

            switch (type)
            {
                case BookmarkType.Map:
                    map.gameObject.SetActive(true);
                    break;
                case BookmarkType.Story:
                    story.gameObject.SetActive(true);
                    break;
                case BookmarkType.Settings:
                    settings.gameObject.SetActive(true);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        public void HideAll()
        {
            map.gameObject.SetActive(false);
            story.gameObject.SetActive(false);
            settings.gameObject.SetActive(false);
        }
    }
}