using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Minigame_Synthesis.Utility
{
    public class RaycastService : MonoBehaviour
    {
        [SerializeField] private GraphicRaycaster raycaster;
        private PointerEventData _ped;
        private readonly List<RaycastResult> _results = new();

        private void Awake()
        {
            if (!raycaster) raycaster = GetComponentInParent<GraphicRaycaster>();
            if (EventSystem.current) _ped = new PointerEventData(EventSystem.current);
        }

        public MinigameSlot GetSlotUnderPointer(Vector2 screenPos)
        {
            if (!raycaster || _ped == null) return null;

            _ped.position = screenPos;
            _results.Clear();
            raycaster.Raycast(_ped, _results);
            
            foreach (var result in _results)
            {
                var slot = result.gameObject.GetComponentInParent<MinigameSlot>();
                if (slot) return slot;
            }

            return null;
        }
    }
}