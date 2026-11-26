using UnityEngine;

/// <summary>
/// Every object must have a collider set to 'trigger' and a rigidbody with the 'gravity' turned off.
/// </summary>
public class ObjectToThrow : MonoBehaviour
{
    [SerializeField] private Throwable throwable;
    public bool hasBeenThrown { get; private set; } = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float GetThrowForce()
    {
        return throwable.throwForce;
    }

    public float GetWaitToInstantiate()
    {
        return throwable.waitToInstantiate;
    }

    public float GetObjectDamage()
    {
        return throwable.name == "Baguette" ? GetComponent<StaleBaguetteManager>().GetCurrentDamage() : throwable.damage;
    }

    public string getThrowableName()
    {
        return throwable.name;
    }

    public void HasBeenThrown()
    {
        hasBeenThrown = true;
    }
}
