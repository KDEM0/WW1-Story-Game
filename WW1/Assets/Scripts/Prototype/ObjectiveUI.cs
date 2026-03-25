using UnityEngine;
using UnityEngine.UI;

namespace Prototype
{
    public class ObjectiveUI : MonoBehaviour
    {
        [SerializeField] private ObjectiveManager objectiveManager;
        [SerializeField] private Text objectiveText;

        private void Awake()
        {
            if (!objectiveManager) objectiveManager = FindFirstObjectByType<ObjectiveManager>();
        }

        private void OnEnable()
        {
            if (objectiveManager != null) objectiveManager.OnObjectiveTextChanged += HandleChange;
        }
        private void OnDisable()
        {
            if (objectiveManager != null) objectiveManager.OnObjectiveTextChanged -= HandleChange;
        }

        private void HandleChange(string t)
        {
            if (objectiveText) objectiveText.text = t;
        }
    }
}