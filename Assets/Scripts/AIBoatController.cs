using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AIBoatController : MonoBehaviour
{
    [Header("Proportional Navigation")]
    public BoatController boat;
    public Transform target;
    public float navigationConstant = 3.0f;
    public float maxSteerAngle = 45f;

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

        // Check if we're moving away from target (reverse direction case)
        bool movingAwayFromTarget = closingVelocity < 0f;
        Vector3 boatForward = transform.forward;
        float angleToTarget = Vector3.SignedAngle(boatForward, toTargetNorm, Vector3.up);
        bool targetBehind = Mathf.Abs(angleToTarget) > 90f;

        float steerCommand;
        float throttleCommand;

        if (movingAwayFromTarget || targetBehind)
        {
            // Reverse direction case: Use simple steering toward target
            // This handles cases where boat has overshot or needs to turn around
            steerCommand = Mathf.Clamp(angleToTarget / maxSteerAngle, -1f, 1f);

            // Reduce throttle when turning around to avoid overshooting again
            float alignmentFactor = Mathf.Abs(Vector3.Dot(boatForward, toTargetNorm));
            throttleCommand = Mathf.Lerp(0.3f, 1f, alignmentFactor);
        }
        else
        {
            // Forward approach case: Use proportional navigation
            // Proportional Navigation Law: a⊥ = N × Vc × λ̇
            // where N = navigation constant, Vc = closing velocity, λ̇ = LOS angle rate
            float lateralAcceleration = navigationConstant * Mathf.Abs(closingVelocity) * losAngleRate * Mathf.Deg2Rad;

            // Convert lateral acceleration to steering command
            // For boat dynamics: steering angle ≈ atan(lateral_accel / forward_speed)
            float boatSpeed = Mathf.Max(velocity.magnitude, 0.1f);
            float desiredSteerAngle = Mathf.Atan2(lateralAcceleration, boatSpeed) * Mathf.Rad2Deg;

            // Calculate relative steering angle
            float relativeSteerAngle = desiredSteerAngle;

            // Clamp steering command
            steerCommand = Mathf.Clamp(relativeSteerAngle / maxSteerAngle, -1f, 1f);

            // Full throttle when using proportional navigation
            throttleCommand = 1f;
        }

        // Apply commands
        // boat.SetAIInput(steerCommand, throttleCommand);
        boat.SetAIInput(steerCommand, 1);

        // Debug visualization
        Vector3 debugDirection;
        Color debugColor;

        if (movingAwayFromTarget || targetBehind)
        {
            // Show direct path to target when turning around
            debugDirection = toTargetNorm;
            debugColor = Color.yellow; // Yellow for reverse/turning behavior
        }
        else
        {
            // Show steering direction for proportional navigation
            float visualSteerAngle = steerCommand * maxSteerAngle;
            Quaternion steerRotation = Quaternion.Euler(0, visualSteerAngle, 0);
            debugDirection = steerRotation * transform.forward;
            debugColor = Color.red; // Red for normal navigation
        }

        Debug.DrawRay(transform.position + Vector3.up * 2, debugDirection.normalized * 5f, debugColor);

        // Debug output
        if (showDebugInfo)
        {
            string mode = (movingAwayFromTarget || targetBehind) ? "REVERSE" : "PRONAV";
            Debug.Log($"Mode: {mode}, Dist: {distance:F1}, LOS Rate: {losAngleRate:F2}°/s, Closing V: {closingVelocity:F2}, Steer: {steerCommand:F3}, Throttle: {throttleCommand:F3}");
        }

        // Update for next frame
        lastLOSAngle = currentLOSAngle;
        lastTime = Time.time;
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
