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
    private bool canInstantiate = true;
    public bool hasBeenThrown { get; private set; } = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void OnEnable()
    {
        canInstantiate = true;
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
        if (inputManager.isAttacking && canInstantiate && inventory.HasItem(thrownItem.id))
        {
            StartCoroutine(ThrowObject(objectToThrow, transform.position, transform.rotation));
            inventory.DecreaseItemQuantity(thrownItem.id, 1);
        }
    }

    private IEnumerator ThrowObject(GameObject obj, Vector3 pos, Quaternion rot)
    {
        canInstantiate = false;

        GameObject newObj = Instantiate<GameObject>(obj, pos, rot);
        newObj.tag = "Object";

        if (throwable.name == "Baguette")
        {
            StaleBaguetteManager staleBaguetteManager = newObj.GetComponent<StaleBaguetteManager>();
            staleBaguetteManager.CopyStateFrom(obj.GetComponent<StaleBaguetteManager>());
        }

        Rigidbody newRb = newObj.GetComponent<Rigidbody>();
        newRb.AddForce((Camera.main.transform.forward + new Vector3(0, .12f, 0)) * throwable.throwForce * Time.fixedDeltaTime, ForceMode.Impulse);
        newRb.useGravity = true;
        newObj.GetComponent<Collider>().isTrigger = false;
        Destroy(newObj, waitToDestroy);

        StartCoroutine(sliderManager.FillSlider(throwable.waitToInstantiate));

        yield return new WaitForSeconds(throwable.waitToInstantiate);
        canInstantiate = true;
    }
}
