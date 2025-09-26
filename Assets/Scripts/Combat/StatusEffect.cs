using UnityEngine;

namespace Game.Combat
{
    public abstract class StatusEffect : MonoBehaviour
    {
        public float duration = 5f;
        protected CombatUnit owner;

        public abstract StatusEffectData Data { get; }

        public virtual void Apply(CombatUnit unit)
        {
            owner = unit;
        }

        public virtual void OnApply() { }
        public virtual void Tick(float deltaTime) => duration -= deltaTime;
        public virtual void OnExpire() { }
        public virtual bool IsExpired() => duration <= 0f;
        public virtual void Remove()
        {
            OnExpire();
            Destroy(gameObject);
        }
    }
}
