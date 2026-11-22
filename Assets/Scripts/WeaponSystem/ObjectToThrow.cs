using UnityEngine;

/// <summary>
/// Every object must have a collider set to 'trigger' and a rigidbody with the 'gravity' turned off.
/// </summary>
public class ObjectToThrow : MonoBehaviour
{
    [SerializeField] private float throwForce = 1.0f;
    [SerializeField] private float damage = 5f;
    [SerializeField] private float waitToInstantiate = .4f;
    public bool hasBeenThrown { get; private set; } = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float GetThrowForce()
    {
        return throwForce;
    }

    public float GetWaitToInstantiate()
    {
        return waitToInstantiate;
    }

    public float GetObjectDamage()
    {
        return damage;
    }

    public void HasBeenThrown()
    {
        hasBeenThrown = true;
    }
}
