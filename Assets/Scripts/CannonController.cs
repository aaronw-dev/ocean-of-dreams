using UnityEngine;

public class CannonController : MonoBehaviour
{
    public float cannonForce;
    public GameObject cannonBallPrefab;
    public Transform cannonFirer;
    [Range(0, 45)]
    public float cannonAngle;
    ParticleSystem fireParticles;
    float cannonLerpSpeed = 5;
    private Transform cannonPivot;

    public float fireCooldown = 2f; // Time in seconds between shots
    public float fireTimer = 0f;

    void Start()
    {
        fireParticles = GetComponentInChildren<ParticleSystem>();
        cannonPivot = transform.GetChild(0);
        fireTimer = fireCooldown;
    }
    void Update()
    {
        cannonPivot.localEulerAngles = Vector3.up * Mathf.LerpAngle(cannonPivot.localEulerAngles.y, cannonAngle, Time.deltaTime * cannonLerpSpeed);

        // Tick the timer
        if (fireTimer < fireCooldown)
            fireTimer += Time.deltaTime;
    }
    public void Fire()
    {
        fireParticles.Play();
        GameObject cannonBall = Instantiate(cannonBallPrefab, cannonFirer.position, Quaternion.identity);
        cannonBall.transform.position += cannonFirer.forward;
        Rigidbody ballRB = cannonBall.GetComponent<Rigidbody>();
        ballRB.AddForce(cannonFirer.transform.forward * cannonForce, ForceMode.Impulse);

        fireTimer = 0f; // Reset timer after firing
    }
}
