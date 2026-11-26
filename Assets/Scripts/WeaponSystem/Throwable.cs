using UnityEngine;

[CreateAssetMenu(fileName = "Throwable", menuName = "Scriptable Objects/Throwable")]
public class Throwable : ScriptableObject
{
    [field: SerializeField] public string name { get; private set; } = "throwable";
    [field: SerializeField] public float throwForce { get; private set; } = 1.0f;
    [field: SerializeField] public float damage { get; private set; } = 5f;
    [field: SerializeField] public float waitToInstantiate { get; private set; } = .4f;
}
