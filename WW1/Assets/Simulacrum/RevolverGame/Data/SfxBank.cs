using UnityEngine;

namespace Minigame_Synthesis
{
    [CreateAssetMenu(menuName = "Minigame/SFX Bank")]
    public class SfxBank : ScriptableObject
    {
        public SfxEntry[] entries;
    }
}