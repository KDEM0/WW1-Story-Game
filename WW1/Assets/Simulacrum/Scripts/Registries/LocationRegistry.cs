using System;
using System.Collections.Generic;
using UnityEngine;

namespace Simulacrum.Scripts.Registries
{
    public enum LocationKey
    {
        Haig,
        Nivelle,
        Joffre,
        Foch,
        Pershing,
        Fairleigh,
        Wrenchley,
        Coltman,
        William,
        TutMini,
        TutExit
    }

    [Serializable]
    public struct Entry
    {
        public LocationKey key;
        public Transform transform;
    }

    public class LocationRegistry : MonoBehaviour, IRegistry
    {
        [SerializeField] private List<Entry> entries = new();
        private Dictionary<LocationKey, Transform> _map;

        private void Awake()
        {
            _map = new Dictionary<LocationKey, Transform>();
            foreach (Entry entry in entries) _map[entry.key] = entry.transform;
        }

        public RegistryStatus Status { get; private set; }

        public void Startup()
        {
            Debug.Log("Registering locations...");
            Status = RegistryStatus.Registering;
            Status = RegistryStatus.Registered;
        }

        public bool TryGet(LocationKey key, out Transform t)
        {
            return _map.TryGetValue(key, out t);
        }
    }
}