using UnityEngine;

[RequireComponent(typeof(AIBoatController))]
public class ProximityBomb : MonoBehaviour
{
    public float detectionRadius = 10f;
    public float damage = 50f;
    public float impactForce = 50f;
    public GameObject explosionPrefab;
    public AudioClip[] explosionSFX;

    private AIBoatController aiBoatController;
    private bool detonated = false;

    void Start()
    {
        aiBoatController = GetComponent<AIBoatController>();
    }

    void Update()
    {
        if (detonated || aiBoatController.target == null)
            return;

        float distance = Vector3.Distance(transform.position, aiBoatController.target.position);
        if (distance <= detectionRadius)
        {
            Detonate();
        }
    }

    void Detonate()
    {
        detonated = true;
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius);
        foreach (var hit in hits)
        {
            var boatController = hit.GetComponentInParent<BoatController>();
            if (boatController != null)
            {
                // Calculate distance-based damage
                float distance = Vector3.Distance(transform.position, hit.transform.position);
                float t = Mathf.Clamp01(distance / detectionRadius);
                float distanceDamage = Mathf.Lerp(damage + 20f, 0f, t);

                boatController.TakeDamage(distanceDamage);

                Rigidbody boatRb = hit.GetComponentInParent<Rigidbody>();
                if (boatRb != null)
                {
                    Vector3 direction = (hit.transform.position - transform.position).normalized;
                    Vector3 contactPoint = hit.ClosestPoint(transform.position);
                    boatRb.AddForceAtPosition(direction * impactForce, contactPoint, ForceMode.Impulse);
                    boatRb.AddForceAtPosition(Vector3.up * (impactForce * 0.3f), contactPoint, ForceMode.Impulse);
                }
            }
        }
        AudioManager.global.PlayAudioOneShot(explosionSFX[Random.Range(0, explosionSFX.Length - 1)]);
        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            explosion.transform.forward = Vector3.up;
        }
        GetComponent<BoatController>().TakeDamage(1000);
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 2, detectionRadius);
    }
}
