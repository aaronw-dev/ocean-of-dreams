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
        SpawnRandomObject();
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

        SpawnableObject selectedObject = SelectObjectByProbability();

        if (selectedObject.prefab == null)
        {
            Debug.LogWarning("Selected spawnable object has no prefab assigned!");
            return;
        }

        float randomX = Random.Range(xRange.x, xRange.y) + transform.position.x;
        float randomZ = Random.Range(yRange.x, yRange.y) + transform.position.z;

        Vector3 spawnPosition = new Vector3(randomX, selectedObject.spawnHeight, randomZ);
        GameObject spawnedObject = Instantiate(selectedObject.prefab, spawnPosition, Quaternion.identity);
        spawnedObject.transform.eulerAngles = Vector3.up * Random.Range(-180f, 180f);

        AIBoatController aiController = spawnedObject.GetComponent<AIBoatController>();
        if (aiController != null && BoatController.global != null)
        {
            aiController.target = BoatController.global.transform;
        }

        Debug.Log($"Spawned {selectedObject.prefab.name} at {spawnPosition}");
    }

    SpawnableObject SelectObjectByProbability()
    {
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

        float randomValue = Random.Range(0f, totalProbability);

        float cumulativeProbability = 0f;
        foreach (var obj in spawnableObjects)
        {
            cumulativeProbability += obj.probability;
            if (randomValue <= cumulativeProbability)
            {
                return obj;
            }
        }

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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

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