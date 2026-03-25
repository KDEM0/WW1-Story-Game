using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class WireManager : MonoBehaviour
{
    public List<Wires> leftWires;
    public List<Transform> rightSockets;

    public Action Completed;

    private int connectedCount;

    private void Start()
    {
        RandomizeWires();
    }

    private void RandomizeWires()
    {
        var shuffledSockets = new List<Transform>(rightSockets);

        for (var i = 0; i < shuffledSockets.Count; i++)
        {
            Transform temp = shuffledSockets[i];
            int randomIndex = Random.Range(i, shuffledSockets.Count);
            shuffledSockets[i] = shuffledSockets[randomIndex];
            shuffledSockets[randomIndex] = temp;
        }

        for (var i = 0; i < leftWires.Count; i++) leftWires[i].correctTarget = (RectTransform)shuffledSockets[i];
    }

    public void WireConnected()
    {
        connectedCount++;

        if (connectedCount >= leftWires.Count) TaskCompleted();
    }

    private void TaskCompleted()
    {
        Completed?.Invoke();
    }
}