using System.Collections;
using FishNet.Object;
using UnityEngine;

/// <summary>
/// Every object must have a collider set to 'trigger' and a rigidbody with the 'gravity' turned off.
/// </summary>
public class ObjectToThrow : NetworkBehaviour
{
    [SerializeField] private Throwable throwable;
    [SerializeField] private PlayerInputManager inputManager;
    [SerializeField] private ThrowSliderManager sliderManager;
    [SerializeField] private float waitToDestroy = 5f;
    [SerializeField] private GameObject objectToThrow;
    [SerializeField] private Inventory inventory;
    [SerializeField] private Item thrownItem;
    [SerializeField] private Camera mainCamera;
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
        if (!IsOwner) return;

        if (inputManager.isAttacking && canThrow && inventory.HasItem(thrownItem.id))
        {
            canThrow = false;
            Vector3 dir = (mainCamera.transform.forward + cameraYOffset).normalized;
            ThrowServerRpc(transform.position, transform.rotation, dir);
        }
    }

    [ServerRpc]
    private void ThrowServerRpc(Vector3 pos, Quaternion rot, Vector3 dir)
    {
        ThrowObserversRpc(pos, rot, dir);
    }

    [ObserversRpc]
    private void ThrowObserversRpc(Vector3 pos, Quaternion rot, Vector3 dir)
    {
        GameObject newObj = Instantiate<GameObject>(objectToThrow, pos, rot);
        newObj.tag = "Object";

        Rigidbody newRb = newObj.GetComponent<Rigidbody>();
        newRb.AddForce(dir * throwable.throwForce * Time.fixedDeltaTime, ForceMode.Impulse);
        newRb.useGravity = true;
        newObj.GetComponent<Collider>().isTrigger = false;
        Destroy(newObj, waitToDestroy);

        if (IsOwner)
        {
            StartCoroutine(sliderManager.FillSlider(throwable.waitToInstantiate));
            StartCoroutine(Delay());
        }
    }

    private IEnumerator Delay()
    {
        yield return new WaitForSeconds(throwable.waitToInstantiate);
        canThrow = true;
    }
}
