using FishNet;
using FishNet.Object;
using UnityEngine;

public class ItemSpawner : NetworkBehaviour
{
    [Header("Prefab & Area")]
    [SerializeField] private NetworkObject prefabToSpawn;
    [SerializeField] private int spawnAttempts = 100;
    [SerializeField] private Vector2 boundsX = new Vector2(-50f, 50f);
    [SerializeField] private Vector2 boundsZ = new Vector2(-50f, 50f);

    [Header("Height Limits")]
    [SerializeField] private float minSpawnY = 0f;
    [SerializeField] private float raycastStartY = 50f;

    [Header("Randomization")]
    private int seed;

    public void SpawnAll(int seed)
    {
        this.seed = seed;
        ClearAll();

        if (prefabToSpawn == null) return;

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

            NetworkObject instance = Instantiate(prefabToSpawn, transform);
            InstanceFinder.ServerManager.Spawn(instance);
            instance.transform.position = hit.point + new Vector3(0, .4f, 0);
        }
    }

    public void ClearAll()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
            InstanceFinder.ServerManager.Despawn(transform.GetChild(i).gameObject);
        }
    }

    public void SetSeed(int seed)
    {
        this.seed = seed;
    }
}