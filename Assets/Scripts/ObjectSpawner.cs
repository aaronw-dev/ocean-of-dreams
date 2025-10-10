using UnityEngine;
using System.Collections.Generic;
public class ObjectSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public Vector2 xRange = new Vector2(-50f, 50f);
    public Vector2 yRange = new Vector2(-50f, 50f);
    public float spawnInterval = 5f;

    [Header("Prefabs")]
    public GameObject enemyBoatPrefab;
    public List<GameObject> spawnablePrefabs; // List of spawnable objects (e.g., barrels, crates, etc.)

    [Header("Spawn Heights")]
    public float objectSpawnHeight = 1f;
    public float enemyBoatSpawnHeight = 0.41f;

    [Header("Spawn Probability")]
    [Range(0f, 1f)]
    public float enemyBoatChance = 0.5f; // 50% chance for enemy boat, 50% for random spawnable

    public int maxItems = 10;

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
        float randomX = Random.Range(xRange.x, xRange.y) + transform.position.x;
        float randomY = Random.Range(yRange.x, yRange.y) + transform.position.z;

        bool spawnEnemyBoat = Random.value < enemyBoatChance;

        if (spawnEnemyBoat && enemyBoatPrefab != null)
        {
            Vector3 spawnPosition = new(randomX, enemyBoatSpawnHeight, randomY);
            GameObject spawnedBoat = Instantiate(enemyBoatPrefab, spawnPosition, Quaternion.identity);
            spawnedBoat.GetComponent<AIBoatController>().target = BoatController.global.transform;
        }
        else if (spawnablePrefabs != null && spawnablePrefabs.Count > 0)
        {
            if (FindObjectsByType(typeof(ThrownObject), FindObjectsSortMode.None).Length < maxItems)
            {
                int index = Random.Range(0, spawnablePrefabs.Count);
                GameObject prefabToSpawn = spawnablePrefabs[index];
                if (prefabToSpawn != null)
                {
                    Vector3 spawnPosition = new(randomX, objectSpawnHeight, randomY);
                    GameObject spawnedObject = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
                }
            }
        }
    }

    public void SpawnNow()
    {
        SpawnRandomObject();
    }

    public void SetSpawnInterval(float newInterval)
    {
        spawnInterval = newInterval;
    }
}