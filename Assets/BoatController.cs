using System.Reflection.Emit;
using UnityEngine;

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
    public InventoryUI invui;
    public GameObject explosionPrefab; // For thrown objects

    [Header("Boat Functionality")]
    public bool canDrive = true;
    public bool canSteer = true;

    [Header("AI Control")]
    public bool useAIControl = false;
    [HideInInspector] public float aiHorizontalInput = 0f;
    [HideInInspector] public float aiVerticalInput = 0f;

    Rigidbody rb;
    public void PickedUp()
    {
        invui.OnInventoryChanged();
    }
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        GameObject[] onboardPrefabs = Resources.LoadAll<GameObject>("Onboard");
        foreach (Transform child in transform)
        {
            if (child.name.StartsWith("Slot"))
            {
                Debug.Log("Found a slot");
                foreach (GameObject prefab in onboardPrefabs)
                {
                    GameObject instance = Instantiate(prefab, child);
                    instance.transform.localEulerAngles = Vector3.zero;
                    instance.SetActive(false);
                }
            }
        }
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
            rb.linearVelocity += -boatAccel * verticalInput * transform.up;
        }

        rb.linearVelocity *= 1 - dragCoeff;
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, topSpeed);

        // Apply steering input only if canSteer is true
        if (canSteer)
        {
            sailAngle = Mathf.Lerp(sailAngle, horizontalInput * sailLimit, sailLerpSpeed * Time.deltaTime);
            sailPole.localEulerAngles = new Vector3(0, 0, sailAngle);
            rb.angularVelocity = rb.linearVelocity.magnitude * sailAngle * sailRotationPower * Vector3.up;
        }
        var emission = particles.emission;
        emission.rateOverTime = emissionRateOverVelocity.Evaluate(rb.linearVelocity.magnitude / topSpeed);

        if (!useAIControl)
        {
            // Handle throwing deepest child of sailPole with SPACE
            if (Input.GetKeyDown(KeyCode.Space))
            {
                ThrowDeepestSailPoleChild();
            }

            for (int i = 1; i <= 5; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha0 + i))
                {
                    InventoryManager inv = GetComponent<InventoryManager>();
                    if (inv != null && inv.inventory != null && inv.inventory.Count >= i)
                    {
                        throwObject(inv.inventory[i - 1]);
                        inv.inventory.RemoveAt(i - 1);
                        invui.OnInventoryChanged();
                    }
                }
            }
        }
    }
    void throwObject(Cargo item)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Vector3 throwTo;
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100f, groundLayer))
        {
            throwTo = hit.point;
            Debug.Log(throwTo);
            Debug.DrawLine(transform.position, throwTo, Color.red, 1f);
            if (item != null && item.prefab != null)
            {
                Vector3 spawnPos = transform.position + Vector3.up;
                GameObject thrownObj = Instantiate(item.prefab, spawnPos, Quaternion.identity);

                Rigidbody thrownRb = thrownObj.GetComponent<Rigidbody>();
                if (thrownRb != null)
                {
                    Vector3 throwDir = throwTo - transform.position;
                    throwDir.y = 0f;
                    throwDir.Normalize();
                    float horizontalForce = 3f;
                    float verticalForce = 5f;
                    Vector3 force = throwDir * horizontalForce + Vector3.up * verticalForce;
                    force += rb.linearVelocity;
                    thrownRb.AddForce(force, ForceMode.Impulse);
                }
            }
        }
        else
        {
            Debug.Log("Off screen.");
        }
    }

    void ThrowDeepestSailPoleChild()
    {
        if (sailPole == null) return;

        // Find the deepest child of sailPole
        Transform deepestChild = FindDeepestChild(sailPole);

        if (deepestChild == null || deepestChild == sailPole)
        {
            Debug.Log("No child found to throw from sailPole");
            return;
        }

        // Get throw target using raycast (same as throwObject method)
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Vector3 throwTo;
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f, groundLayer))
        {
            throwTo = hit.point;
            Debug.Log("Throwing sailPole child to: " + throwTo);
            Debug.DrawLine(transform.position, throwTo, Color.blue, 1f);

            // Check for specific grandchild names and disable functionality
            CheckForSailComponents(deepestChild);

            // Unparent the deepest child
            deepestChild.SetParent(null);
            deepestChild.GetComponent<Collider>().enabled = true;
            // Add rigidbody if it doesn't exist
            Rigidbody childRb = deepestChild.GetComponent<Rigidbody>();
            if (childRb == null)
            {
                childRb = deepestChild.gameObject.AddComponent<Rigidbody>();
            }

            // Add ThrownObject component with specified parameters
            ThrownObject thrownComponent = deepestChild.GetComponent<ThrownObject>();
            if (thrownComponent == null)
            {
                thrownComponent = deepestChild.gameObject.AddComponent<ThrownObject>();
            }

            // Set ThrownObject properties as specified
            thrownComponent.landingThresholdY = 0.5f;
            thrownComponent.bobAmplitude = 0.2f;
            thrownComponent.bobFrequency = 2f;
            thrownComponent.explosionPrefab = explosionPrefab;
            thrownComponent.type = null; // No type as requested

            // Apply same throwing forces as cargo
            Vector3 throwDir = throwTo - transform.position;
            throwDir.y = 0f;
            throwDir.Normalize();
            float horizontalForce = 3f;
            float verticalForce = 5f;
            Vector3 force = throwDir * horizontalForce + Vector3.up * verticalForce;
            force += rb.linearVelocity;
            childRb.AddForce(force, ForceMode.Impulse);
        }
        else
        {
            Debug.Log("Off screen - cannot throw sailPole child.");
        }
    }

    Transform FindDeepestChild(Transform parent)
    {
        Transform deepest = null;
        int maxDepth = -1;

        FindDeepestChildRecursive(parent, 0, ref deepest, ref maxDepth);

        return deepest;
    }

    void FindDeepestChildRecursive(Transform current, int currentDepth, ref Transform deepest, ref int maxDepth)
    {
        // If this is a leaf node (no children) and deeper than previous deepest
        if (current.childCount == 0 && currentDepth > maxDepth)
        {
            deepest = current;
            maxDepth = currentDepth;
        }

        // Recursively check all children
        for (int i = 0; i < current.childCount; i++)
        {
            FindDeepestChildRecursive(current.GetChild(i), currentDepth + 1, ref deepest, ref maxDepth);
        }
    }

    void CheckForSailComponents(Transform thrownObject)
    {
        // Check if the thrown object itself has the specific names
        if (thrownObject.name == "sail_front")
        {
            canSteer = false;
            Debug.Log("Steering disabled - sail_front was thrown!");
        }
        else if (thrownObject.name == "sail_rear")
        {
            canDrive = false;
            Debug.Log("Drive disabled - sail_rear was thrown!");
        }

        // Also check all children recursively for these names
        CheckSailComponentsRecursive(thrownObject);
    }

    void CheckSailComponentsRecursive(Transform current)
    {
        // Check current object
        if (current.name == "sail_front")
        {
            canSteer = false;
            Debug.Log("Steering disabled - sail_front was thrown!");
        }
        else if (current.name == "sail_rear")
        {
            canDrive = false;
            Debug.Log("Drive disabled - sail_rear was thrown!");
        }

        // Check all children
        for (int i = 0; i < current.childCount; i++)
        {
            CheckSailComponentsRecursive(current.GetChild(i));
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
}
