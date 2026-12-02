using UnityEngine;

public class ThrowableDamage : MonoBehaviour
{
    [field: SerializeField] public int damage { get; private set; } = 4;
    [field: SerializeField] public float pushForce { get; private set; } = 30f;
}
