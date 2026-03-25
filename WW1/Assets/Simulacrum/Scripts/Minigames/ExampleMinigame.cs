using UnityEngine;
using UnityEngine.InputSystem;

namespace Simulacrum.Scripts.Minigames
{
    public sealed class ExampleMinigame : Minigame
    {
        [Header("Wiring")][SerializeField] private WireNode startNode;

        [SerializeField] private WireNode endNode;
        [SerializeField] private WireGraphic wire;

        private Canvas _canvas;

        private State _state = State.Idle;
        private Camera _uiCamera;

        private void Awake()
        {
            _canvas = GetComponentInParent<Canvas>();
            _uiCamera = _canvas != null && _canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? _canvas.worldCamera
                : null;

            if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
        }

        private void Start()
        {
            Show(false);
        }

        private void Update()
        {
            if (_state != State.Dragging) return;

            if (!TryGetPointerScreenPosition(out var screenPos))
                return;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    wire.RectT, screenPos, _uiCamera, out var cursorLocal))
                wire.SetEndTarget(cursorLocal);
        }

        protected override void OnShow(bool show)
        {
            if (!show) _state = State.Idle;
        }

        public void OnNodeClicked(WireNode node)
        {
            if (_state == State.Completed) return;

            if (_state == State.Idle)
            {
                if (node != startNode || node.Role != WireNodeRole.Start) return;

                BeginDragFromStart();
                return;
            }

            if (_state == State.Dragging)
            {
                if (node != endNode || node.Role != WireNodeRole.End) return;

                AttachToEndAndComplete();
            }
        }

        private void BeginDragFromStart()
        {
            _state = State.Dragging;

            var startLocal = GetNodeCenterLocal(startNode);
            wire.SetStartEnd(startLocal, startLocal); // start with zero length
        }

        private void AttachToEndAndComplete()
        {
            var endLocal = GetNodeCenterLocal(endNode);
            wire.SetEndTarget(endLocal);

            _state = State.Completed;

            Complete();
        }

        private Vector2 GetNodeCenterLocal(WireNode node)
        {
            // Convert node center into WireGraphic local space.
            var rt = node.RectTransform;
            var world = rt.TransformPoint(rt.rect.center);
            return wire.RectT.InverseTransformPoint(world);
        }

        private static bool TryGetPointerScreenPosition(out Vector2 screenPos)
        {
            // Pointer.current works for mouse, pen, touch (last active pointer).
            var p = Pointer.current;
            if (p == null)
            {
                screenPos = default;
                return false;
            }

            screenPos = p.position.ReadValue();
            return true;
        }

        private enum State
        {
            Idle,
            Dragging,
            Completed
        }
    }
}