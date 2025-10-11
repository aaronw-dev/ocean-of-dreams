using UnityEngine;

public class CanvasBillboard : MonoBehaviour
{
    void FixedUpdate()
    {
        if (Camera.main != null)
        {
            transform.LookAt(Camera.main.transform);
            transform.Rotate(0, 180, 0); // Optional: flip if needed
        }
    }
}