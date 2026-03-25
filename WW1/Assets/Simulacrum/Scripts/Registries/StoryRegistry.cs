using System.Linq;
using UnityEngine;

namespace Simulacrum.Scripts.Registries
{
    public class StoryRegistry : MonoBehaviour, IRegistry
    {
        [SerializeField] private StoryBank story;

        public RegistryStatus Status { get; private set; }

        public void Startup()
        {
            Debug.Log("Registering stories...");
            Status = RegistryStatus.Registering;
            Status = RegistryStatus.Registered;
        }

        public bool TryGetStory(StoryID id, out StoryEntry entry)
        {
            foreach (StoryEntry e in story.entries.Where(e => e.id == id))
            {
                entry = e;
                return true;
            }

            entry = null;
            return false;
        }
    }
}