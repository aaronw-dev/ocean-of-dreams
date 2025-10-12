using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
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
    public Transform boatModel;
    public Animator sinkAnimator;
    public int score = 500;
    public GameObject pausePanel;
    public GameObject gameoverPanel;

    [Header("Boat Functionality")]
    public bool canDrive = true;
    public bool canSteer = true;

    [Header("Stability")]
    public float uprightForce = 500f;
    public float angularDamping = 0.95f;
    public float maxAngularVelocity = 5f;

    [Header("AI Control")]
    public bool useAIControl = false;
    [HideInInspector] public float aiHorizontalInput = 0f;
    [HideInInspector] public float aiVerticalInput = 0f;

    [Header("Health")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;
    public Color maxHealthColor = Color.green;
    public Color minHealthColor = Color.red;
    public float repairDuration = 5f;
    public AudioSource repairAudioSource;
    public AudioClip shieldFinished;
    public GameObject repairBarContainer;
    public Image repairBar;
    private float repairTimer = 0;
    public GameObject cratePrefab;
    public AudioClip[] crashSounds;

    [Header("UI")]
    public Image healthBarImage;
    public float MaxHealth { get => maxHealth; set => maxHealth = value; }
    public float CurrentHealth { get => currentHealth; set => currentHealth = Mathf.Clamp(value, 0, maxHealth); }
    public GameObject splinterParticles;
    Rigidbody rb;
    bool hasSunk;
    public static BoatController global;

    private void Awake()
    {
        if (!useAIControl)
            global = this;
    }
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        repairTimer = repairDuration;
        if (pausePanel)
            pausePanel.SetActive(false);
    }

    void Update()
    {
        float bobHeight = (Mathf.Sin(Time.time * bobFrequency) * bobMagnitude) + bobOffset;
        boatModel.localPosition = new Vector3(0, bobHeight, 0);

        float horizontalInput = GetHorizontalInput();
        float verticalInput = GetVerticalInput();

        if (canDrive)
        {
            rb.linearVelocity += boatAccel * verticalInput * transform.forward;
        }

        rb.linearVelocity *= 1 - dragCoeff * Time.deltaTime;
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, topSpeed);

        if (canSteer)
        {
            sailAngle = Mathf.Lerp(sailAngle, horizontalInput * sailLimit, sailLerpSpeed * Time.deltaTime);
            sailPole.localEulerAngles = new Vector3(-90, sailAngle, 0);
            rb.AddTorque(rb.linearVelocity.magnitude * sailAngle * sailRotationPower * Vector3.up, ForceMode.Acceleration);
        }

        var emission = particles.emission;
        emission.rateOverTime = emissionRateOverVelocity.Evaluate(rb.linearVelocity.magnitude / topSpeed);

        Vector3 currentUp = transform.up;
        Vector3 desiredUp = Vector3.up;

        Vector3 torqueDirection = Vector3.Cross(currentUp, desiredUp);
        rb.AddTorque(torqueDirection * uprightForce, ForceMode.Force);

        rb.angularVelocity *= angularDamping;

        rb.angularVelocity = Vector3.ClampMagnitude(rb.angularVelocity, maxAngularVelocity);

        if (!useAIControl)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (pausePanel.activeSelf)
                    ResumeGame();
                else
                    PauseGame();
            }
            if (currentHealth > 0)
            {
                if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
                {
                    cannonManager.Salvo();
                }
                if (Input.GetKeyDown(KeyCode.R) && currentHealth < maxHealth && ScoreManager.global.GetScore() >= 500)
                {
                    repairAudioSource.Play();
                    repairBarContainer.SetActive(true);
                }
                else if (Input.GetKeyUp(KeyCode.R))
                {
                    repairAudioSource.Stop();
                }

                if (Input.GetKey(KeyCode.R) && ScoreManager.global.GetScore() >= 500)
                    repairTimer -= Time.deltaTime;
                else
                    repairTimer += Time.deltaTime;
            }
            repairTimer = Mathf.Clamp(repairTimer, 0, repairDuration);
            repairBar.fillAmount = 1 - (repairTimer / repairDuration);
            if (repairTimer >= repairDuration)
                repairBarContainer.SetActive(false);
            else if (repairTimer == 0)
            {
                currentHealth += 50;
                ScoreManager.global.AddScore(-500);
                repairTimer = repairDuration;
                AudioManager.global.PlayAudioOneShot(shieldFinished);
                repairAudioSource.Stop();
                repairBarContainer.SetActive(false);
            }
        }
        if (currentHealth <= 0 && !hasSunk)
        {
            hasSunk = true;
            canDrive = false;
            canSteer = false;
            if (directionArrow)
                directionArrow.gameObject.SetActive(false);
            sinkAnimator.Play("sink");
            int crateCount = (int)Mathf.Floor(score / 100f);
            if (gameoverPanel)
                gameoverPanel.SetActive(true);
            for (int i = 0; i < crateCount; i++)
            {
                Vector3 spawnPos = transform.position + Vector3.up * 3f;
                GameObject crate = Instantiate(cratePrefab, spawnPos, Random.rotation);
                Rigidbody crateRb = crate.GetComponent<Rigidbody>();
                FloatingItem item = crate.GetComponent<FloatingItem>();
                item.score = 100;
                if (crateRb != null)
                {
                    Vector3 randomForce = new Vector3(
                        Random.Range(-2f, 2f),
                        Random.Range(4f, 8f),
                        Random.Range(-2f, 2f)
                    );
                    Vector3 randomTorque = Random.insideUnitSphere * 10f;
                    crateRb.AddForce(randomForce, ForceMode.Impulse);
                    crateRb.AddTorque(randomTorque, ForceMode.Impulse);
                }
            }
            if (!useAIControl)
                Time.timeScale = 0;
            StartCoroutine(dieAfterTime());
        }
        healthBarImage.fillAmount = Mathf.Lerp(healthBarImage.fillAmount, currentHealth / maxHealth, Time.deltaTime * 3);
        healthBarImage.color = Color.Lerp(minHealthColor, maxHealthColor, healthBarImage.fillAmount);
    }
    IEnumerator dieAfterTime()
    {
        yield return new WaitForSeconds(15f);
        Destroy(gameObject);
    }
    public void PauseGame()
    {
        if (pausePanel)
            pausePanel.SetActive(true);
        Time.timeScale = 0;
    }
    public void ResumeGame()
    {
        if (pausePanel)
            pausePanel.SetActive(false);
        Time.timeScale = 1;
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
    }
    void OnCollisionEnter(Collision collision)
    {
        Rigidbody otherRb = collision.rigidbody;
        if (otherRb != null)
        {
            repairTimer = repairDuration;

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
                AudioManager.global.PlayAudioOneShot(crashSounds[Random.Range(0, crashSounds.Length - 1)]);
            }
        }
    }
}
