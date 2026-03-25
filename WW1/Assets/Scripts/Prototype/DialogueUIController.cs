using Prototype.Data;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Prototype
{
    public class DialogueUIController : MonoBehaviour
    {
        [Header("Wiring")]
        [SerializeField] private GameObject root;
        [SerializeField] private TextMeshProUGUI speakerText;
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private Transform choicesRoot;
        [SerializeField] private Button choiceButtonPrefab;

        private DialogueAsset _asset;
        private int _index;
        private ObjectiveManager _objective;
        private string _taskID;
        private PlayerInteractor _interactor;

        private readonly List<Button> _spawned = new();

        private void Awake()
        {
            if (!root) root = gameObject;
            root.SetActive(false);
        }

        public void Open(DialogueAsset asset, ObjectiveManager objective, string taskID, PlayerInteractor interactor)
        {
            _asset = asset;
            _objective = objective;
            _interactor = interactor;
            _taskID = taskID;
            _index = _asset ? asset.startNode : 0;

            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;

            root.SetActive(true);
            _interactor?.SetBusy(true);
            RenderNode();
        }

        private void Close()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            ClearChoices();
            root.SetActive(false);
            _interactor?.SetBusy(false);
            _asset = null;
        }

        private void RenderNode()
        {
            if (_asset == null || _asset.nodes == null || _index < 0 || _index >= _asset.nodes.Length)
            {
                Close();
                return;
            }

            var node = _asset.nodes[_index];
            if (speakerText) speakerText.text = node.speaker;
            if (bodyText) bodyText.text = node.line;

            ClearChoices();

            if (node.choices != null)
            {
                foreach (var choice in node.choices)
                {
                    var btn = Instantiate(choiceButtonPrefab, choicesRoot);
                    _spawned.Add(btn);
                    var txt = btn.GetComponentInChildren<TextMeshProUGUI>();
                    if (txt) txt.text = choice.text;

                    btn.onClick.AddListener(() =>
                    {
                        HandleChoice(choice);
                    });
                }
            }
        }

        private void ClearChoices()
        {
            foreach (var b in _spawned) if (b) Destroy(b.gameObject);
            {
                _spawned.Clear();
            }
        }

        private void HandleChoice(DialogueChoice c)
        {
            // Side-effects first (oh my~)
            switch (c.onSelect)
            {
                case DialogueChoiceEvent.AssignObjective:
                    _objective?.AssignObjective(_taskID, string.IsNullOrWhiteSpace(c.payload) ? "Repair the engine" : c.payload);
                    break;
                case DialogueChoiceEvent.CompleteObjective:
                    _objective?.MarkCompleted(_taskID);
                    break;
                case DialogueChoiceEvent.TurnInObjective:
                    _objective?.TurnInObjective(_taskID);
                    break;
            }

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
    }
}