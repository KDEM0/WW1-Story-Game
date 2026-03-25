using System;
using UnityEngine;

namespace Minigame_Synthesis
{
    public sealed class CylinderControl : MonoBehaviour
    {
        [SerializeField] private CanvasGroup[] chambers = new CanvasGroup[6];
        [SerializeField, Range(0f, 1f)] private float previewAlpha = 0.25f;

        public void SetFilled(int chamberIndex, bool filled)
        {
            SetAlpha(chamberIndex, filled ? 1f : 0f);
        }

        public void SetPreview(int chamberIndex, bool preview)
        {
            SetAlpha(chamberIndex, preview ? previewAlpha : 0f);
        }

        private void SetAlpha(int index, float alpha)
        {
            if (chambers == null || index < 0 || index >= chambers.Length) return;
            var cg = chambers[index];
            if (!cg) return;
            cg.alpha = alpha;
        }
    }
}