using Simulacrum.Scripts.Managers;
using UnityEngine;

namespace Simulacrum.Scripts.Misc
{
    public class SceneSwitchZone : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            GameManager.Instance.LoadMainMenu();
        }
    }
}