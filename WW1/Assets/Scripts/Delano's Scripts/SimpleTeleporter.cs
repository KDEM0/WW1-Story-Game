using Simulacrum.Scripts.Managers;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    public Transform destination;
    public string playerTag = "Player";
    public string objectiveID = "tutorial_leave";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            var controller = other.GetComponent<CharacterController>();
            if (controller != null)
                controller.enabled = false;

            other.transform.position = destination.position;

            if (controller != null)
                controller.enabled = true;

            if (string.IsNullOrWhiteSpace(objectiveID)) return;
            Managers.Objective.TurnInObjective(objectiveID);
        }
    }
}