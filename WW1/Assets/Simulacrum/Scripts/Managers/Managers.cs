using System.Collections;
using System.Collections.Generic;
using Simulacrum.Scripts.UI;
using UnityEngine;

namespace Simulacrum.Scripts.Managers
{
    [RequireComponent(typeof(ObjectiveManager))]
    [RequireComponent(typeof(InteractionManager))]
    [RequireComponent(typeof(LevelManager))]
    [DefaultExecutionOrder(-32)]
    public class Managers : MonoBehaviour
    {
        private List<IGameManager> _startSequence;
        public static ObjectiveManager Objective { get; private set; }
        public static InteractionManager Interaction { get; private set; }
        public static LevelManager Level { get; private set; }
        public static CanvasManager Canvas { get; private set; }

        private void Awake()
        {
            Objective = GetComponent<ObjectiveManager>();
            Interaction = GetComponent<InteractionManager>();
            Level = GetComponent<LevelManager>();
            Canvas = GetComponent<CanvasManager>();

            _startSequence = new List<IGameManager> { Objective, Interaction, Level, Canvas };

            StartCoroutine(StartupManagers());
        }

        private IEnumerator StartupManagers()
        {
            foreach (IGameManager manager in _startSequence) manager.Startup();

            yield return null;

            int numModules = _startSequence.Count;
            var numReady = 0;

            while (numReady < numModules)
            {
                int lastReady = numReady;
                numReady = 0;

                foreach (IGameManager manager in _startSequence)
                    if (manager.Status == ManagerStatus.Started)
                        numReady++;

                if (numReady > lastReady) Debug.Log($"Progress: {numReady}/{numModules}");
                yield return null;
            }

            Debug.Log("All managers started up");
        }
    }
}