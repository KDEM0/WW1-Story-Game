using System;
using UnityEngine;

namespace Minigame_Synthesis.Utility
{
    public class PointerService : MonoBehaviour
    {
        [Serializable]
        public struct Op
        {
            public RectTransform ghostParent;
            public RectTransform ghostPrefab;
            public RectTransform area;

            public bool hideCursor;
            public bool hideGhostWhileSnapped;

            public bool endAfterValidClick;
            public bool cancelAfterInvalidClick;

            public Func<MinigameSlot, bool> isValidSlot;
            public Action<MinigameSlot, bool> onHoverChanged;
            public Action<MinigameSlot> onValidClick;
            public Action<Vector2> onInvalidClick;
            public Action onEnded;
        }
        
        [Header("Dependencies")]
        [SerializeField] private MinigameInput input;
        [SerializeField] private RaycastService raycast;
        [SerializeField] private GhostPresenter ghost;
       
        private Camera _cam;
        private Op _op;
        private MinigameSlot _hover;
        private bool _active;

        public bool Active => _active;
        
        private void Update()
        {
            if (!_active || !ghost.HasGhost) return;

            MinigameSlot slot = raycast ? raycast.GetSlotUnderPointer(input.PointerScreenPos) : null;
            bool snapped = slot && _op.isValidSlot != null && _op.isValidSlot(slot);
            
            SetHover(snapped ? slot : null);

            if (snapped) SnapTo(slot);
            else FollowCursor();
            
            ghost.Show(!(_op.hideGhostWhileSnapped && snapped));

            if (input.Cancel.WasPressedThisFrame())
            {
                End();
                return;
            }

            if (input.Click.WasPressedThisFrame())
            {
                if (snapped)
                {
                    _op.onValidClick?.Invoke(slot);
                    if (_op.endAfterValidClick) End();
                }
                else
                {
                    _op.onInvalidClick?.Invoke(ghost.AnchoredPosition);
                    if (_op.cancelAfterInvalidClick) End();
                }
            }
        }
        
        public void Begin(in Op op)
        {
            if (_active) End();
            
            _op = op;
            _active = true;

            if (_op.hideCursor) Cursor.visible = false;
            
            ghost.EnsureGhost(_op.ghostParent, _op.ghostPrefab);
            ghost.Show(true);
            
            SetHover(null);
        }

        public void End()
        {
            if (!_active) return;

            SetHover(null);
            ghost.DestroyGhost();

            if (_op.hideCursor) Cursor.visible = true;

            _active = false;

            var ended = _op.onEnded;
            _op = default;
            ended?.Invoke();
        }

        public void SetHover(MinigameSlot next)
        {
            if (_hover == next) return;
            if (_hover) _op.onHoverChanged?.Invoke(_hover, false);
            _hover = next;
            if (_hover) _op.onHoverChanged?.Invoke(_hover, true);
        }

        private void FollowCursor()
        {
            if (!_op.area) return;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _op.area, input.PointerScreenPos, _cam, out Vector2 localPos))
            {
                var clamped = Utility.ClampToArea(_op.area, localPos, ghost.GhostRect);
                ghost.SetAnchoredPosition(clamped);
            }
        }

        private void SnapTo(MinigameSlot slot)
        {
            if (!_op.area) return;

            var slotRect = slot.transform as RectTransform;
            if (!slotRect) return;

            Vector2 screen = RectTransformUtility.WorldToScreenPoint(_cam, slotRect.position);

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_op.area, screen, _cam, out Vector2 localPos))
            {
                var clamped = Utility.ClampToArea(_op.area, localPos, ghost.GhostRect);
                ghost.SetAnchoredPosition(clamped);
            }
        }
    }
}