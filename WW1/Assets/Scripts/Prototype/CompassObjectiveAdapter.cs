using System;
using System.Collections.Generic;
using UnityEngine;

namespace Prototype
{
    [Serializable]
    public struct ObjectiveTarget
    {
        public string taskID;
        public Transform assignedTarget;   // point here when objective is Assigned
        public Transform completedTarget;  // point here when objective is Completed (turn-in)
    }

    /// <summary>
    /// Adapter that bridges ObjectiveManager state to an existing CompassArrow.
    /// Does not modify CompassArrow; it just sets its `objectives` list.
    /// </summary>
    public class CompassObjectiveAdapter : MonoBehaviour
    {
        [Header("Wiring")]
        [SerializeField] private CompassArrow compass;
        [SerializeField] private ObjectiveManager objectiveManager;

        [Header("Mappings")]
        [Tooltip("Per-task targets for Assigned/Completed states.")]
        [SerializeField] private List<ObjectiveTarget> targets = new();

        [Tooltip("If no active task, point here (optional). Leave null to hide arrow.")]
        [SerializeField] private Transform fallbackTarget;

        [Header("Refresh")]
        [Tooltip("Also poll periodically to catch state flips that don't raise text events.")]
        [SerializeField] private bool enablePolling = true;
        [SerializeField] private float pollInterval = 0.25f;

        private float _nextPoll;
        private readonly List<Transform> _scratch = new(1);

        private void Awake()
        {
            if (!compass) compass = FindAnyObjectByType<CompassArrow>(FindObjectsInactive.Include);
            if (!objectiveManager) objectiveManager = FindAnyObjectByType<ObjectiveManager>(FindObjectsInactive.Include);
        }

        private void OnEnable()
        {
            if (objectiveManager != null)
                objectiveManager.OnObjectiveTextChanged += OnObjectiveTextChanged;
            RefreshCompassTarget();
        }

        private void OnDisable()
        {
            if (objectiveManager != null)
                objectiveManager.OnObjectiveTextChanged -= OnObjectiveTextChanged;
        }

        private void Update()
        {
            if (!enablePolling) return;
            if (Time.unscaledTime >= _nextPoll)
            {
                _nextPoll = Time.unscaledTime + pollInterval;
                RefreshCompassTarget();
            }
        }

        private void OnObjectiveTextChanged(string _)
        {
            // Text changed implies state flip; recompute.
            RefreshCompassTarget();
        }

        /// <summary>Builds a 0..1-sized list for CompassArrow based on current objective state.</summary>
        private void RefreshCompassTarget()
        {
            if (compass == null || objectiveManager == null) return;

            _scratch.Clear();

            // Prefer the first mapping whose state matches.
            for (int i = 0; i < targets.Count; i++)
            {
                var t = targets[i];
                if (!string.IsNullOrEmpty(t.taskID))
                {
                    if (objectiveManager.IsAssigned(t.taskID) && t.assignedTarget != null)
                    {
                        _scratch.Add(t.assignedTarget);
                        break;
                    }
                    if (objectiveManager.IsCompleted(t.taskID) && t.completedTarget != null)
                    {
                        _scratch.Add(t.completedTarget);
                        break;
                    }
                }
            }

            // Fallback when nothing is active
            if (_scratch.Count == 0 && fallbackTarget != null)
                _scratch.Add(fallbackTarget);

            // Apply as a NEW list so CompassArrow sees the change immediately.
            // With a single item, its private index is effectively 0. Zero drama.
            compass.objectives = _scratch.Count > 0
                ? new List<Transform>(_scratch)
                : new List<Transform>(); // empty hides behavior via early return in CompassArrow.Update
        }

        // Optional: call from other systems if you know timing (e.g., after scene loads)
        public void ForceRefresh() => RefreshCompassTarget();
    }
}
