using UnityEngine;

public class ObjectToLaunch : MonoBehaviour
{
    [SerializeField] private float launchForce = 1.0f;
    public bool hasBeenLaunched { get; private set; } = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float GetLaunchForce()
    {
        return this.launchForce;
    }

    public void HasBeenLaunched()
    {
        this.hasBeenLaunched = true;
    }
}
