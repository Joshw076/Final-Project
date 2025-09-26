using UnityEngine;
using System.Collections.Generic;

namespace Game.Combat
{
    public class TargetingHandler : MonoBehaviour
    {
        private CombatUnit self;
        private CombatUnit currentTarget;
        private TargetingConfig config;

        private CombatUnit tauntSource;
        private float tauntExpireTime;

        public void Initialize(CombatUnit owner)
        {
            self = owner;
            config = self.GetUnitData().targetingConfig;
        }

        public void TickTargeting()
        {
            if (!self.IsAlive()) return;

            if (IsTaunted())
            {
                currentTarget = tauntSource;
                self.SetTarget(tauntSource);
                return;
            }

            var units = Object.FindObjectsByType<CombatUnit>(FindObjectsSortMode.None);

            float bestScore = float.MaxValue;
            CombatUnit bestTarget = null;

            foreach (var unit in units)
            {
                if (!unit.IsAlive() || unit == self)
                    continue;

                bool isValid =
                    (config?.targetAlignment == TargetAlignment.Enemy && self.IsEnemy(unit)) ||
                    (config?.targetAlignment == TargetAlignment.Friendly && self.IsAlly(unit));

                if (!isValid) continue;

                float dist = Vector3.Distance(transform.position, unit.transform.position);

                if (dist < bestScore)
                {
                    bestScore = dist;
                    bestTarget = unit;
                }
            }

            if (bestTarget != null)
            {
                currentTarget = bestTarget;
                self.SetTarget(bestTarget);
            }
        }

        public void SetTauntSource(CombatUnit source, float duration)
        {
            tauntSource = source;
            tauntExpireTime = Time.time + duration;
        }

        public void ClearTauntSource()
        {
            tauntSource = null;
        }

        public bool IsTaunted() => tauntSource != null && Time.time < tauntExpireTime;
    }
}
