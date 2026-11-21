using UnityEngine;

public class ObjectToLaunch : MonoBehaviour
{
    [SerializeField] private float launchForce = 1.0f;
    public bool hasBeenLaunched { get; private set; } = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public float GetLaunchForce()
    {
        return this.launchForce;
    }

    public void HasBeenLaunched()
    {
        this.hasBeenLaunched = true;
    }
}
