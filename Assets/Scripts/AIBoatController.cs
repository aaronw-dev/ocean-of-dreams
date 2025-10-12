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

    private float lastLOSAngle;
    private float lastTime;
    private bool isInitialized = false;
    private Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (boat != null)
        {
            boat.useAIControl = true;
        }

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

        Vector3 toTarget = target.position - transform.position;
        float distance = toTarget.magnitude;

        float currentLOSAngle = Mathf.Atan2(toTarget.x, toTarget.z) * Mathf.Rad2Deg;

        float deltaTime = Time.time - lastTime;
        float losAngleRate = 0f;

        if (deltaTime > 0.001f)
        {
            float angleDiff = currentLOSAngle - lastLOSAngle;
            if (angleDiff > 180f) angleDiff -= 360f;
            if (angleDiff < -180f) angleDiff += 360f;

            losAngleRate = angleDiff / deltaTime;
        }

        Vector3 velocity = rb.linearVelocity;
        Vector3 toTargetNorm = toTarget.normalized;
        float closingVelocity = Vector3.Dot(velocity, toTargetNorm);

        bool movingAwayFromTarget = closingVelocity < 0f;
        Vector3 boatForward = transform.forward;
        float angleToTarget = Vector3.SignedAngle(boatForward, toTargetNorm, Vector3.up);
        bool targetBehind = Mathf.Abs(angleToTarget) > 90f;

        float steerCommand;
        float throttleCommand;

        if (movingAwayFromTarget || targetBehind)
        {
            steerCommand = Mathf.Clamp(angleToTarget / maxSteerAngle, -1f, 1f);

            float alignmentFactor = Mathf.Abs(Vector3.Dot(boatForward, toTargetNorm));
            throttleCommand = Mathf.Lerp(0.3f, 1f, alignmentFactor);
        }
        else
        {
            float lateralAcceleration = navigationConstant * Mathf.Abs(closingVelocity) * losAngleRate * Mathf.Deg2Rad;

            float boatSpeed = Mathf.Max(velocity.magnitude, 0.1f);
            float desiredSteerAngle = Mathf.Atan2(lateralAcceleration, boatSpeed) * Mathf.Rad2Deg;

            float relativeSteerAngle = desiredSteerAngle;

            steerCommand = Mathf.Clamp(relativeSteerAngle / maxSteerAngle, -1f, 1f);

            throttleCommand = 1f;
        }

        boat.SetAIInput(steerCommand, 1);

        Vector3 debugDirection;
        Color debugColor;

        if (movingAwayFromTarget || targetBehind)
        {
            debugDirection = toTargetNorm;
            debugColor = Color.yellow;
        }
        else
        {
            float visualSteerAngle = steerCommand * maxSteerAngle;
            Quaternion steerRotation = Quaternion.Euler(0, visualSteerAngle, 0);
            debugDirection = steerRotation * transform.forward;
            debugColor = Color.red;
        }

        Debug.DrawRay(transform.position + Vector3.up * 2, debugDirection.normalized * 5f, debugColor);

        if (showDebugInfo)
        {
            string mode = (movingAwayFromTarget || targetBehind) ? "REVERSE" : "PRONAV";
            Debug.Log($"Mode: {mode}, Dist: {distance:F1}, LOS Rate: {losAngleRate:F2}°/s, Closing V: {closingVelocity:F2}, Steer: {steerCommand:F3}, Throttle: {throttleCommand:F3}");
        }

        lastLOSAngle = currentLOSAngle;
        lastTime = Time.time;
    }
    void OnDisable()
    {
        if (boat != null)
        {
            boat.useAIControl = false;
        }
    }
}
