using UnityEngine;

public class ItemSpawner : MonoBehaviour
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

    public void SpawnAll()
    {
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

            GameObject instance = Instantiate(prefabToSpawn, transform);
            instance.transform.position = hit.point + new Vector3(0, .4f, 0);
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