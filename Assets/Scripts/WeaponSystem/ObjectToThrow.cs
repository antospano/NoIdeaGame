using System.Collections;
using UnityEngine;

/// <summary>
/// Every object must have a collider set to 'trigger' and a rigidbody with the 'gravity' turned off.
/// </summary>
public class ObjectToThrow : MonoBehaviour
{
    [SerializeField] private Throwable throwable;
    [SerializeField] private PlayerInputManager inputManager;
    [SerializeField] private ThrowSliderManager sliderManager;
    [SerializeField] private float waitToDestroy = 5f;
    [SerializeField] private GameObject objectToThrow;
    [SerializeField] private Inventory inventory;
    [SerializeField] private Item thrownItem;
    private bool canThrow = true;
    public bool hasBeenThrown { get; private set; } = false;
    private Vector3 cameraYOffset = new Vector3(0, .12f, 0);

    void OnEnable()
    {
        canThrow = true;
    }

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

    void Update()
    {
        if (inputManager.isAttacking && canThrow && inventory.HasItem(thrownItem.id))
        {
            StartCoroutine(ThrowObject(objectToThrow, transform.position, transform.rotation));
            inventory.DecreaseItemQuantity(thrownItem.id, 1);
        }
    }

    private IEnumerator ThrowObject(GameObject obj, Vector3 pos, Quaternion rot)
    {
        canThrow = false;

        GameObject newObj = Instantiate<GameObject>(obj, pos, rot);
        newObj.tag = "Object";

        Rigidbody newRb = newObj.GetComponent<Rigidbody>();
        newRb.AddForce((Camera.main.transform.forward + cameraYOffset).normalized * throwable.throwForce * Time.fixedDeltaTime, ForceMode.Impulse);
        newRb.useGravity = true;
        newObj.GetComponent<Collider>().isTrigger = false;
        Destroy(newObj, waitToDestroy);

        StartCoroutine(sliderManager.FillSlider(throwable.waitToInstantiate));

        yield return new WaitForSeconds(throwable.waitToInstantiate);
        canThrow = true;
    }
}
