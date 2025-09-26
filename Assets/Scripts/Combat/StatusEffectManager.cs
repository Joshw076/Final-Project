using UnityEngine;
using System.Collections.Generic;

namespace Game.Combat
{
    public class StatusEffectManager : MonoBehaviour
    {
        public static StatusEffectManager Instance { get; private set; }  // ✅ Singleton

        private CombatUnit self;
        private readonly List<StatusEffect> activeEffects = new();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void Initialize(CombatUnit unit) => self = unit;

        public void TickEffects()
        {
            for (int i = activeEffects.Count - 1; i >= 0; i--)
            {
                StatusEffect effect = activeEffects[i];
                effect.Tick(Time.deltaTime);

                if (effect.IsExpired())
                {
                    effect.Remove();
                    activeEffects.RemoveAt(i);
                }
            }
        }

        public void ApplyStatus(StatusEffectData data)
        {
            if (data == null || data.effectPrefab == null) return;

            StatusEffect effect = Instantiate(data.effectPrefab, transform);
            effect.duration = 5f; 
            effect.Apply(self);
            effect.OnApply();
            activeEffects.Add(effect);
        }

        public bool HasStatus(StatusEffectType type)
        {
            foreach (var effect in activeEffects)
            {
                if (effect.Data != null && effect.Data.effectType == type)
                    return true;
            }
            return false;
        }
    }
}
