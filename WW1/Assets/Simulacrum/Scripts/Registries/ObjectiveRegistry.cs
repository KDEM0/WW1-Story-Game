using System.Collections.Generic;
using UnityEngine;

namespace Simulacrum.Scripts.Registries
{
    public class ObjectiveRegistry : MonoBehaviour, IRegistry
    {
        [SerializeField] private Objective[] objectives;

        public RegistryStatus Status { get; private set; }

        public void Startup()
        {
            Debug.Log("Registering objectives...");
            Status = RegistryStatus.Registering;
            Status = RegistryStatus.Registered;
        }

        public void InitializeObjectivesInto(Dictionary<string, Objective> dst)
        {
            if (objectives == null) return;

            foreach (var obj in objectives)
            {
                if (obj == null) continue;

                obj.BuildDictionary();

                if (string.IsNullOrEmpty(obj.ID))
                {
                    Debug.LogWarning("Objective in store has empty ID.");
                    continue;
                }

                if (dst.ContainsKey(obj.ID))
                {
                    Debug.LogWarning(
                        $"Duplicate objective ID '{obj.ID}' found. Keeping the first, ignoring later one.");
                    continue;
                }

                dst.Add(obj.ID, obj);
            }

            foreach (var obj in dst.Values)
                if (obj.State == default)
                    obj.ChangeState(ObjectiveState.Inactive);
        }
    }
}