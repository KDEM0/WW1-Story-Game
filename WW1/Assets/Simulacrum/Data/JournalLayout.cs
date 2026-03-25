using System;
using System.Collections.Generic;
using Simulacrum.Scripts.Registries;
using UnityEngine;

namespace Simulacrum.Data
{
    [Serializable]
    public struct JournalSpread
    {
        public StoryID left;
        public StoryID right;
    }

    [CreateAssetMenu(menuName = "Simulacrum/Journal Layout")]
    public class JournalLayout : ScriptableObject
    {
        public List<JournalSpread> spreads = new();
    }
}