using UnityEngine;

public class Cannonball : MonoBehaviour
{
    public float damage = 15;
    public GameObject splashPrefab;
    public GameObject explosionPrefab;
    void Update()
    {
        if (transform.position.y < -0.1f)
        {
            GameObject splash = Instantiate(splashPrefab, transform.position, Quaternion.identity);
            splash.transform.position = new(transform.position.x, 0.5f, transform.position.z);
            Destroy(gameObject);
        }
    }
    void OnCollisionEnter(Collision other)
    {
        var root = other.transform.root;
        var boatController = root.GetComponent<BoatController>();
        if (boatController != null)
        {
            boatController.TakeDamage(damage);
            GameObject explosion = Instantiate(explosionPrefab, other.contacts[0].point, Quaternion.identity);
            explosion.transform.rotation = Quaternion.LookRotation(other.contacts[0].normal);
            Destroy(gameObject);
        }
    }
}