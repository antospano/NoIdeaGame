using UnityEngine;
using UnityEngine.UIElements;

public class NoiseGenerator
{
    public static float GetNoiseHeight(float scale, Vector2 seedOffset, int octaves, float persistence, float lacunarity, float heightMultiplier, float x, float z)
    {
        float totalHeight = 0f;
        float frequency = 1f / (scale <= 0 ? 0.0001f : scale);
        float amplitude = 1f;
        float maxPossibleHeight = 0f;

        for (int i = 0; i < octaves; i++)
        {
            float sampleX = x * frequency + seedOffset.x + (i * 100f);
            float sampleZ = z * frequency + seedOffset.y + (i * 100f);
    
            float perlinValue = Mathf.PerlinNoise(sampleX, sampleZ) * 2f - 1f;
    
            totalHeight += perlinValue * amplitude;
            maxPossibleHeight += amplitude;
    
            amplitude *= persistence;
            frequency *= lacunarity;
        }
    
        return (totalHeight / maxPossibleHeight) * heightMultiplier;
    }

    public static Vector2 GetSeedOffset(int seed)
    {
        System.Random prng = new System.Random(seed);
        Vector2 seedOffset = new Vector2(prng.Next(-100000, 100000), prng.Next(-100000, 100000));
        return seedOffset;
    }
}
