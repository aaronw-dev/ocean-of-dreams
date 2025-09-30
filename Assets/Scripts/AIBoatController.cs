using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AIBoatController : MonoBehaviour
{
    [Header("Proportional Navigation")]
    public BoatController boat;
    public Transform target;
    public float navigationConstant = 3.0f; // Proportional navigation constant (typically 3-5)
    public float maxSteerAngle = 45f; // Maximum steering angle in degrees
    public float minDistance = 1f; // Minimum distance to target before stopping

    [Header("Debug")]
    public bool showDebugInfo = true;

    // Proportional navigation state
    private float lastLOSAngle;
    private float lastTime;
    private bool isInitialized = false;
    private Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Enable AI control on the boat controller
        if (boat != null)
        {
            boat.useAIControl = true;
        }

        // Initialize LOS angle
        if (target != null)
        {
            Vector3 toTarget = target.position - transform.position;
            lastLOSAngle = Mathf.Atan2(toTarget.x, toTarget.z) * Mathf.Rad2Deg;
            lastTime = Time.time;
            isInitialized = true;
        }
    }

    void Update()
    {
        if (boat == null || target == null || !isInitialized) return;

        // Calculate Line of Sight (LOS) vector and angle
        Vector3 toTarget = target.position - transform.position;
        float distance = toTarget.magnitude;

        // Calculate LOS angle in world coordinates (using x,z plane since boat moves in 2D)
        float currentLOSAngle = Mathf.Atan2(toTarget.x, toTarget.z) * Mathf.Rad2Deg;

        // Calculate LOS angle rate (λ̇ - lambda dot)
        float deltaTime = Time.time - lastTime;
        float losAngleRate = 0f;

        if (deltaTime > 0.001f) // Avoid division by very small numbers
        {
            // Handle angle wraparound (-180 to 180)
            float angleDiff = currentLOSAngle - lastLOSAngle;
            if (angleDiff > 180f) angleDiff -= 360f;
            if (angleDiff < -180f) angleDiff += 360f;

            losAngleRate = angleDiff / deltaTime; // degrees per second
        }

        // Get boat's velocity for closing velocity calculation
        Vector3 velocity = rb.linearVelocity;
        Vector3 toTargetNorm = toTarget.normalized;
        float closingVelocity = Vector3.Dot(velocity, toTargetNorm);

        // Proportional Navigation Law: a⊥ = N × Vc × λ̇
        // where N = navigation constant, Vc = closing velocity, λ̇ = LOS angle rate
        float lateralAcceleration = navigationConstant * Mathf.Abs(closingVelocity) * losAngleRate * Mathf.Deg2Rad;

        // Convert lateral acceleration to steering command
        // For boat dynamics: steering angle ≈ atan(lateral_accel / forward_speed)
        float boatSpeed = Mathf.Max(velocity.magnitude, 0.1f);
        float desiredSteerAngle = Mathf.Atan2(lateralAcceleration, boatSpeed) * Mathf.Rad2Deg;

        // Map to boat's coordinate system - boat forward is transform.forward
        Vector3 boatForward = transform.forward;
        float boatHeading = Mathf.Atan2(boatForward.x, boatForward.z) * Mathf.Rad2Deg;

        // Calculate relative steering angle
        float relativeSteerAngle = desiredSteerAngle;

        // Clamp steering command
        float steerCommand = Mathf.Clamp(relativeSteerAngle / maxSteerAngle, -1f, 1f);

        // Throttle control
        float throttleCommand = 1;//CalculateThrottleCommand(distance, toTarget, boatForward);

        // Apply commands
        boat.SetAIInput(steerCommand, throttleCommand);

        Quaternion steerRotation = Quaternion.Euler(0, desiredSteerAngle, 0);
        Vector3 steerDirection = steerRotation * transform.forward;
        Debug.DrawRay(transform.position + Vector3.up * 2, steerDirection.normalized * 5f, Color.red);
        // Debug output
        if (showDebugInfo)
        {
            Debug.Log($"Dist: {distance:F1}, LOS Rate: {losAngleRate:F2}°/s, Closing V: {closingVelocity:F2}, Steer: {steerCommand:F3}, Throttle: {throttleCommand:F3}");
            // Draw a ray in the direction of the desired steer angle
        }

        // Update for next frame
        lastLOSAngle = currentLOSAngle;
        lastTime = Time.time;
    }

    float CalculateThrottleCommand(float distance, Vector3 toTarget, Vector3 forward)
    {
        // Stop if very close to target
        if (distance < minDistance)
        {
            return 0f;
        }

        // Reduce throttle when approaching target
        float distanceThrottle = Mathf.Clamp01(distance / (minDistance * 5f));

        // Reduce throttle when not aligned with target
        Vector3 targetDirection = toTarget.normalized;
        float alignment = Vector3.Dot(forward, targetDirection);
        float alignmentThrottle = Mathf.Clamp01((alignment + 1f) / 2f); // Map from [-1,1] to [0,1]

        // Combine both factors - use positive value since BoatController uses negative multiplier
        return Mathf.Min(distanceThrottle, alignmentThrottle);
    }

    void OnDisable()
    {
        // Disable AI control when this component is disabled
        if (boat != null)
        {
            boat.useAIControl = false;
        }
    }
}
