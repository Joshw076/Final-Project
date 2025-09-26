using UnityEngine;
using UnityEngine.AI;
using Unity.Netcode;
using Game.Combat;

public class UnitDragHandler : MonoBehaviour
{
    public static UnitDragHandler Instance { get; private set; }

    [Header("Setup")]
    [SerializeField] private Camera worldCamera;
    [SerializeField] private LayerMask dropZoneMask;

    private GameObject draggingPreview;
    private UnitData draggingData;

    private const float hoverHeight = 0.05f;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        Instance = this;
    }

    private void Update()
    {
        if (draggingPreview == null || worldCamera == null) return;

        Vector2 pointerPos;

#if UNITY_EDITOR || UNITY_STANDALONE
        pointerPos = Input.mousePosition;
#elif UNITY_IOS || UNITY_ANDROID
        if (Input.touchCount == 0) return;
        pointerPos = Input.GetTouch(0).position;
#else
        return;
#endif

        Ray ray = worldCamera.ScreenPointToRay(pointerPos);
        int raycastMask = ~LayerMask.GetMask("DraggingUnit");

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, raycastMask))
        {
            if (NavMesh.SamplePosition(hit.point, out NavMeshHit navHit, 1f, NavMesh.AllAreas))
                draggingPreview.transform.position = navHit.position + Vector3.up * hoverHeight;
            else
                draggingPreview.transform.position = hit.point + Vector3.up * hoverHeight;
        }

        bool isReleased =
            Input.GetMouseButtonUp(0) ||
            (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended);

        if (isReleased)
            TryDropUnit(pointerPos);
    }

    public void BeginDrag(UnitData unitData)
    {
        if (draggingPreview != null) Destroy(draggingPreview);

        draggingData = unitData;
        draggingPreview = Instantiate(unitData.unitPrefab);
        draggingPreview.name = $"DraggingPreview_{unitData.unitName}";
        draggingPreview.transform.localScale = Vector3.one * 0.8f;

        // 🚫 Strip server/network components from preview
        if (draggingPreview.TryGetComponent(out NavMeshAgent agent))
            Destroy(agent);
        if (draggingPreview.TryGetComponent(out NetworkObject netObj))
            Destroy(netObj);
        if (draggingPreview.TryGetComponent(out CombatUnit combatUnit))
            Destroy(combatUnit);

        SetLayerRecursively(draggingPreview, LayerMask.NameToLayer("DraggingUnit"));

        Debug.Log($"🔁 Begin dragging: {unitData.unitName}");
    }

    private void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
            SetLayerRecursively(child.gameObject, layer);
    }

    private void TryDropUnit(Vector2 pointerPos)
    {
        Ray ray = worldCamera.ScreenPointToRay(pointerPos);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, dropZoneMask))
        {
            DropZone zone = hit.collider.GetComponent<DropZone>();
            if (zone == null || zone.zoneType == DropZoneType.EnemyUnits)
            {
                Debug.LogWarning("❌ Invalid or enemy drop zone.");
                CleanupPreview();
                return;
            }

            if (draggingData.isSpell && zone.zoneType != DropZoneType.Spells)
            {
                Debug.LogWarning("❌ Spells must be placed in spell zones.");
                CleanupPreview();
                return;
            }

            if (!draggingData.isSpell && zone.zoneType != DropZoneType.PlayerUnits)
            {
                Debug.LogWarning("❌ Units must be placed in player unit zones.");
                CleanupPreview();
                return;
            }

            // ✅ Always snap to NavMesh, not just the collider surface
            Vector3 finalPosition = hit.point;
            if (NavMesh.SamplePosition(finalPosition, out NavMeshHit navHit, 5f, NavMesh.AllAreas))
            {
                finalPosition = navHit.position;
            }
            else
            {
                Debug.LogWarning($"⚠️ No NavMesh found near drop point {hit.point}, using raw position.");
            }

            ulong clientId = NetworkManager.Singleton.LocalClientId;
            if (draggingData.isSpell)
            {
                EnergyManager.Instance.TrySpendAndSpawnSpellServerRpc(
                    draggingData.unitId, draggingData.cost, finalPosition, clientId);
            }
            else
            {
                EnergyManager.Instance.TrySpendAndSpawnUnitServerRpc(
                    draggingData.unitId, draggingData.cost, finalPosition, clientId);
            }
        }
        else
        {
            Debug.Log("❌ No valid drop zone hit. Destroying preview.");
        }

        CleanupPreview();
    }


    private void CleanupPreview()
    {
        if (draggingPreview != null) Destroy(draggingPreview);
        draggingPreview = null;
        draggingData = null;
    }
}
