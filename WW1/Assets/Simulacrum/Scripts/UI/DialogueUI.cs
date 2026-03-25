using System;
using System.Collections.Generic;
using Prototype.Data;
using Simulacrum.Scripts.Interactables;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Simulacrum.Scripts.UI
{
    public class DialogueUI : MonoBehaviour
    {
        [Header("Wiring")] [SerializeField] private CanvasGroup root;

        [SerializeField] private TextMeshProUGUI speakerText;
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private Transform choicesRoot;
        [SerializeField] private Button choiceButtonPrefab;

        private readonly List<Button> _spawned = new();

        private DialogueAsset _asset;
        private string _dialogueID;
        private int _index;
        private bool _isOpen;

        private MinigameRunner _minigameRunner;
        private string _taskID;

        public Action Completed;

        private void Awake()
        {
            _minigameRunner = Managers.Managers.Canvas.MinigameRunner;
            if (!root) root = GetComponent<CanvasGroup>();
            Show(false);
        }

        public void Open(DialogueAsset asset, string dialogueID)
        {
            _asset = asset;
            _dialogueID = dialogueID;
            _index = _asset ? asset.startNode : 0;
            _isOpen = true;
            Show(true);
            RenderNode();
        }

        public void Close(bool invokeCompleted = true)
        {
            if (!_isOpen) return;

            _isOpen = false;
            ClearChoices();
            Show(false);
            _asset = null;
            _dialogueID = null;

            if (invokeCompleted) Completed?.Invoke();
        }

        private void RenderNode()
        {
            if (_asset == null || _asset.nodes == null || _index < 0 || _index >= _asset.nodes.Length)
            {
                Close();
                return;
            }

            DialogueNode node = _asset.nodes[_index];

            if (speakerText) speakerText.text = node.speaker;
            if (bodyText) bodyText.text = node.line;

            ClearChoices();

            if (node.choices != null)
                foreach (DialogueChoice choice in node.choices)
                {
                    DialogueChoice localChoice = choice;
                    Button btn = Instantiate(choiceButtonPrefab, choicesRoot);
                    _spawned.Add(btn);

                    var txt = btn.GetComponentInChildren<TextMeshProUGUI>(true);
                    if (txt) txt.text = localChoice.text;

                    btn.onClick.AddListener(() => { HandleChoice(localChoice); });
                }
        }

        private void ClearChoices()
        {
            foreach (Button b in _spawned)
                if (b)
                    Destroy(b.gameObject);
            {
                _spawned.Clear();
            }
        }

        private void HandleChoice(DialogueChoice c)
        {
            switch (c.onSelect)
            {
                case DialogueChoiceEvent.AssignObjective:
                    Managers.Managers.Objective.AssignObjective(c.payload);
                    Registries.Registries.Dialogue.ChangeState(_dialogueID, DialogueState.During);
                    break;
                case DialogueChoiceEvent.CompleteObjective:
                    Managers.Managers.Objective.MarkCompleted(c.payload);
                    Registries.Registries.Dialogue.ChangeState(_dialogueID, DialogueState.After);
                    break;
                case DialogueChoiceEvent.TurnInObjective:
                    Managers.Managers.Objective.TurnInObjective(c.payload);
                    break;
            }

            if (c.onSelect == DialogueChoiceEvent.StartMinigame)
                _minigameRunner.Play(c.payload, success =>
                {
                    if (success)
                    {
                        Managers.Managers.Objective.TurnInObjective(c.payload);
                        Close();
                    }
                });

            if (c.onSelect == DialogueChoiceEvent.Close || c.nextNode < 0)
            {
                Close();
            }
            else
            {
                _index = c.nextNode;
                RenderNode();
            }
        }

        public void Show(bool show)
        {
            if (!root) return;

            root.alpha = show ? 1f : 0f;
            root.interactable = show;
            root.blocksRaycasts = show;
        }
    }
}