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
    void Start()
    {
        fireParticles = GetComponentInChildren<ParticleSystem>();
        cannonPivot = transform.GetChild(0);
    }
    void Update()
    {
        cannonPivot.localEulerAngles = Vector3.up * Mathf.LerpAngle(cannonPivot.localEulerAngles.y, cannonAngle, Time.deltaTime * cannonLerpSpeed);
    }
    public void Fire()
    {
        fireParticles.Play();
        GameObject cannonBall = Instantiate(cannonBallPrefab, cannonFirer.position, Quaternion.identity);
        cannonBall.transform.position += cannonFirer.forward;
        Rigidbody ballRB = cannonBall.GetComponent<Rigidbody>();
        ballRB.AddForce(cannonFirer.transform.forward * cannonForce, ForceMode.Impulse);
    }
}
