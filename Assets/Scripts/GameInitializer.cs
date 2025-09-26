using UnityEngine;
using Game.Combat;

/// <summary>
/// Seeds the bench with starting cards for testing.
/// Place this on an empty GameObject in the scene.
/// </summary>
public class GameInitializer : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private UnitData[] startingUnits; // Drag UnitData ScriptableObjects here

    private void Start()
    {
        if (BenchManager.Instance == null)
        {
            Debug.LogError("❌ GameInitializer: BenchManager not found.");
            return;
        }

        for (int i = 0; i < startingUnits.Length && i < 5; i++)
        {
            BenchManager.Instance.SetCardInSlot(i, startingUnits[i]);
        }

        Debug.Log($"✅ GameInitializer seeded {Mathf.Min(startingUnits.Length, 5)} unit cards.");
    }
}
