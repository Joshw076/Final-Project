using UnityEngine;
using Game.Combat;
using Unity.Netcode;

[RequireComponent(typeof(CombatUnit))]
public class BaseTower : NetworkBehaviour
{
    public UnitData towerData;

    private CombatUnit unit;

    private void Awake()
    {
        unit = GetComponent<CombatUnit>();
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        unit.InjectUnitData(towerData, 0); // OwnerClientId = 0 for server-owned base
    }

    public void ApplyDamage(float amount)
    {
        unit.ApplyDamage(amount, null);
    }

    public bool IsAlive() => unit.IsAlive();

    public float GetHealthPercent() => unit.GetHealthPercent();
}
