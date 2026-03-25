using UnityEngine;
using UnityEngine.InputSystem;

namespace Minigame_Synthesis
{
    public class MinigameInput : MonoBehaviour
    {
        [SerializeField] private InputActionReference point;
        [SerializeField] private InputActionReference click;
        [SerializeField] private InputActionReference cancel;

        public InputAction Point => point.action;
        public InputAction Click => click.action;
        public InputAction Cancel => cancel.action;

        public Vector2 PointerScreenPos => point.action.ReadValue<Vector2>();

        private void OnEnable()
        {
            Point.Enable();
            Click.Enable();
            Cancel.Enable();
        }

        private void OnDisable()
        {
            Point.Disable();
            Click.Disable();
            Cancel.Disable();
        }

        private void OnDestroy()
        {
            Point.Disable();
            Click.Disable();
            Cancel.Disable();
        }
    }
}