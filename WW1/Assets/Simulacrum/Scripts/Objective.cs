using Simulacrum.Scripts.Registries;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Simulacrum.Scripts
{
    public enum ObjectiveState
    {
        Inactive,
        Assigned,
        Completed,
        TurnedIn
    }

    [Serializable]
    public struct Payload
    {
        public ObjectiveState state;
        [TextArea] public string text;
        public LocationKey locationKey;
    }

    [Serializable]
    public class Objective
    {
        [SerializeField] private string id;
        [SerializeField] private string description;
        [SerializeField] private Payload[] statePayloads;

        private Dictionary<ObjectiveState, Payload> _map = new();

        public ObjectiveState State { get; private set; } = ObjectiveState.Inactive;

        public string ID => id;
        public string Description => description;
        public bool IsActive => State is ObjectiveState.Assigned or ObjectiveState.Completed;

        public string Text
        {
            get
            {
                if (_map.TryGetValue(State, out var p) && !string.IsNullOrEmpty(p.text))
                    return p.text;
                return !string.IsNullOrEmpty(description) ? description : string.Empty;
            }
        }

        public LocationKey Location
        {
            get
            {
                if (_map.TryGetValue(State, out var p))
                    return p.locationKey;
                return default;
            }
        }

        public void BuildDictionary()
        {
            _map.Clear();

            if (statePayloads == null) return;

            foreach (var p in statePayloads)
                // overwrite duplicates instead of throwing
                _map[p.state] = p;
        }

        public void ChangeState(ObjectiveState newState)
        {
            State = newState;
        }
    }
}