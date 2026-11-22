using UnityEngine;

public class ZombieHealthManager : MonoBehaviour
{
    [SerializeField] private float health = 20.0f;
    [SerializeField] private GameObject deathParticle;

    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<ObjectToThrow>() != null)
        {
            health -= other.GetComponent<ObjectToThrow>().GetObjectDamage();
            GameObject particle = Instantiate<GameObject>(deathParticle, transform.position, transform.rotation);
            Destroy(particle, 1f);
            Destroy(other.gameObject);
        }
    }
}
