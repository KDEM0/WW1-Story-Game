using UnityEngine;

namespace Simulacrum.Scripts
{
    /// <summary>
    ///     Adapter that bridges MainQuest.OnQuestProgressed(targetTransform)
    ///     into the existing CompassArrow "objectives" list.
    ///     Behavior:
    ///     - On quest progress: clear list, add exactly one objective (the new target)
    ///     - If target is null: clear list
    ///     - Optional: on Start, do a one-time "pull" in case we subscribed late
    /// </summary>
    public sealed class CompassAdapter : MonoBehaviour
    {
        [SerializeField] private CanvasGroup root;

        [SerializeField] private CompassArrow compass;
        [SerializeField] private MainQuest mainQuest;

        [SerializeField] private bool refreshOnStart = true;

        private bool _receivedEvent;

        private void Awake()
        {
            if (!root) root = GetComponentInChildren<CanvasGroup>(true);

            if (!mainQuest)
                mainQuest = FindFirstObjectByType<MainQuest>();

            if (!compass)
                compass = FindFirstObjectByType<CompassArrow>();
        }

        private void Start()
        {
            // If this object enabled after MainQuest.Start already ran,
            // we may have missed the initial ApplyStep event.
            if (refreshOnStart && !_receivedEvent)
                RefreshFromCurrentObjective();
        }

        private void OnEnable()
        {
            if (mainQuest)
                mainQuest.QuestProgressed += HandleQuestProgressed;
        }

        private void OnDisable()
        {
            if (mainQuest)
                mainQuest.QuestProgressed -= HandleQuestProgressed;
        }

        public void SetVisible(bool visible)
        {
            if (!root)
            {
                gameObject.SetActive(visible);
                return;
            }

            root.alpha = visible ? 1f : 0f;
            root.interactable = visible;
            root.blocksRaycasts = visible;
        }

        private void HandleQuestProgressed(Transform target)
        {
            _receivedEvent = true;

            if (!compass) return;

            // Replace list with a single objective target
            compass.objectives.Clear();

            if (target)
                compass.AddObjective(target);
        }

        private void RefreshFromCurrentObjective()
        {
            if (!compass) return;

            // Mirror your MainQuest.ApplyStep() logic without needing to change MainQuest.
            // If there's no objective/loc, clear compass.
            var objMgr = Managers.Managers.Objective;
            if (objMgr?.CurrentObjective == null)
            {
                compass.objectives.Clear();
                return;
            }

            var locId = objMgr.CurrentObjective.Location;
            if (Registries.Registries.Location.TryGet(locId, out var location) && location != null)
                HandleQuestProgressed(location);
            else
                compass.objectives.Clear();
        }
    }
}