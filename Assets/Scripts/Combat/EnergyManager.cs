using UnityEngine;
using Unity.Netcode;
using Unity.Collections;
using Game.Combat;

public class EnergyManager : NetworkBehaviour
{
    public static EnergyManager Instance { get; private set; }

    [SerializeField] private float maxEnergy = 10f;
    [SerializeField] private float regenRate = 1f;
    [SerializeField] private float doubleRegenMultiplier = 2f;

    private NetworkVariable<float> currentEnergy =
        new NetworkVariable<float>(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private bool doubleIncome = false;
    private bool actionsEnabled = true;

    public float CurrentEnergy => currentEnergy.Value;
    public float MaxEnergy => maxEnergy;

    public event System.Action<float> OnEnergyChanged; // notify UI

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

    private void OnEnable()
    {
        currentEnergy.OnValueChanged += HandleEnergyChanged;
    }

    private void OnDisable()
    {
        currentEnergy.OnValueChanged -= HandleEnergyChanged;
    }

    private void HandleEnergyChanged(float prev, float next)
    {
        OnEnergyChanged?.Invoke(next);
    }

    private void Update()
    {
        if (!IsServer || !actionsEnabled) return;

        float regenAmount = regenRate * Time.deltaTime;
        if (doubleIncome) regenAmount *= doubleRegenMultiplier;

        if (currentEnergy.Value < maxEnergy)
            currentEnergy.Value = Mathf.Min(currentEnergy.Value + regenAmount, maxEnergy);
    }

    public void SetDoubleIncome(bool enabled) => doubleIncome = enabled;
    public void SetActionsEnabled(bool enabled) => actionsEnabled = enabled;

    // ✅ Server authoritative check for unit spawn
    [ServerRpc(RequireOwnership = false)]
    public void TrySpendAndSpawnUnitServerRpc(FixedString64Bytes unitId, float cost, Vector3 position, ulong ownerId)
    {
        if (!actionsEnabled) return;

        if (currentEnergy.Value >= cost)
        {
            currentEnergy.Value -= cost;
            SpawnManager.Instance.SpawnUnitServerRpc(unitId, position, ownerId);
        }
        else
        {
            Debug.LogWarning($"❌ Not enough energy! {currentEnergy.Value}/{cost}");
        }
    }

    // ✅ Server authoritative check for spell spawn
    [ServerRpc(RequireOwnership = false)]
    public void TrySpendAndSpawnSpellServerRpc(FixedString64Bytes unitId, float cost, Vector3 position, ulong ownerId)
    {
        if (!actionsEnabled) return;

        if (currentEnergy.Value >= cost)
        {
            currentEnergy.Value -= cost;
            SpawnManager.Instance.SpawnSpellServerRpc(unitId, position, ownerId);
        }
        else
        {
            Debug.LogWarning($"❌ Not enough energy for spell! {currentEnergy.Value}/{cost}");
        }
    }

    public bool CanAfford(float amount) => currentEnergy.Value >= amount;
}
