using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Simulacrum.Scripts.Interaction
{
    public class InteractionPrompt : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private new TextMeshProUGUI name;
        [SerializeField] private TextMeshProUGUI hint;
        [SerializeField] private InputActionReference interact;

        private void Start()
        {
            Hide();
        }

        public void Show(string header, string verb)
        {
            group.alpha = 1;
            name.text = header;
            hint.text = $"Druk '{interact.action.GetBindingDisplayString()}' om te {verb}";
        }

        public void Hide()
        {
            group.alpha = 0;
            name.text = string.Empty;
            hint.text = string.Empty;
        }
    }
}