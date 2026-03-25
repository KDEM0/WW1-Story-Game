using Unity.Cinemachine;
using UnityEngine;

namespace Prototype
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }


        public PlayerRouter PlayerControl;
        public CinemachinePanTilt LookControl;

        public GameManager()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this) Destroy(this);
        }

    }
}