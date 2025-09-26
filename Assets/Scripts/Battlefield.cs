using UnityEngine;
public class Battlefield : MonoBehaviour
{
    public static Battlefield Instance { get; private set; }

    public Transform centerPoint;

    private void Awake()
    {
        Instance = this;
    }
}