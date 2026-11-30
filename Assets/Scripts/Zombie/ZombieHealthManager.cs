using UnityEngine;

public class ZombieHealthManager : MonoBehaviour
{
    [SerializeField] private float health = 20.0f;
    [SerializeField] private GameObject deathParticle;
    [SerializeField] private GameObject ragdoll;

    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            Destroy(Instantiate<GameObject>(ragdoll, transform.position, transform.rotation), 10);
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        ObjectToThrow _other = other.GetComponent<ObjectToThrow>();
        if (_other != null && _other.tag == "Object")
        {
            //health -= other.GetComponent<ObjectToThrow>().GetObjectDamage();

            GameObject particle = Instantiate<GameObject>(deathParticle, transform.position, transform.rotation);
            Destroy(particle, 1f);
            Destroy(other.gameObject);
        }
    }
}
