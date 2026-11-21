using UnityEngine;
using UnityEngine.PlayerLoop;
using System.Collections;

public class ThrowObjectManager : MonoBehaviour
{
    [SerializeField] private PlayerInputManager inputManager;
    [SerializeField] private GameObject _objectToLaunch;
    [SerializeField] private float waitToInstantiate = .4f;
    [SerializeField] private float waitToDestroy = 5f;
    [SerializeField] private ThrowSliderManager sliderManager;
    private Rigidbody rb;
    private ObjectToLaunch objectToLaunch;
    private bool canInstantiate = true;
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
    void Update()
    {
        if (inputManager.isAttacking && canInstantiate)
        {
            StartCoroutine(ThrowObject(_objectToLaunch, objectToLaunch.transform.position, objectToLaunch.transform.rotation));
        }
    }

    private IEnumerator ThrowObject(GameObject obj, Vector3 pos, Quaternion rot)
    {
        canInstantiate = false;

        GameObject newObj = Instantiate<GameObject>(obj, pos, rot);
        Rigidbody newRb = newObj.GetComponent<Rigidbody>();
        newRb.AddForce(Camera.main.transform.forward * objectToLaunch.GetLaunchForce() * Time.fixedDeltaTime, ForceMode.Impulse);
        newRb.useGravity = true;
        newObj.GetComponent<Collider>().isTrigger = false;
        Destroy(newObj, waitToDestroy);

        StartCoroutine(sliderManager.FillSlider(waitToInstantiate));

        yield return new WaitForSeconds(waitToInstantiate);
        canInstantiate = true;
    }
}
