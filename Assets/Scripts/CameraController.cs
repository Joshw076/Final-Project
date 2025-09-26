using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    public float cameraHeight = 25f;
    public float tiltAngle = 60f; // 90f = top-down, 45-60f = angled
    public float bottomUIRatio = 0.3f; // 30% reserved for UI

    void Start()
    {
        if (Battlefield.Instance == null)
        {
            Debug.LogError("No Battlefield instance found in scene.");
            return;
        }

        var center = Battlefield.Instance.centerPoint;

        // Move above battlefield, angled view
        transform.position = center.position + new Vector3(0, cameraHeight, -cameraHeight * 0.5f);
        transform.LookAt(center); // point camera at battlefield center
        transform.rotation = Quaternion.Euler(tiltAngle, 0f, 0f);

        // Adjust camera viewport so battlefield renders only on top 70%
        Camera cam = GetComponent<Camera>();
        if (cam != null)
        {
            cam.orthographic = false; // perspective view
            cam.rect = new Rect(0f, bottomUIRatio, 1f, 1f - bottomUIRatio);
        }
    }
}
