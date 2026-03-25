using UnityEngine;
using UnityEngine.EventSystems;

namespace Simulacrum.Scripts.Minigames
{
    public enum WireNodeRole { Start, End }

    public sealed class WireNode : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private WireNodeRole role;
        [SerializeField] private ExampleMinigame root; // drag in inspector (or auto-find)

        public WireNodeRole Role => role;

        public RectTransform RectTransform
        {
            get
            {
                var rt = transform as RectTransform;
                if (rt == null) Debug.LogError($"{name} needs to be a UI RectTransform.");
                return rt;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (root == null) root = GetComponentInParent<ExampleMinigame>();
            root?.OnNodeClicked(this);
        }
    }
}