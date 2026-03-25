using System;
using System.Collections.Generic;
using UnityEngine;

namespace Simulacrum.Scripts.Managers
{
    public readonly struct ObjectiveChange
    {
        public readonly string Id;
        public readonly ObjectiveState From;
        public readonly ObjectiveState To;

        public ObjectiveChange(string id, ObjectiveState from, ObjectiveState to)
        {
            Id = id;
            From = from;
            To = to;
        }
    }

    public class ObjectiveManager : MonoBehaviour, IGameManager
    {
        [Header("Debug / Current")]
        [SerializeField]
        private string currentObjectiveID;

        private readonly Dictionary<string, Objective> _objectives = new();

        private string _activeID;

        public Objective CurrentObjective =>
            string.IsNullOrEmpty(_activeID) ? null : _objectives.GetValueOrDefault(_activeID);

        public bool HasActiveObjective => CurrentObjective is { IsActive: true };

        public ManagerStatus Status { get; private set; }

        public void Startup()
        {
            Debug.Log("Objective manager starting...");
            Status = ManagerStatus.Initializing;

            Registries.Registries.Objective.InitializeObjectivesInto(_objectives);

            if (!string.IsNullOrEmpty(currentObjectiveID) && _objectives.ContainsKey(currentObjectiveID))
                _activeID = currentObjectiveID;
            else
                currentObjectiveID = null;

            Status = ManagerStatus.Started;
            ObjectiveTextChanged?.Invoke(BuildDisplay());
        }

        public event Action<string> ObjectiveTextChanged;
        public event Action<ObjectiveChange> ObjectiveStateChanged;

        public void AssignObjective(string id)
        {
            TrySetState(id, ObjectiveState.Assigned, true);
        }

        public void MarkCompleted(string id)
        {
            TrySetState(id, ObjectiveState.Completed, true);
        }

        public void TurnInObjective(string id)
        {
            if (!TrySetState(id, ObjectiveState.TurnedIn, false)) return;

            id = id.Trim();
            if (_activeID == id)
            {
                _activeID = null;
                currentObjectiveID = null;
                ObjectiveTextChanged?.Invoke(BuildDisplay());
            }
        }

        private string BuildDisplay()
        {
            return !HasActiveObjective ? string.Empty : $"Taak: {CurrentObjective.Text}";
        }

        public bool IsAssigned(string taskId)
        {
            return HasActiveObjective && CurrentObjective.ID == taskId &&
                   CurrentObjective.State == ObjectiveState.Assigned;
        }

        public bool IsCompleted(string taskId)
        {
            return HasActiveObjective && CurrentObjective.ID == taskId &&
                   CurrentObjective.State == ObjectiveState.Completed;
        }

        private bool TrySetState(string id, ObjectiveState to, bool makeActive)
        {
            if (string.IsNullOrWhiteSpace(id)) return false;

            id = id.Trim();

            if (!_objectives.TryGetValue(id, out var obj))
            {
                Debug.LogWarning($"Taak: Unknown id '{id}'.");
                return false;
            }

            if (makeActive)
            {
                _activeID = id;
                currentObjectiveID = id;
            }

            var from = obj.State;
            if (from == to) return true;

            obj.ChangeState(to);

            ObjectiveStateChanged?.Invoke(new ObjectiveChange(id, from, to));
            ObjectiveTextChanged?.Invoke(BuildDisplay());
            return true;
        }
    }
}