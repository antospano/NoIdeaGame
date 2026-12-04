using System.Collections;
using System.Collections.Generic;
using FishNet.Object;
using TMPro;
using UnityEngine;

public class ZombieSpawner : NetworkBehaviour
{
    [Header("Prefab & Area")]
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private int spawnAttempts = 100;
    [SerializeField] private Vector2 boundsX = new Vector2(-50f, 50f);
    [SerializeField] private Vector2 boundsZ = new Vector2(-50f, 50f);

    [Header("Height Limits")]
    [SerializeField] private float minSpawnY = 0f;
    [SerializeField] private float raycastStartY = 50f;

    [Header("Randomization & Wave")]
    [SerializeField] private int seed = 42;
    [SerializeField] private float secondsToWait = 10f;
    [SerializeField] private TextMeshProUGUI nextWaveTime;

    private readonly List<NetworkObject> spawnedZombies = new List<NetworkObject>();
    private bool hasSpawned = false;

    public override void OnStartServer()
    {
        base.OnStartServer();
        ClearAll();
        seed = Random.Range(0, 100000);
        hasSpawned = false;
    }

    public override void OnStopServer()
    {
        base.OnStopServer();
        StopAllCoroutines();
        hasSpawned = false;
    }

    void Update()
    {
        if (!IsServerInitialized) return;

        if (!hasSpawned)
        {
            StartCoroutine(SpawnAll());
        }
    }

    public IEnumerator SpawnAll()
    {
        hasSpawned = true;

        float timeLeft = secondsToWait;
        int lastSecond = -1;

        while (timeLeft > 0f)
        {
            int currentSecond = Mathf.CeilToInt(timeLeft);
            if (currentSecond != lastSecond)
            {
                lastSecond = currentSecond;
                UpdateWaveTimerRpc(currentSecond);
            }

            timeLeft -= Time.deltaTime;
            yield return null;
        }

        UpdateWaveTimerRpc(0);

        if (prefabToSpawn == null)
        {
            hasSpawned = false;
            yield break;
        }

        Random.InitState(seed++);

        for (int i = 0; i < spawnAttempts; i++)
        {
            float rx = Random.Range(boundsX.x, boundsX.y);
            float rz = Random.Range(boundsZ.x, boundsZ.y);
            Vector3 origin = new Vector3(rx, raycastStartY, rz);

            if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, Mathf.Infinity))
                continue;

            if (hit.point.y < minSpawnY)
                continue;

            Vector3 spawnPos = hit.point + Vector3.up;
            GameObject instance = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
            Spawn(instance);

            if (instance.TryGetComponent(out NetworkObject nob))
                spawnedZombies.Add(nob);
        }

        hasSpawned = false;
    }

    [ObserversRpc(BufferLast = true)]
    private void UpdateWaveTimerRpc(int secondsLeft)
    {
        if (nextWaveTime != null)
            nextWaveTime.text = secondsLeft.ToString();
    }

    public void ClearAll()
    {
        if (!IsServerInitialized) return;

        for (int i = spawnedZombies.Count - 1; i >= 0; i--)
        {
            if (spawnedZombies[i] != null && spawnedZombies[i].IsSpawned)
                Despawn(spawnedZombies[i]);
        }
        spawnedZombies.Clear();
    }

    public void SetSeed(int seed)
    {
        this.seed = seed;
    }
}