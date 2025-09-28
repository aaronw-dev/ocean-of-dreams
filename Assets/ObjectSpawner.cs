using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public Vector2 xRange = new Vector2(-50f, 50f);
    public Vector2 yRange = new Vector2(-50f, 50f);
    public float spawnInterval = 5f;

    [Header("Prefabs")]
    public GameObject barrelPrefab;
    public GameObject enemyBoatPrefab;

    [Header("Spawn Heights")]
    public float barrelSpawnHeight = 1f;
    public float enemyBoatSpawnHeight = 0.41f;

    [Header("Spawn Probability")]
    [Range(0f, 1f)]
    public float enemyBoatChance = 0.5f; // 50% chance for enemy boat, 50% for barrel

    private float nextSpawnTime;
    public Transform playerTransform;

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
        // Generate random position within specified ranges
        float randomX = Random.Range(xRange.x, xRange.y);
        float randomY = Random.Range(yRange.x, yRange.y);

        // Decide what to spawn based on probability
        bool spawnEnemyBoat = Random.value < enemyBoatChance;

        if (spawnEnemyBoat && enemyBoatPrefab != null)
        {
            // Spawn enemy boat at y = 0.41
            Vector3 spawnPosition = new Vector3(randomX, enemyBoatSpawnHeight, randomY);
            GameObject spawnedBoat = Instantiate(enemyBoatPrefab, spawnPosition, Quaternion.Euler(-90, 0, 0));
            spawnedBoat.GetComponent<AIBoatController>().target = playerTransform;
            Debug.Log($"Spawned enemy boat at {spawnPosition}");
        }
        else if (barrelPrefab != null)
        {
            // Spawn barrel at y = 1
            Vector3 spawnPosition = new Vector3(randomX, barrelSpawnHeight, randomY);
            GameObject spawnedBarrel = Instantiate(barrelPrefab, spawnPosition, Quaternion.identity);
            Debug.Log($"Spawned barrel at {spawnPosition}");
        }
        else
        {
            Debug.LogWarning("Missing prefab references for spawning!");
        }
    }

    // Optional: Method to manually trigger spawn (for testing)
    public void SpawnNow()
    {
        SpawnRandomObject();
    }

    // Optional: Method to change spawn interval during runtime
    public void SetSpawnInterval(float newInterval)
    {
        spawnInterval = newInterval;
    }
}