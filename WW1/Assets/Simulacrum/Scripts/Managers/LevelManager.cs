using System.Collections.Generic;
using Simulacrum.Scripts.Core;
using UnityEngine;

namespace Simulacrum.Scripts.Managers
{
    public class LevelManager : MonoBehaviour, IGameManager
    {
        [SerializeField] private MainQuest mainQuest;
        private readonly HashSet<object> _playerLocks = new();

        public PlayerController Player { get; private set; }

        public MainQuest MainQuest => mainQuest;

        public bool IsPlayerLocked => _playerLocks.Count > 0;

        public ManagerStatus Status { get; private set; }

        public void Startup()
        {
            Debug.Log("Level manager starting...");
            Status = ManagerStatus.Initializing;
            if (!mainQuest) Debug.LogError("LevelManager: Main quest not found.");
            var go = GameObject.FindGameObjectWithTag("Player");
            Player = go ? go.GetComponent<PlayerController>() : null;
            if (!Player) Debug.LogError("LevelManager: Player not found / missing PlayerController.");
            Status = ManagerStatus.Started;
            ShowCursor();
        }

        public void LockPlayer(object token)
        {
            if (!_playerLocks.Add(token)) return;

            Player?.LockControl(token);
            ShowCursor();
            Managers.Canvas.ShowHUD(!IsPlayerLocked);
        }

        public void UnlockPlayer(object token)
        {
            if (!_playerLocks.Remove(token)) return;

            Player?.UnlockControl(token);
            ShowCursor();
            Managers.Canvas.ShowHUD(!IsPlayerLocked);
        }

        private void ShowCursor()
        {
            bool locked = IsPlayerLocked;
            Cursor.visible = locked;
            Cursor.lockState = locked ? CursorLockMode.Confined : CursorLockMode.Locked;
        }
    }
}