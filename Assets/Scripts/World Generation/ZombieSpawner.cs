using UnityEngine;
using System.Collections;
using TMPro;

public class ZombieSpawner : MonoBehaviour
{
    [Header("Prefab & Area")]
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private int spawnAttempts = 100;
    [SerializeField] private Vector2 boundsX = new Vector2(-50f, 50f);
    [SerializeField] private Vector2 boundsZ = new Vector2(-50f, 50f);

    [Header("Height Limits")]
    [SerializeField] private float minSpawnY = 0f;
    [SerializeField] private float raycastStartY = 50f;

    [Header("Randomization")]
    [SerializeField] private int seed = 42;
    [SerializeField] private float secondsToWait = 10f;
    [SerializeField] private Transform player;
    [SerializeField] private TextMeshProUGUI nextWaveTime;
    private bool hasSpawned = false;

    public IEnumerator SpawnAll()
    {
        hasSpawned = true;
        float timeLeft = secondsToWait;
        while (timeLeft > 0f)
        {
            if (nextWaveTime != null)
                nextWaveTime.text = Mathf.CeilToInt(timeLeft).ToString();
    
            timeLeft -= Time.deltaTime;
            yield return null;
        }

        if (prefabToSpawn == null) yield break;

        Random.InitState(seed);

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
            GameObject instance = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity, transform);
            instance.GetComponent<ZombieMovementManager>().SetPlayer(player);

            //instance.transform.position = hit.point + new Vector3(0, 1f, 0);
        }
        hasSpawned = false;
    }

    void Start()
    {
        ClearAll();
        seed = Random.Range(0, 1000);
    }

    void Update()
    {
        if (!hasSpawned)
        {
            StartCoroutine(SpawnAll());
        }
    }

    public void ClearAll()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }
    }

    public void SetSeed(int seed)
    {
        this.seed = seed;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position + new Vector3(boundsX.magnitude / 2, 0, boundsZ.magnitude / 2), new Vector3(boundsX.magnitude, 1, boundsZ.magnitude));
    }
}