using UnityEngine;
using UnityEngine.PlayerLoop;

public class ThrowObjectManager : MonoBehaviour
{
    [SerializeField] private PlayerInputManager inputManager;
    [SerializeField] private GameObject _objectToLaunch;
    private Rigidbody rb;
    private ObjectToLaunch objectToLaunch;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (inputManager == null || _objectToLaunch == null)
        {
            Debug.LogError("Insert the PlayerInputManager and the object to launch.");
            return;
        }

        if (_objectToLaunch.GetComponent<Rigidbody>() == null)
        {
            Debug.LogError("The object to launch has no Rigidbody component.");
            return;
        }

        if (_objectToLaunch.GetComponent<ObjectToLaunch>() == null)
        {
            Debug.LogError("The object to launch has no ObjectToLaunch component.");
            return;
        }

        rb = _objectToLaunch.GetComponent<Rigidbody>();
        objectToLaunch = _objectToLaunch.GetComponent<ObjectToLaunch>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (inputManager.isAttacking && !objectToLaunch.hasBeenLaunched)
        {
            objectToLaunch.HasBeenLaunched();
            rb.AddForce(Vector3.forward * objectToLaunch.GetLaunchForce() * Time.fixedDeltaTime, ForceMode.Impulse);
            rb.useGravity = true;
            _objectToLaunch.transform.parent = null;
            _objectToLaunch.GetComponent<Collider>().isTrigger = false;
        }
    }
}
