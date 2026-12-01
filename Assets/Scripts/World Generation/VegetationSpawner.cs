using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class VegetationSpawner : MonoBehaviour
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
    [SerializeField, Range(0f, 1f)] private float alignToSlope = 0.3f;
    [SerializeField] private Vector2 randomYRotation = new Vector2(0f, 360f);
    [SerializeField] private Vector3 minScale = Vector3.one * 0.8f;
    [SerializeField] private Vector3 maxScale = Vector3.one * 1.2f;
    [SerializeField] private int seed = 42;

#if UNITY_EDITOR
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

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefabToSpawn, transform);
            instance.transform.position = hit.point;

            float yAngle = Random.Range(randomYRotation.x, randomYRotation.y);
            Quaternion baseRot = Quaternion.Euler(0f, yAngle, 0f);

            Quaternion slopeRot = Quaternion.FromToRotation(Vector3.up, hit.normal) * baseRot;
            instance.transform.rotation = Quaternion.Slerp(baseRot, slopeRot, alignToSlope);

            instance.transform.localScale = new Vector3(
                Random.Range(minScale.x, maxScale.x),
                Random.Range(minScale.y, maxScale.y),
                Random.Range(minScale.z, maxScale.z)
            );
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
#endif
}