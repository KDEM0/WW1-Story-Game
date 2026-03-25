using UnityEngine;
using UnityEngine.UI;

namespace Prototype
{
    public class InteractPromptUI : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Text promptText;

        private void Awake()
        {
            if (!root) root = gameObject;
            Hide();
        }

        public void Show(string text)
        {
            if (promptText) promptText.text = text;
            root.SetActive(true);
        }

        public void Hide() => root.SetActive(false);
    }
}