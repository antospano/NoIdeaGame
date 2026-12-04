using FishNet.Object;
using UnityEngine;

public class ZombieHealthManager : NetworkBehaviour
{
    [SerializeField] private float health = 20.0f;
    [SerializeField] private GameObject deathParticle;
    [SerializeField] private GameObject ragdoll;

    private bool isDead = false;

    void OnTriggerEnter(Collider other)
    {
        if (other == null || !other.CompareTag("Object")) return;

        ThrowableDamage throwableDamage = other.GetComponent<ThrowableDamage>();
        Destroy(other.gameObject);

        // Only the server processes damage and death
        if (!IsServerInitialized || isDead || throwableDamage == null) return;

        Vector3 knockback = transform.forward * (-throwableDamage.pushForce / 2f);
        GetComponent<ZombieMovementManager>().ApplyKnockback(knockback);

        Vector3 deathForce = transform.forward * -throwableDamage.pushForce;
        ApplyDamageOnServer(throwableDamage.damage, deathForce);
    }

    // Called by WeaponShootManager on the owning client (or directly on server)
    public GameObject DecreaseHealth(int amount, Vector3 deathPushForce = default)
    {
        if (IsServerInitialized)
            ApplyDamageOnServer(amount, deathPushForce);
        else
            DecreaseHealthServerRpc(amount, deathPushForce);

        // Ragdoll spawns via ObserversRpc for everyone; returning null keeps WeaponShootManager safe
        return null;
    }

    [ServerRpc(RequireOwnership = false)]
    private void DecreaseHealthServerRpc(int amount, Vector3 deathPushForce)
    {
        ApplyDamageOnServer(amount, deathPushForce);
    }

    private void ApplyDamageOnServer(float amount, Vector3 deathPushForce)
    {
        if (isDead) return;

        health -= amount;
        SpawnHitParticleObserversRpc();

        if (health <= 0f)
        {
            isDead = true;
            SpawnRagdollObserversRpc(transform.position, transform.rotation, deathPushForce);
            Despawn(); // Cleanly removes the zombie across all clients
        }
    }

    [ObserversRpc]
    private void SpawnHitParticleObserversRpc()
    {
        if (deathParticle == null) return;
        GameObject particle = Instantiate(deathParticle, transform.position, transform.rotation);
        Destroy(particle, 1f);
    }

    [ObserversRpc]
    private void SpawnRagdollObserversRpc(Vector3 pos, Quaternion rot, Vector3 pushForce)
    {
        if (ragdoll == null) return;

        GameObject ragdollInstance = Instantiate(ragdoll, pos, rot);
        if (pushForce != Vector3.zero)
        {
            foreach (Rigidbody rb in ragdollInstance.GetComponentsInChildren<Rigidbody>())
            {
                rb.AddForce(pushForce, ForceMode.Impulse);
            }
        }
        Destroy(ragdollInstance, 5f);
    }
}