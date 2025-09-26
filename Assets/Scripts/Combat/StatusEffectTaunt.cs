using UnityEngine;

namespace Game.Combat
{
    public class StatusEffectTaunt : StatusEffect
    {
        [SerializeField] private StatusEffectData data;

        public override StatusEffectData Data => data;

        public override void OnApply()
        {
            base.OnApply();
            var targeting = owner.GetComponent<TargetingHandler>();
            if (targeting != null)
                targeting.SetTauntSource(owner, duration);
        }

        public override void OnExpire()
        {
            base.OnExpire();
            var targeting = owner.GetComponent<TargetingHandler>();
            if (targeting != null)
                targeting.ClearTauntSource();
        }
    }
}
