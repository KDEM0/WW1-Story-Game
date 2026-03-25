using System;
using UnityEngine;

namespace Prototype.Data
{
    [CreateAssetMenu(fileName = "Dialogue", menuName = "Dialogue/Dialogue Asset", order = 0)]
    public class DialogueAsset : ScriptableObject
    {
        public int startNode;
        public DialogueNode[] nodes;
    }

    [Serializable]
    public class DialogueNode
    {
        public string speaker;
        [TextArea(2, 5)] public string line;
        public DialogueChoice[] choices;
    }

    public enum DialogueChoiceEvent
    {
        None,
        AssignObjective,
        CompleteObjective,
        TurnInObjective,
        Close,
        StartMinigame
    }

    [Serializable]
    public class DialogueChoice
    {
        public string text;
        public int nextNode = -1;
        public DialogueChoiceEvent onSelect = DialogueChoiceEvent.None;
        public string payload;
    }
}