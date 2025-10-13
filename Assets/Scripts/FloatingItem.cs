using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FloatingItem : MonoBehaviour
{
    public float waterLevel = 0f;
    public float buoyancyForce = 5f;
    public float velocityDamping = 0.95f;
    public float angularDamping = 0.5f;
    public int score;
    private Rigidbody rb;
    public AudioClip[] splashSFX;
    bool enteredWater;

    public AudioClip[] crateSounds;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (transform.position.y < waterLevel)
        {
            if (!enteredWater)
            {
                AudioManager.global.PlayAudioOneShot(splashSFX[Random.Range(0, splashSFX.Length - 1)], 0.5f);
                enteredWater = true;
                rb.linearVelocity *= 0.4f;
            }
            float depth = waterLevel - transform.position.y;
            rb.AddForce(Vector3.up * buoyancyForce * depth, ForceMode.Force);
            rb.linearVelocity *= 1 - velocityDamping * Time.deltaTime;
            rb.angularVelocity *= 1 - angularDamping * Time.deltaTime;
        }
    }
    void OnTriggerEnter(Collider other)
    {
        var boatController = other.transform.root.GetComponent<BoatController>();
        if (boatController != null && !boatController.useAIControl)
        {
            ScoreManager.global.AddScore(score);
            AudioManager.global.PlayAudioOneShot(crateSounds[Random.Range(0, crateSounds.Length - 1)]);
            Destroy(gameObject);
        }
    }
}
