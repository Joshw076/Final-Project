using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using UnityEngine.AI;
using Unity.Collections;
using Game.Combat;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }

    [Header("Spawnable Units and Spells")]
    public List<UnitData> spawnableUnits = new();

    private Dictionary<string, UnitData> unitLookup;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        BuildUnitLookup();
        RegisterNetworkPrefabs();
    }

    private void BuildUnitLookup()
    {
        unitLookup = new Dictionary<string, UnitData>();
        foreach (var unit in spawnableUnits)
        {
            if (!string.IsNullOrEmpty(unit.unitId) && !unitLookup.ContainsKey(unit.unitId))
            {
                unitLookup[unit.unitId] = unit;
                Debug.Log($"📦 Registered UnitData: {unit.unitId} → Prefab {unit.unitPrefab?.name}");
            }
        }
    }

    private void RegisterNetworkPrefabs()
    {
        if (NetworkManager.Singleton == null) return;

        foreach (var data in spawnableUnits)
        {
            if (data.unitPrefab != null)
            {
                var netObj = data.unitPrefab.GetComponent<NetworkObject>();
                if (netObj != null)
                {
                    try
                    {
                        NetworkManager.Singleton.AddNetworkPrefab(data.unitPrefab);
                        Debug.Log($"✅ NetworkPrefab registered: {data.unitPrefab.name}");
                    }
                    catch
                    {
                        Debug.LogWarning($"⚠️ Prefab {data.unitPrefab.name} already registered.");
                    }
                }
                else
                {
                    Debug.LogWarning($"⚠️ {data.unitId} prefab is missing NetworkObject!");
                }
            }
        }
    }

    private UnitData GetUnitDataById(string unitId)
    {
        if (unitLookup.TryGetValue(unitId, out var data))
            return data;

        Debug.LogError($"❌ No UnitData found for ID: {unitId}");
        return null;
    }

    // -------------------------
    // ✅ SERVER-SIDE SPAWNING
    // -------------------------
    [ServerRpc(RequireOwnership = false)]
    public void SpawnUnitServerRpc(FixedString64Bytes unitId, Vector3 position, ulong ownerClientId)
    {
        var data = GetUnitDataById(unitId.ToString());
        if (data == null || data.unitPrefab == null)
        {
            Debug.LogError($"❌ SpawnUnitServerRpc failed: Invalid data or prefab for '{unitId}'");
            return;
        }

        Vector3 spawnPos;

        // Try NavMesh first
        if (NavMesh.SamplePosition(position, out NavMeshHit navHit, 5f, NavMesh.AllAreas))
        {
            spawnPos = navHit.position;
        }
        else
        {
            Debug.LogWarning($"⚠️ Could not find NavMesh near {position}, spawning at raw position.");
            spawnPos = position;
        }

        var spawned = Instantiate(data.unitPrefab, spawnPos, Quaternion.identity);
        if (spawned == null)
        {
            Debug.LogError($"❌ Failed to instantiate prefab for {unitId}");
            return;
        }

        var netObj = spawned.GetComponent<NetworkObject>();
        if (netObj == null)
        {
            Debug.LogError($"❌ Spawned prefab {spawned.name} has no NetworkObject!");
            Destroy(spawned);
            return;
        }

        netObj.SpawnWithOwnership(ownerClientId);

        if (spawned.TryGetComponent(out CombatUnit combatUnit))
        {
            combatUnit.InjectUnitData(data, ownerClientId);
            Debug.Log($"🟢 Spawned unitId '{unitId}' using prefab '{data.unitPrefab.name}' for client {ownerClientId} at {spawnPos}");
        }

        // Attach a watcher so we know if this thing despawns
        StartCoroutine(DespawnWatcher(spawned));
    }

    [ServerRpc(RequireOwnership = false)]
    public void SpawnSpellServerRpc(FixedString64Bytes unitId, Vector3 position, ulong ownerClientId)
    {
        var data = GetUnitDataById(unitId.ToString());
        if (data == null || data.unitPrefab == null)
        {
            Debug.LogError($"❌ SpawnSpellServerRpc failed: Invalid data or prefab for '{unitId}'");
            return;
        }

        Vector3 spawnPos;
        if (NavMesh.SamplePosition(position, out NavMeshHit navHit, 5f, NavMesh.AllAreas))
        {
            spawnPos = navHit.position;
        }
        else
        {
            Debug.LogWarning($"⚠️ Could not find NavMesh near {position}, spawning spell at raw position.");
            spawnPos = position;
        }

        var spawned = Instantiate(data.unitPrefab, spawnPos, Quaternion.identity);
        var netObj = spawned.GetComponent<NetworkObject>();

        if (netObj != null)
        {
            netObj.SpawnWithOwnership(ownerClientId);

            if (spawned.TryGetComponent(out CombatUnit combatUnit))
                combatUnit.InjectUnitData(data, ownerClientId);

            Debug.Log($"🟣 Spawned spell '{unitId}' using prefab '{data.unitPrefab.name}' for client {ownerClientId} at {spawnPos}");
        }

        StartCoroutine(DespawnWatcher(spawned));
    }

    // -------------------------
    // 🔍 Debugging Helper
    // -------------------------
    private System.Collections.IEnumerator DespawnWatcher(GameObject go)
    {
        var netObj = go.GetComponent<NetworkObject>();
        yield return new WaitForSeconds(0.2f);

        if (go == null)
        {
            Debug.LogError($"💀 Spawned object despawned/destroyed almost immediately!");
        }
        else if (netObj != null && !netObj.IsSpawned)
        {
            Debug.LogError($"💀 NetworkObject {go.name} was despawned by Netcode right after spawn!");
        }
        else
        {
            Debug.Log($"✅ {go.name} is alive and networked after spawn check.");
        }
    }
}
