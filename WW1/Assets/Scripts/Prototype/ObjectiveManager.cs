using System;
using UnityEngine;

public enum ObjectiveState { None, Assigned, Completed }

public class ObjectiveManager : MonoBehaviour
{
    public event Action<string> OnObjectiveTextChanged;

    private string _currentTaskID = null;
    private ObjectiveState _state = ObjectiveState.None;
    private string _text = "";

    [SerializeField]
    private Canvas canvas;

    private void Awake()
    {
        canvas.enabled = true;
    }
    public void AssignObjective(string taskID, string text)
    {
        _currentTaskID = taskID;
        _state = ObjectiveState.Assigned;
        _text = string.IsNullOrWhiteSpace(text) ? "Reach the target" : text;
        OnObjectiveTextChanged?.Invoke(BuildDisplay());
    }

    public void MarkCompleted(string taskID)
    {
        if (_currentTaskID != taskID) return;
        _state = ObjectiveState.Completed;
        _text = "Ga naar de volgende persoon.";
        OnObjectiveTextChanged?.Invoke(BuildDisplay());
    }

    public void TurnInObjective(string taskID)
    {
        if (_currentTaskID != taskID) return;
        _currentTaskID = null;
        _state = ObjectiveState.None;
        _text = "";
        OnObjectiveTextChanged?.Invoke("");
    }

    private string BuildDisplay()
    {
        return _state switch
        {
            ObjectiveState.Assigned => $"Objective: {_text}",
            ObjectiveState.Completed => $"Objective: {_text}",
            _ => ""
        };
    }

    public bool IsAssigned(string taskId) => _currentTaskID == taskId && _state == ObjectiveState.Assigned;
    public bool IsCompleted(string taskId) => _currentTaskID == taskId && _state == ObjectiveState.Completed;
    public bool HasActiveObjective => _state != ObjectiveState.None;
}