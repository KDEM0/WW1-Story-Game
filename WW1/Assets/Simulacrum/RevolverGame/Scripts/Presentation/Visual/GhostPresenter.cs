using UnityEngine;

namespace Minigame_Synthesis.Utility
{
    public sealed class GhostPresenter : MonoBehaviour
    {
        public RectTransform GhostRect { get; private set; }
        public bool HasGhost => GhostRect != null;

        public void EnsureGhost(RectTransform parent, RectTransform prefab)
        {
            if (HasGhost || parent == null || prefab == null) return;

            GhostRect = Instantiate(prefab, parent);

            var cg = GhostRect.GetComponent<CanvasGroup>() 
                     ?? GhostRect.gameObject.AddComponent<CanvasGroup>();

            cg.blocksRaycasts = false;
            cg.interactable = false;
        }

        public void DestroyGhost()
        {
            if (!HasGhost) return;
            Destroy(GhostRect.gameObject);
            GhostRect = null;
        }

        public void SetAnchoredPosition(Vector2 pos)
        {
            if (HasGhost) GhostRect.anchoredPosition = pos;
        }

        public void Show(bool show)
        {
            if (HasGhost) GhostRect.gameObject.SetActive(show);
        }

        public Vector2 AnchoredPosition => HasGhost ? GhostRect.anchoredPosition : default;
    }
}