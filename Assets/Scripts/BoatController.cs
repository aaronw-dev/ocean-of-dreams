using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BoatController : MonoBehaviour
{
    public float sailLerpSpeed;
    public float sailLimit = 45;
    public float sailRotationPower = 0.2f;
    float sailAngle;
    public Transform sailPole;
    public float bobFrequency;
    public float bobMagnitude;
    public float bobOffset;
    public float boatAccel = 0.2f;
    public float dragCoeff = 0.4f;
    public float topSpeed = 5;
    public AnimationCurve emissionRateOverVelocity;
    public ParticleSystem particles;
    public LayerMask groundLayer;
    public Transform directionArrow;
    public CannonCoordination cannonManager;

    [Header("Boat Functionality")]
    public bool canDrive = true;
    public bool canSteer = true;

    [Header("AI Control")]
    public bool useAIControl = false;
    [HideInInspector] public float aiHorizontalInput = 0f;
    [HideInInspector] public float aiVerticalInput = 0f;

    // Health properties
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;

    [Header("UI")]
    public Image healthBarImage;
    public float MaxHealth { get => maxHealth; set => maxHealth = value; }
    public float CurrentHealth { get => currentHealth; set => currentHealth = Mathf.Clamp(value, 0, maxHealth); }
    public GameObject splinterParticles;
    Rigidbody rb;
    public static BoatController global;

    private void Awake()
    {
        if (!useAIControl)
            global = this;
    }
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float bobHeight = (Mathf.Sin(Time.time * bobFrequency) * bobMagnitude) + bobOffset;
        //rb.MovePosition(new Vector3(transform.position.x, bobHeight, transform.position.z));

        float horizontalInput = GetHorizontalInput();
        float verticalInput = GetVerticalInput();

        // Apply drive input only if canDrive is true
        if (canDrive)
        {
            rb.linearVelocity += boatAccel * verticalInput * transform.forward;
        }

        rb.linearVelocity *= 1 - dragCoeff * Time.deltaTime;
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, topSpeed);

        // Apply steering input only if canSteer is true
        if (canSteer)
        {
            sailAngle = Mathf.Lerp(sailAngle, horizontalInput * sailLimit, sailLerpSpeed * Time.deltaTime);
            sailPole.localEulerAngles = new Vector3(-90, sailAngle, 0);
            rb.angularVelocity = rb.linearVelocity.magnitude * sailAngle * sailRotationPower * transform.up;
        }
        var emission = particles.emission;
        emission.rateOverTime = emissionRateOverVelocity.Evaluate(rb.linearVelocity.magnitude / topSpeed);

        if (!useAIControl)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            if (Input.GetMouseButtonDown(0))
            {
                cannonManager.Salvo();
            }
        }
        if (currentHealth <= 0)
        {
            canDrive = false;
            canSteer = false;
        }
    }
    private void FixedUpdate()
    {
        if (!useAIControl)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundLayer))
            {
                Vector3 dir = hit.point - transform.position;
                float angle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
                directionArrow.eulerAngles = Vector3.up * angle;
            }
        }
    }

    float GetHorizontalInput()
    {
        return useAIControl ? aiHorizontalInput : Input.GetAxisRaw("Horizontal");
    }

    float GetVerticalInput()
    {
        return useAIControl ? aiVerticalInput : Input.GetAxisRaw("Vertical");
    }

    public void SetAIInput(float horizontal, float vertical)
    {
        aiHorizontalInput = horizontal;
        aiVerticalInput = vertical;
    }
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        healthBarImage.fillAmount = currentHealth / maxHealth;
    }
    void OnCollisionEnter(Collision collision)
    {
        Rigidbody otherRb = collision.rigidbody;
        if (otherRb != null)
        {
            Vector3 normal = collision.GetContact(0).normal;
            Vector3 contactPoint = collision.GetContact(0).point;

            Vector3 myVelocityAtPoint = rb.GetPointVelocity(contactPoint);
            Vector3 otherVelocityAtPoint = otherRb.GetPointVelocity(contactPoint);

            float mySpeed = Vector3.Dot(myVelocityAtPoint, normal);
            float otherSpeed = Vector3.Dot(otherVelocityAtPoint, -normal);

            // Only take damage if we are the slower one
            if (mySpeed > otherSpeed)
            {
                float relativeVelocity = Mathf.Abs(mySpeed - otherSpeed);
                TakeDamage(relativeVelocity * 4f);
                GameObject splinters = Instantiate(splinterParticles, contactPoint, Quaternion.identity);
                splinters.transform.up = normal;
                if (!useAIControl)
                {
                    CameraShakeManager.global.Shake(0.7f, relativeVelocity * 0.5f);
                }
            }
        }
    }
}
