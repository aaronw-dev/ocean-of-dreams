using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ThrownObject : MonoBehaviour
{
    public Cargo type;
    public bool hasLanded = false;
    public float landingThresholdY = 0.5f;
    public float bobAmplitude = 0.1f;
    public float bobFrequency = 2f;
    public float suicideRange = 25f;
    private Rigidbody rb;
    private float landedY;
    private float landedTime;
    public GameObject explosionPrefab;
    public GameObject splashPrefab;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!hasLanded && transform.position.y < landingThresholdY)
        {
            hasLanded = true;
            if (rb != null)
            {
                rb.isKinematic = true;
            }
            Instantiate(splashPrefab, transform.position, Quaternion.Euler(-90, 0, 0));
            landedY = transform.position.y;
            landedTime = Time.time;
        }

        if (hasLanded)
        {
            float bobOffset = Mathf.Sin((Time.time - landedTime) * bobFrequency) * bobAmplitude;
            Vector3 pos = transform.position;
            pos.y = landedY + bobOffset;
            transform.position = pos;
        }
        if (Vector3.Distance(transform.position, BoatController.global.transform.position) > suicideRange)
        {
            Destroy(gameObject);
        }
    }


    void OnTriggerEnter(Collider collision)
    {
        GameObject other = collision.gameObject;

        // If collided with Player
        if (other.CompareTag("Player"))
        {
            InventoryManager inv = other.GetComponent<InventoryManager>();
            if (inv != null && type)
            {
                if (inv.AddCargoToInventory(type))
                {
                    other.GetComponent<BoatController>().RefreshInventory();
                    Destroy(gameObject);
                }
            }
            // else: ignore if inventory full
        }
        // If collided with AI Boat
        else if (other.GetComponent<AIBoatController>() != null)
        {
            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.Euler(-90, 0, 0));
            }
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}