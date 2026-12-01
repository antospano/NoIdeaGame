using UnityEngine;
using UnityEngine.UIElements;

public class FalloffGenerator
{
    public static float GetFalloffValue(int x, int z, int xSize, int zSize, float falloffStart = 3f, float falloffEnd = 2.2f)
    {
        float nx = x / (float)xSize * 2f - 1f;
        float nz = z / (float)zSize * 2f - 1f;

        float value = Mathf.Max(Mathf.Abs(nx), Mathf.Abs(nz));

        float a = Mathf.Pow(value, falloffStart);
        float b = Mathf.Pow(falloffEnd - falloffEnd * value, falloffStart);

        return a / (a + b);
    }
}
