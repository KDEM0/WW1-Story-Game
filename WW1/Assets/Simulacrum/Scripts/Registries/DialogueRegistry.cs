using System;
using System.Collections.Generic;
using Prototype.Data;
using Simulacrum.Scripts.Interactables;
using UnityEngine;

namespace Simulacrum.Scripts.Registries
{
    [Serializable]
    public struct DialogueBundle
    {
        public string dialogueID;

        public DialogueAsset idleDialogue;

        public DialogueAsset firstDialogue;
        public DialogueAsset duringDialogue;
        public DialogueAsset afterDialogue;
    }

    public class DialogueRegistry : MonoBehaviour, IRegistry
    {
        [SerializeField] private DialogueBundle[] dialogues;
        private readonly Dictionary<string, DialogueBundle> _bundleMap = new();

        private readonly Dictionary<string, DialogueState> _stateMap = new();

        public RegistryStatus Status { get; private set; }

        public void Startup()
        {
            Debug.Log("Registering dialogue...");
            Status = RegistryStatus.Registering;
            MapData();
            Status = RegistryStatus.Registered;
        }

        public bool TryGetDialogue(string dialogueID, out DialogueAsset dialogue)
        {
            if (_bundleMap.TryGetValue(dialogueID, out DialogueBundle bundle))
                if (_stateMap.TryGetValue(dialogueID, out DialogueState state))
                    switch (state)
                    {
                        case DialogueState.First:
                            dialogue = bundle.firstDialogue;
                            return true;
                        case DialogueState.During:
                            dialogue = bundle.duringDialogue;
                            return true;
                        case DialogueState.After:
                            dialogue = bundle.afterDialogue;
                            return true;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }

            dialogue = null;
            return false;
        }

        public void MapData()
        {
            foreach (DialogueBundle bundle in dialogues)
            {
                _bundleMap.Add(bundle.dialogueID, bundle);
                _stateMap.Add(bundle.dialogueID, DialogueState.First);
            }
        }

        public void ChangeState(string dialogueID, DialogueState newState)
        {
            _stateMap[dialogueID] = newState;
        }

        public bool TryResolveDialogue(string dialogueID, bool hasActiveObjective, out DialogueAsset dialogue)
        {
            dialogue = null;

            if (string.IsNullOrWhiteSpace(dialogueID)) return false;

            string id = dialogueID.Trim();

            if (!_bundleMap.TryGetValue(id, out DialogueBundle bundle)) return false;

            if (!hasActiveObjective)
            {
                dialogue = bundle.idleDialogue;
                return dialogue;
            }

            DialogueState state = _stateMap.GetValueOrDefault(id, DialogueState.First);

            dialogue = state switch
            {
                DialogueState.First => bundle.firstDialogue,
                DialogueState.During => bundle.duringDialogue,
                DialogueState.After => bundle.afterDialogue,
                _ => bundle.firstDialogue
            };

            dialogue ??= bundle.firstDialogue
                         ?? bundle.duringDialogue
                         ?? bundle.afterDialogue
                         ?? bundle.idleDialogue;

            return dialogue;
        }
    }
}