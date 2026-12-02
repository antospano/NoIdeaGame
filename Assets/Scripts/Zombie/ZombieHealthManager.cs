using UnityEngine;

public class ZombieHealthManager : MonoBehaviour
{
    [SerializeField] private float health = 20.0f;
    [SerializeField] private GameObject deathParticle;
    [SerializeField] private GameObject ragdoll;
    private GameObject ragdollInstance = null;

    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            //ragdollInstance = Instantiate<GameObject>(ragdoll, transform.position, transform.rotation);

            //obj.GetComponent<Rigidbody>().AddForce(transform.forward * -600, ForceMode.Impulse);
            Destroy(ragdollInstance, 5f);
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other != null && other.tag == "Object")
        {
            ThrowableDamage throwableDamage = other.GetComponent<ThrowableDamage>();
            health -= throwableDamage.damage;

            GetComponent<ZombieMovementManager>().ApplyKnockback(transform.forward * -throwableDamage.pushForce / 2f);

            GameObject particle = Instantiate<GameObject>(deathParticle, transform.position, transform.rotation);
            Destroy(particle, 1f);
            Destroy(other.gameObject);

            if (health <= 0)
            {
                ragdollInstance = Instantiate<GameObject>(ragdoll, transform.position, transform.rotation);

                foreach(Rigidbody rb in ragdollInstance.GetComponentsInChildren<Rigidbody>())
                {
                    rb.AddForce(transform.forward * -throwableDamage.pushForce, ForceMode.Impulse);
                }
            }
        }
    }

    public GameObject DecreaseHealth(int amount)
    {
        health -= amount;
        GameObject particle = Instantiate<GameObject>(deathParticle, transform.position, transform.rotation);
        Destroy(particle, 1f);

        if (health <= 0 && ragdollInstance == null)
        {
            return ragdollInstance = Instantiate<GameObject>(ragdoll, transform.position, transform.rotation);
        }

        return null;
    }
}
