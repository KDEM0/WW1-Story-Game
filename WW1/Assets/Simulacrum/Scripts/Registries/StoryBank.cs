using System;
using System.Collections.Generic;
using UnityEngine;

namespace Simulacrum.Scripts.Registries
{
    public enum StoryID
    {
        Beginning1914 = 0,
        Disguise1915 = 1,
        InjuryAndHope = 2,
        SchlieffenPlan = 3,
        TrenchDigging = 4,
        DefensePlanCuriosity = 5,
        Mobilization = 6,
        SleepTrenches = 7,
        GratitudeUniform = 8,
        CountdownAllies = 9,
        MilitarismFrance = 10,
        FakeIdentity = 11,
        FallingApart = 12,
        None = 13
    }

    [Serializable]
    public class StoryEntry
    {
        public StoryID id;
        public string keyword;
        [TextArea] public string text;
    }

    [CreateAssetMenu(fileName = "StoryBank", menuName = "Registry/Story", order = 0)]
    public class StoryBank : ScriptableObject
    {
        public List<StoryEntry> entries;
    }
}