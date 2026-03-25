using System;
using UnityEngine;

namespace Minigame_Synthesis
{
    [Serializable]
    public class SfxEntry
    {
        public SfxID id;
        public AudioClip[] clips;
        
        [Range(0.0f, 1.0f)] public float volume = 1.0f;
        [Range(0.0f, 2.0f)] public float pitch = 1.0f;
        [Range(0.0f, 0.5f)] public float pitchJitter = 0.05f;

    }
}