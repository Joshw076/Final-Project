using UnityEngine;
using Unity.Netcode;
using Game.Combat;
using System.Collections;

public enum MatchPhase { Regular, Double, End }

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance { get; private set; }

    public float matchDuration = 120f;
    public float doubleDuration = 60f;
    public float endTickInterval = 2f;
    public float baseTickDamage = 20f;

    public MatchPhase CurrentPhase { get; private set; }

    private float matchTimer;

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

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        StartCoroutine(MatchFlow());
    }

    private IEnumerator MatchFlow()
    {
        CurrentPhase = MatchPhase.Regular;
        matchTimer = matchDuration;

        while (matchTimer > 0f)
        {
            yield return new WaitForSeconds(1f);
            matchTimer -= 1f;
        }

        CurrentPhase = MatchPhase.Double;
        EnergyManager.Instance?.SetDoubleIncome(true);

        matchTimer = doubleDuration;
        while (matchTimer > 0f)
        {
            yield return new WaitForSeconds(1f);
            matchTimer -= 1f;
        }

        CurrentPhase = MatchPhase.End;
        EnergyManager.Instance?.SetDoubleIncome(false);
        EnergyManager.Instance?.SetActionsEnabled(false);

        StartCoroutine(EndPhaseTickDamage());
    }

    private IEnumerator EndPhaseTickDamage()
    {
        BaseTower[] towers = GameObject.FindObjectsByType<BaseTower>(FindObjectsSortMode.None);

        while (true)
        {
            foreach (var tower in towers)
            {
                if (tower != null && tower.IsAlive())
                    tower.ApplyDamage(baseTickDamage);
            }

            yield return new WaitForSeconds(endTickInterval);
        }
    }
}
