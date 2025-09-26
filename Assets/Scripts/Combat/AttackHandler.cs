using UnityEngine;

namespace Game.Combat
{
    public class AttackHandler : MonoBehaviour
    {
        private CombatUnit self;
        private float attackCooldownTimer;

        private CombatUnit currentTarget;

        public void Initialize(CombatUnit unit)
        {
            self = unit;
            attackCooldownTimer = 0f;
        }

        public void SetAttackTarget(CombatUnit target)
        {
            currentTarget = target;
        }

        public void TickAttack()
        {
            if (self == null || !self.IsAlive() || currentTarget == null || !currentTarget.IsAlive())
                return;

            UnitData data = self.GetUnitData();

            attackCooldownTimer -= Time.deltaTime;
            if (attackCooldownTimer > 0f) return;

            if (self.IsInAttackRange(currentTarget))
            {
                PerformAttack();
                attackCooldownTimer = data.attackCooldown;
            }
        }

        private void PerformAttack()
        {
            UnitData data = self.GetUnitData();

            float baseDamage = data.damage;
            float finalDamage = baseDamage;

            if (data.bonusVsStatus != StatusEffectType.None && currentTarget.HasStatus(data.bonusVsStatus))
                finalDamage *= 1.25f;

            if (data.bonusVsTribe != UnitTribe.None && currentTarget.GetUnitData().unitTribe == data.bonusVsTribe)
                finalDamage *= 1.25f;

            currentTarget.ApplyDamage(finalDamage, self);

            if (data.statusEffectData != null)
                currentTarget.ApplyStatus(data.statusEffectData);

            if (data.attackEffect)
                Instantiate(data.attackEffect, currentTarget.transform.position, Quaternion.identity);
        }
    }
}