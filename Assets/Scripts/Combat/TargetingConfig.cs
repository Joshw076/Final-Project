using UnityEngine;

namespace Game.Combat
{
    [CreateAssetMenu(menuName = "Combat/Targeting Config")]
    public class TargetingConfig : ScriptableObject
    {
        public TargetAlignment targetAlignment = TargetAlignment.Enemy;
        public UnitType priorityType = UnitType.None;
        public UnitTribe priorityTribe = UnitTribe.None;
        public bool smartTargeting = true;
    }

    public enum TargetAlignment
    {
        Enemy,
        Friendly
    }
}
