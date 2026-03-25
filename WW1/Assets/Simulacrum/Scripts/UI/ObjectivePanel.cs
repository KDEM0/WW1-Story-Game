using Simulacrum.Scripts.Managers;
using TMPro;
using UnityEngine;

public class ObjectivePanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textComponent;

    private void OnEnable()
    {
        Managers.Objective.ObjectiveTextChanged += OnObjectiveTextChanged;
    }

    private void OnDisable()
    {
        Managers.Objective.ObjectiveTextChanged -= OnObjectiveTextChanged;
    }

    private void OnObjectiveTextChanged(string text)
    {
        textComponent.SetText(text);
    }
}