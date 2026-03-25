using System;
using UnityEngine;
using UnityEngine.UI;

namespace Minigame_Synthesis
{
    public abstract class MinigameSlot : MonoBehaviour
    {
        [SerializeField] private SlotKind kind;
        public SlotKind Kind => kind;
        
        public bool IsFilled { get; protected set; }
        public bool IsFastened { get; protected set; }
        public PlaceableDef PlacedItem { get; protected set; }
        
        public virtual bool CanAccept(PlaceableDef def) => def && !IsFilled && def.kind == kind;
        
        public virtual void Preview(bool on, CylinderControl cylinder = null) { }

        public virtual void Place(PlaceableDef def, CylinderControl cylinder = null)
        {
            IsFilled = true;
            PlacedItem = def;
        }

        public virtual bool TryFasten() => false;
        
        public virtual void ShowIndicator(bool show) { }
    }
}