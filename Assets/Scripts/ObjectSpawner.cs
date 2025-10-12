using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public struct SpawnableObject
{
    public GameObject prefab;
    [Range(0f, 1f)]
    public float probability;
    public float spawnHeight;
}

public class ObjectSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public Vector2 xRange = new Vector2(-50f, 50f);
    public Vector2 yRange = new Vector2(-50f, 50f);
    public float spawnInterval = 5f;

    [Header("Spawnable Objects")]
    public List<SpawnableObject> spawnableObjects = new List<SpawnableObject>();

    private float nextSpawnTime;
    void Start()
    {
        nextSpawnTime = Time.time + spawnInterval;
    }

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnRandomObject();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    void SpawnRandomObject()
    {
        if (spawnableObjects == null || spawnableObjects.Count == 0)
        {
            Debug.LogWarning("No spawnable objects configured!");
            return;
        }

        // Select object based on probability
        SpawnableObject selectedObject = SelectObjectByProbability();

        if (selectedObject.prefab == null)
        {
            Debug.LogWarning("Selected spawnable object has no prefab assigned!");
            return;
        }

        // Generate random position within specified ranges
        float randomX = Random.Range(xRange.x, xRange.y) + transform.position.x;
        float randomZ = Random.Range(yRange.x, yRange.y) + transform.position.z;

        // Spawn object at specified height
        Vector3 spawnPosition = new Vector3(randomX, selectedObject.spawnHeight, randomZ);
        GameObject spawnedObject = Instantiate(selectedObject.prefab, spawnPosition, Quaternion.identity);

        // Set target to player boat if it's an AI boat
        AIBoatController aiController = spawnedObject.GetComponent<AIBoatController>();
        if (aiController != null && BoatController.global != null)
        {
            aiController.target = BoatController.global.transform;
        }

        Debug.Log($"Spawned {selectedObject.prefab.name} at {spawnPosition}");
    }

    SpawnableObject SelectObjectByProbability()
    {
        // Calculate total probability
        float totalProbability = 0f;
        foreach (var obj in spawnableObjects)
        {
            totalProbability += obj.probability;
        }

        if (totalProbability <= 0f)
        {
            Debug.LogWarning("Total probability is 0 or negative! Returning first object.");
            return spawnableObjects[0];
        }

        // Generate random value within total probability range
        float randomValue = Random.Range(0f, totalProbability);

        // Select object based on cumulative probability
        float cumulativeProbability = 0f;
        foreach (var obj in spawnableObjects)
        {
            cumulativeProbability += obj.probability;
            if (randomValue <= cumulativeProbability)
            {
                return obj;
            }
        }

        // Fallback (should never reach here)
        return spawnableObjects[spawnableObjects.Count - 1];
    }

    public void SpawnNow()
    {
        SpawnRandomObject();
    }

    public void SetSpawnInterval(float newInterval)
    {
        spawnInterval = newInterval;
    }

    // Draw gizmo in the editor to visualize spawn area
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        // Use average height of all spawnable objects, or default height
        float averageHeight = 0.5f;
        if (spawnableObjects != null && spawnableObjects.Count > 0)
        {
            float totalHeight = 0f;
            foreach (var obj in spawnableObjects)
            {
                totalHeight += obj.spawnHeight;
            }
            averageHeight = totalHeight / spawnableObjects.Count;
        }

        Vector3 center = new Vector3(
            (xRange.x + xRange.y) / 2f + transform.position.x,
            averageHeight,
            (yRange.x + yRange.y) / 2f + transform.position.z
        );
        Vector3 size = new Vector3(
            Mathf.Abs(xRange.y - xRange.x),
            0.1f,
            Mathf.Abs(yRange.y - yRange.x)
        );
        Gizmos.DrawWireCube(center, size);
    }
}