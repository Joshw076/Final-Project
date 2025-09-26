using UnityEngine;
using UnityEngine.AI;
using Unity.Netcode;
using System;

namespace Game.Combat
{
    [RequireComponent(typeof(AttackHandler), typeof(StatusEffectManager), typeof(TargetingHandler))]
    public class CombatUnit : NetworkBehaviour
    {
        [Header("Unit Metadata")]
        public UnitData unitData;

        [Header("Optional Lifespan")]
        public bool hasLifespan = false;
        public float lifespanDuration = 10f;
        private float lifespanTimer;

        private NavMeshAgent navAgent;
        private CombatUnit currentTarget;

        private AttackHandler attackHandler;
        private StatusEffectManager statusEffectManager;
        private TargetingHandler targetingHandler;

        // ✅ Start health at 1 so unit doesn’t die immediately.
        private NetworkVariable<float> currentHealth = new(
            1f,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

        private NetworkVariable<ulong> ownerClient = new(
            0,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

        public event Action<CombatUnit> OnDeath;
        public event Action<float, CombatUnit> OnDamaged;
        public event Action<float, CombatUnit> OnHealed;

        #region Initialization

        private void Awake()
        {
            navAgent = GetComponent<NavMeshAgent>();
            attackHandler = GetComponent<AttackHandler>();
            statusEffectManager = GetComponent<StatusEffectManager>();
            targetingHandler = GetComponent<TargetingHandler>();

            Debug.Log($"[CombatUnit] Awake for {gameObject.name}");
        }

        public override void OnNetworkSpawn()
        {
            if (!IsServer) return;

            if (hasLifespan)
                lifespanTimer = lifespanDuration;

            attackHandler.Initialize(this);
            statusEffectManager.Initialize(this);
            targetingHandler.Initialize(this);
        }

        public void InjectUnitData(UnitData data, ulong ownerId)
        {
            unitData = data;
            ownerClient.Value = ownerId;

            if (navAgent != null)
                navAgent.speed = unitData.moveSpeed;

            // ✅ Now properly initialize health here
            currentHealth.Value = unitData.maxHealth;

            attackHandler.Initialize(this);
            statusEffectManager.Initialize(this);
            targetingHandler.Initialize(this);

            Debug.Log($"[CombatUnit] Injected data {data.unitName} with {unitData.maxHealth} HP for client {ownerId}");
        }

        #endregion

        #region Update Loop

        private void Update()
        {
            if (!IsServer || GameManager.Instance.CurrentPhase == MatchPhase.End) return;

            HandleLifespan();
            HandleMovement();

            attackHandler.TickAttack();
            statusEffectManager.TickEffects();
            targetingHandler.TickTargeting();
        }

        private void HandleLifespan()
        {
            if (!hasLifespan) return;

            lifespanTimer -= Time.deltaTime;
            if (lifespanTimer <= 0f)
                Die();
        }

        #endregion

        #region Movement

        private void HandleMovement()
        {
            if (currentTarget == null || !currentTarget.IsAlive()) return;

            float distance = Vector3.Distance(transform.position, currentTarget.transform.position);
            if (distance > unitData.attackRange)
            {
                navAgent.SetDestination(currentTarget.transform.position);
            }
            else
            {
                StopMoving();
            }
        }

        public void MoveTo(Vector3 destination)
        {
            if (navAgent != null && navAgent.isOnNavMesh)
                navAgent.SetDestination(destination);
        }

        public void StopMoving()
        {
            if (navAgent != null && navAgent.isOnNavMesh)
                navAgent.SetDestination(transform.position);
        }

        #endregion

        #region Targeting

        public void SetTarget(CombatUnit target)
        {
            if (target != null && target.IsAlive())
            {
                currentTarget = target;
                attackHandler.SetAttackTarget(target);
            }
        }

        public bool IsInAttackRange(CombatUnit target)
        {
            if (target == null || unitData == null) return false;
            return Vector3.Distance(transform.position, target.transform.position) <= unitData.attackRange;
        }

        public bool IsAlly(CombatUnit other) => other != null && other.ownerClient.Value == this.ownerClient.Value;
        public bool IsEnemy(CombatUnit other) => other != null && other.ownerClient.Value != this.ownerClient.Value;

        #endregion

        #region Health & Death

        public void ApplyDamage(float amount, CombatUnit source = null)
        {
            if (!IsServer || !IsAlive()) return;

            currentHealth.Value = Mathf.Max(0, currentHealth.Value - amount);
            OnDamaged?.Invoke(amount, source);

            if (currentHealth.Value <= 0f)
                Die();
        }

        public void ApplyHeal(float amount, CombatUnit source = null)
        {
            if (!IsServer || !IsAlive()) return;

            float max = unitData ? unitData.maxHealth : 100f;
            currentHealth.Value = Mathf.Min(max, currentHealth.Value + amount);

            OnHealed?.Invoke(amount, source);
        }

        private void Die()
        {
            Debug.LogError($"💀 {gameObject.name} despawned at {transform.position}");
            OnDeath?.Invoke(this);

            if (NetworkObject != null && NetworkObject.IsSpawned)
                NetworkObject.Despawn(true);
        }

        #endregion

        #region Public API

        public float GetCurrentHealth() => currentHealth.Value;

        public float GetHealthPercent()
        {
            float max = unitData ? unitData.maxHealth : 100f;
            return currentHealth.Value / max;
        }

        public bool IsAlive() => currentHealth.Value > 0f;

        public void ApplyStatus(StatusEffectData effectData) => statusEffectManager?.ApplyStatus(effectData);
        public bool HasStatus(StatusEffectType type) => statusEffectManager != null && statusEffectManager.HasStatus(type);

        public ulong GetOwnerClientId() => ownerClient.Value;
        public UnitData GetUnitData() => unitData;

        #endregion
    }
}
