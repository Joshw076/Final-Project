using UnityEngine;

public enum DropZoneType {
    PlayerUnits,
    EnemyUnits,
    Spells
}

[RequireComponent(typeof(Collider))]
public class DropZone : MonoBehaviour {
    public DropZoneType zoneType;

    private void OnDrawGizmos() {
        Gizmos.color = zoneType switch {
            DropZoneType.PlayerUnits => Color.blue,
            DropZoneType.EnemyUnits  => Color.red,
            DropZoneType.Spells      => Color.green,
            _ => Color.gray
        };

        var bounds = GetComponent<Collider>().bounds;
        Gizmos.DrawWireCube(bounds.center, bounds.size);
    }
}
