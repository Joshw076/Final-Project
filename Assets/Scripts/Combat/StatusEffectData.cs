using UnityEngine;

namespace Game.Combat
{
    [CreateAssetMenu(menuName = "Combat/Status Effect Data")]
    public class StatusEffectData : ScriptableObject
    {
        public StatusEffectType effectType;
        public StatusEffect effectPrefab;
    }

    public enum StatusEffectType
    {
        None,
        Burning,
        Poisoned,
        Stunned,
        Frozen,
        Taunted // ✅ New
    }
}
