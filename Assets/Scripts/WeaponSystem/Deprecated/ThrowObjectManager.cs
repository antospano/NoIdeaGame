using UnityEngine;
using UnityEngine.PlayerLoop;
using System.Collections;

public class ThrowObjectManager : MonoBehaviour
{
    [SerializeField] private PlayerInputManager inputManager;
    [SerializeField] private float waitToDestroy = 5f;
    [SerializeField] private ThrowSliderManager sliderManager;
    [SerializeField] private ObjectSwitchManager switchManager;
    private GameObject objectToThrow;
    private bool canInstantiate = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (inputManager == null || switchManager == null) return;
    }

    // Update is called once per frame
    void Update()
    {
        if (inputManager.isAttacking && canInstantiate)
        {
            objectToThrow = switchManager.objectToThrow;

            StartCoroutine(ThrowObject(objectToThrow, objectToThrow.transform.position, objectToThrow.transform.rotation));
        }
    }

    private IEnumerator ThrowObject(GameObject obj, Vector3 pos, Quaternion rot)
    {
        canInstantiate = false;

        GameObject newObj = Instantiate<GameObject>(obj, pos, rot);
        newObj.tag = "Object";
        ObjectToThrow objComponent = newObj.GetComponent<ObjectToThrow>();

        if (objComponent.getThrowableName() == "Baguette")
        {
            StaleBaguetteManager staleBaguetteManager = newObj.GetComponent<StaleBaguetteManager>();
            staleBaguetteManager.CopyStateFrom(obj.GetComponent<StaleBaguetteManager>());
        }

        Rigidbody newRb = newObj.GetComponent<Rigidbody>();
        newRb.AddForce(Camera.main.transform.forward * objComponent.GetThrowForce() * Time.fixedDeltaTime, ForceMode.Impulse);
        newRb.useGravity = true;
        newObj.GetComponent<Collider>().isTrigger = false;
        Destroy(newObj, waitToDestroy);

        StartCoroutine(sliderManager.FillSlider(objComponent.GetWaitToInstantiate()));

        yield return new WaitForSeconds(objComponent.GetWaitToInstantiate());
        canInstantiate = true;
    }
}
