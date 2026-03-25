using Simulacrum.Scripts.Managers;
using UnityEngine;

namespace Simulacrum.Scripts.Core
{
    public class Bootloader : MonoBehaviour
    {
        private void Start()
        {
            GameManager.Instance.LoadMainMenu();
        }
    }
}