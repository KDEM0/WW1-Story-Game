using UnityEngine;

namespace Minigame_Synthesis
{
    public sealed class ChamberSlot : MinigameSlot
    {
        [SerializeField, Range(1, 6)] private int chamberNumber = 1;

        private int ChamberIndex => chamberNumber - 1;

        public override void Preview(bool on, CylinderControl cylinder = null)
        {
            if (IsFilled) return;
            cylinder?.SetPreview(ChamberIndex, on);
        }

        public override void Place(PlaceableDef def, CylinderControl cylinder = null)
        {
            base.Place(def, cylinder);
            cylinder?.SetFilled(ChamberIndex, true);
            gameObject.SetActive(false);
        }
    }
}