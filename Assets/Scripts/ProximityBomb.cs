using UnityEngine;

[RequireComponent(typeof(AIBoatController))]
public class ProximityBomb : MonoBehaviour
{
    public float detectionRadius = 10f;
    public float damage = 50f;
    public float impactForce = 50f;
    public float detonationDelay = 2f;
    public GameObject explosionPrefab;
    public AudioClip[] explosionSFX;
    public ParticleSystem fuseParticles;
    public AudioClip hissing;

    private AIBoatController aiBoatController;
    private bool detonated = false;
    private bool timerStarted = false;
    private float detonationTimer = 0f;

    void Start()
    {
        aiBoatController = GetComponent<AIBoatController>();
    }

    void Update()
    {
        if (detonated || aiBoatController.target == null)
            return;

        if (!timerStarted)
        {
            float distance = Vector3.Distance(transform.position, aiBoatController.target.position);
            if (distance <= detectionRadius)
            {
                StartDetonationTimer();
            }
        }
        else
        {
            detonationTimer -= Time.deltaTime;
            if (detonationTimer <= 0f)
            {
                Detonate();
            }
        }
    }

    void StartDetonationTimer()
    {
        AudioManager.global.PlayAudioOneShot(hissing);
        timerStarted = true;
        detonationTimer = detonationDelay;

        if (fuseParticles != null)
        {
            fuseParticles.gameObject.SetActive(true);
            fuseParticles.Play();
        }
    }

    void Detonate()
    {
        detonated = true;
        var emission = fuseParticles.emission;
        emission.enabled = false;
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius);
        foreach (var hit in hits)
        {
            var boatController = hit.GetComponentInParent<BoatController>();
            if (boatController != null)
            {
                float distance = Vector3.Distance(transform.position, hit.transform.position);
                float t = Mathf.Clamp01(distance / detectionRadius);
                float distanceDamage = Mathf.Lerp(damage, 0f, t) + 10f;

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
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 1, detectionRadius);
    }
}
