using Simulacrum.Scripts.Registries;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Simulacrum.Scripts.Journal
{
    public class UnlockHelper : MonoBehaviour
    {
        [SerializeField] private InputActionReference input;

        private readonly StoryID[] _stories =
        {
            StoryID.Beginning1914,
            StoryID.Disguise1915,
            StoryID.InjuryAndHope,
            StoryID.SchlieffenPlan,
            StoryID.TrenchDigging,
            StoryID.DefensePlanCuriosity,
            StoryID.Mobilization,
            StoryID.SleepTrenches
        };

        private JournalStory _journal;

        private int _unlockIndex;

        private void Awake()
        {
            _journal = GetComponent<JournalStory>();
        }
    }
}