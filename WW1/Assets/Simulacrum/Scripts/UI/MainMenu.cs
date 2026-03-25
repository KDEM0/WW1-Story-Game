using Simulacrum.Scripts.Managers;
using UnityEngine;

namespace Simulacrum.Scripts.UI
{
    public class MainMenu : MonoBehaviour
    {
        public void StartGame()
        {
            GameManager.Instance.LoadScene("Undefined");
        }
    }
}
