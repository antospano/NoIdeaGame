using System.Collections;
using System.IO;
using FishNet.Managing;
using FishNet.Object;
using UnityEngine;

public class WeaponShootManager : NetworkBehaviour
{
    [Header("Components")]
    [SerializeField] private PlayerInputManager inputManager;
    [SerializeField] private ThrowSliderManager sliderManager;
    [SerializeField] private Inventory inventory;
    [SerializeField] private GameObject shell;
    [SerializeField] private Item item;
    [Header("Pellets")]
    [SerializeField] private float spreadHalfAngle = 5f;
    [SerializeField] private int damagePerPellet = 3;
    [SerializeField] private float fireRate = 1.2f;
    [SerializeField] private int pelletCount = 8;
    [SerializeField] private float maxRange = 40f;
    [SerializeField] private float pushForcePerPellet = 30f;
    [Header("Transforms")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Transform muzzleTransform;
    [Header("Layer")]
    [SerializeField] private LayerMask hitMask;
    [Header("Visual")]
    [SerializeField] private TrailRenderer trailRenderer;
    [SerializeField] private float trailSpeed;
    [SerializeField] private float shellExpulsionForce = 3f;
    private bool canShoot = true;
    private Vector3 cameraYOffset = new Vector3(0, 0.05f, 0);
    private bool endedTrail = true;

    public override void OnStartClient()
    {
        canShoot = true;
    }

    void Update()
    {
        Debug.Log("Shoot!");
        if (!IsOwner) return;

        if (inputManager.isAttacking && canShoot && inventory.HasItem(item.id))
        {
            StartCoroutine(Fire());
            inventory.DecreaseItemQuantity(item.id, 1);
        }
    }

    IEnumerator Fire()
    {
        canShoot = false;
        float spreadRadius = Mathf.Tan(spreadHalfAngle * Mathf.Deg2Rad);

        for (int i = 0; i < pelletCount; i++)
        {
            Vector2 offset = Random.insideUnitCircle * spreadRadius;
            Vector3 direction = (cameraTransform.forward + cameraYOffset + cameraTransform.right * offset.x + cameraTransform.up * offset.y).normalized;

            Vector3 endPoint = cameraTransform.position + direction * maxRange;

            if (Physics.Raycast(transform.position, direction, out RaycastHit hit, maxRange, hitMask))
            {
                endPoint = hit.point;

                ZombieHealthManager healthManager = hit.collider.GetComponent<ZombieHealthManager>();

                hit.collider.GetComponent<ZombieMovementManager>().ApplyKnockback(direction.normalized * pushForcePerPellet / 3f);

                if (healthManager != null)
                {
                    GameObject ragdoll = healthManager.DecreaseHealth(damagePerPellet);
                    if (ragdoll != null)
                    {
                        foreach(Rigidbody rb in ragdoll.GetComponentsInChildren<Rigidbody>())
                        {
                            rb.AddForce(direction.normalized * pushForcePerPellet, ForceMode.Impulse);
                        }
                    }
                }
            }

            //SpawnTrail(muzzleTransform.position, endPoint);
            TrailServerRpc(muzzleTransform.position, endPoint);
        }

        ShellServerRpc();
        
        StartCoroutine(sliderManager.FillSlider(1 / fireRate));
        yield return new WaitForSeconds(1 / fireRate);
        canShoot = true;
    }

    [ServerRpc]
    private void TrailServerRpc(Vector3 start, Vector3 end)
    {
        SpawnTrail(start, end);
    }

    [ServerRpc]
    private void ShellServerRpc()
    {
        SpawnShells();
    }

    [ObserversRpc]
    private void SpawnTrail(Vector3 start, Vector3 end)
    {
        if (trailRenderer == null) return;
    
        TrailRenderer trail = Instantiate(trailRenderer, start, Quaternion.identity);

        StartCoroutine(MoveTrail(trail, start, end));
    }

    [ObserversRpc]
    private void SpawnShells()
    {
        for (int i = 0; i < 2; i++)
        {
            GameObject _shell = Instantiate(shell, transform.position, transform.rotation);
            _shell.GetComponent<Rigidbody>().AddForce(transform.forward * shellExpulsionForce, ForceMode.Impulse);
            Destroy(_shell, 3f);
        }
    }

    private IEnumerator MoveTrail(TrailRenderer trail, Vector3 start, Vector3 end)
    {
        endedTrail = false;
        float distance = Vector3.Distance(start, end);
        float duration = distance / trailSpeed;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            trail.transform.position = Vector3.Lerp(start, end, elapsed / duration);
            yield return null;
        }

        trail.transform.position = end;
        Destroy(trail.gameObject, .3f);
        endedTrail = true;
    }
}
