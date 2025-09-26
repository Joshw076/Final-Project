using UnityEngine;

namespace Game.Combat
{
    [CreateAssetMenu(fileName = "UnitData", menuName = "Game/Unit Data")]
    public class UnitData : ScriptableObject
    {
        [Header("Basic Info")]
        public string unitId;         // Unique string ID
        public string unitName;
        public Sprite unitIcon;
        public GameObject unitPrefab;
        public bool isSpell;
        public UnitType unitType;
        public UnitTribe unitTribe;

        [Header("Core Stats (Card Play)")]
        public int cost = 1;              // ✅ Card play cost (what BenchManager checks)
        public float maxHealth = 100f;
        public float damage = 10f;
        public float attackRange = 1.5f;
        public float attackCooldown = 1f;
        public float moveSpeed = 3f;
        public GameObject attackEffect;
        public float splashRadius = 0f;

        [Header("Ultimate Ability Stats")]
        public float ultimateCost = 100f;         // ✅ Charge required to cast ultimate
        public float ultimateChargeRate = 5f;     // ✅ Charge gained per second
        public GameObject projectilePrefab;

        [Header("Combat Attributes")]
        public AttackType attackType = AttackType.Melee;
        public TargetPriority targetPriority = TargetPriority.Nearest;

        [Header("Status Effects")]
        public StatusEffectData statusEffectData;
        public StatusEffectType bonusVsStatus = StatusEffectType.None;
        public UnitTribe bonusVsTribe = UnitTribe.None;

        [Header("Targeting Settings")]
        public TargetingConfig targetingConfig;
    }

    public enum AttackType { Melee, Ranged, Hybrid }
    public enum TargetPriority { Nearest, Weakest, Strongest, ClosestToGoal }
}
