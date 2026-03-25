using UnityEngine;
using UnityEngine.Serialization;

namespace Minigame_Synthesis
{
    public enum SlotKind { Screw, Bullet }
    
    [CreateAssetMenu(menuName = "Minigame/Placeable Definition")]
    public class PlaceableDef : ScriptableObject
    {
        public SlotKind kind;
        public Sprite icon;
        public RectTransform ghostPrefab;
    }
}