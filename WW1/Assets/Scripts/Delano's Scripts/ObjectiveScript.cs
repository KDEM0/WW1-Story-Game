using System.Collections.Generic;
using UnityEngine;

public class CompassArrow : MonoBehaviour
{
    [Header("Compass UI Elements")]
    public RectTransform compassArrow; // The arrow UI element (child of compass)
    public Transform playerTransform; // Reference to the player's transform
    public Transform cameraTransform; // Reference to the camera's transform (for camera-relative rotation)
    public List<Transform> objectives = new List<Transform>(); // List of objective transforms (GameObjects)
    private int currentObjectiveIndex = 0; // Index of the current objective to point to

    [Header("Rotation Settings")]
    public float rotationSpeed = 5f; // Speed of smooth rotation (higher = faster)
    private Quaternion targetRotation; // The target rotation for the arrow

    void Start()
    {
        // Initialize target rotation to current arrow rotation
        targetRotation = compassArrow.rotation;
    }

    void Update()
    {
        if (objectives.Count == 0 || playerTransform == null || cameraTransform == null) return;

        // Clean up destroyed objectives
        objectives.RemoveAll(obj => obj == null);

        if (objectives.Count == 0) return; // No valid objectives left

        // Ensure current index is valid
        if (currentObjectiveIndex >= objectives.Count)
        {
            currentObjectiveIndex = 0;
        }

        // Get the current objective
        Transform currentObjective = objectives[currentObjectiveIndex];

        // Calculate the direction from player to objective in the horizontal plane
        Vector3 direction = currentObjective.position - playerTransform.position;
        direction.y = 0; // Ignore vertical component for compass (horizontal only)

        // Calculate the angle relative to world north (assuming Z+ is north in Unity)
        float angle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

        // Adjust for camera rotation to make the arrow camera-relative
        angle -= cameraTransform.eulerAngles.y;

        // Set the target rotation
        targetRotation = Quaternion.Euler(0, 0, -angle);

        // Smoothly rotate the arrow towards the target
        compassArrow.rotation = Quaternion.Slerp(compassArrow.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    // Method to switch to the next objective (call this from UI button or input)
    public void NextObjective()
    {
        if (objectives.Count == 0) return;
        currentObjectiveIndex = (currentObjectiveIndex + 1) % objectives.Count;
    }

    // Method to switch to the previous objective
    public void PreviousObjective()
    {
        if (objectives.Count == 0) return;
        currentObjectiveIndex = (currentObjectiveIndex - 1 + objectives.Count) % objectives.Count;
    }

    // Optional: Method to add an objective dynamically
    public void AddObjective(Transform newObjective)
    {
        if (newObjective != null && !objectives.Contains(newObjective))
        {
            objectives.Add(newObjective);
        }
    }

    // Optional: Method to remove an objective dynamically
    public void RemoveObjective(Transform objectiveToRemove)
    {
        objectives.Remove(objectiveToRemove);
        if (currentObjectiveIndex >= objectives.Count && objectives.Count > 0)
        {
            currentObjectiveIndex = 0;
        }
    }
}
