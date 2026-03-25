using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Simulacrum.Scripts.Registries
{
    [DefaultExecutionOrder(-64)]
    public class Registries : MonoBehaviour
    {
        private List<IRegistry> _startSequence;

        public static LocationRegistry Location { get; private set; }
        public static DialogueRegistry Dialogue { get; private set; }
        public static ObjectiveRegistry Objective { get; private set; }
        public static StoryRegistry Story { get; private set; }

        private void Awake()
        {
            //TODO(Remco): Add error handling
            Location = GetComponentInChildren<LocationRegistry>();
            Dialogue = GetComponentInChildren<DialogueRegistry>();
            Objective = GetComponentInChildren<ObjectiveRegistry>();
            Story = GetComponentInChildren<StoryRegistry>();

            _startSequence = new List<IRegistry> { Location, Dialogue, Objective };

            StartCoroutine(StartupRegistries());
        }

        private IEnumerator StartupRegistries()
        {
            foreach (IRegistry registry in _startSequence) registry.Startup();

            yield return null;

            int numModules = _startSequence.Count;
            var numReady = 0;

            while (numReady < numModules)
            {
                int lastReady = numReady;
                numReady = 0;

                foreach (IRegistry registry in _startSequence)
                    if (registry.Status == RegistryStatus.Registered)
                        numReady++;

                if (numReady > lastReady) Debug.Log($"Progress: {numReady}/{numModules}");
                yield return null;
            }

            Debug.Log("All registries ready!");
        }
    }
}