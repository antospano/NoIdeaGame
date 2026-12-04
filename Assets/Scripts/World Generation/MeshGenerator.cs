using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class MeshGenerator : MonoBehaviour
{
    [SerializeField] private int xSize = 100;
    [SerializeField] private int zSize = 100;
    [Header("Noise Settings")]
    [SerializeField, Range(0, 100)] private int seed = 42;
    [SerializeField] private float noiseScale = 0.05f;
    [SerializeField] private float heightMultiplier = 5f;
    [SerializeField] private int octaves = 4;
    [SerializeField] [Range(0f, 1f)] private float persistence = 0.5f;
    [SerializeField] private float lacunarity = 2f;
    //[SerializeField] private Gradient gradient;
    [SerializeField] private float falloffStart = 3f;
    [SerializeField] private float falloffEnd = 2.2f;
    [SerializeField] private bool testMode;
    [SerializeField] private AnimationCurve heightCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [SerializeField] VegetationSpawner[] vegetationSpawners;
    [SerializeField] ItemSpawner[] itemSpawners;
    private Mesh mesh;
    private Vector3[] vertices;
    private int[] triangles;

    public void Start()
    {
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;

        CreateShape();
        UpdateMesh();

        GetComponent<MeshCollider>().sharedMesh = mesh;

        int i = 0;
        foreach(VegetationSpawner spawner in vegetationSpawners)
        {
            spawner.SetSeed(seed + i);
            spawner.SpawnAll();
            i++;
        }

        foreach(ItemSpawner spawner in itemSpawners)
        {
            spawner.SetSeed(seed + i);
            spawner.SpawnAll();
            i++;
        }
    }

    void OnValidate()
    {
        if (!testMode) return;

        xSize = Mathf.Max(1, xSize);
        zSize = Mathf.Max(1, zSize);
        octaves = Mathf.Max(1, octaves);
        lacunarity = Mathf.Max(1f, lacunarity);
    
        if (!Application.isPlaying || mesh == null) return;
    
        CreateShape();
        UpdateMesh();
    }

    void CreateShape()
    {
        vertices = new Vector3[(xSize + 1) * (zSize + 1)];
        
        Vector2 seedOffset = NoiseGenerator.GetSeedOffset(seed);

        for(int i = 0, z = 0; z < zSize + 1; z++)
        {
            for (int x = 0; x < xSize + 1; x++)
            {
                float normalizedNoise = NoiseGenerator.GetNoiseHeight(
                    noiseScale, seedOffset, octaves, persistence, lacunarity, x, z
                );

                // Apply the curve to flatten lowlands and sharpen peaks
                float curvedHeight = heightCurve.Evaluate(normalizedNoise);
                float falloff = FalloffGenerator.GetFalloffValue(x, z, xSize, zSize);

                float y = (curvedHeight - falloff) * heightMultiplier;
/*
                if (y > maxTerrainHeight) maxTerrainHeight = y;
                if (y < minTerrainHeight) minTerrainHeight = y;
                */
                vertices[i] = new Vector3(x, y, z);
                i++;
            }
        }

        triangles = new int[xSize * zSize * 6];

        for (int vert = 0, tris = 0, z = 0; z < zSize; z++)
        {
            for (int x = 0; x < xSize; x++)
            {
                triangles[tris + 0] = vert + 0;
                triangles[tris + 1] = vert + xSize + 1;
                triangles[tris + 2] = vert + 1;
                triangles[tris + 3] = vert + 1;
                triangles[tris + 4] = vert + xSize + 1;
                triangles[tris + 5] = vert + xSize + 2;

                vert++;
                tris += 6;
            }
            vert++;
        }
    }

    void UpdateMesh()
    {
        mesh.Clear();

        mesh.vertices = vertices;
        mesh.triangles = triangles;

        mesh.RecalculateNormals();
    }
}
