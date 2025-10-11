using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public Vector2 xRange = new Vector2(-50f, 50f);
    public Vector2 yRange = new Vector2(-50f, 50f);
    public float spawnInterval = 5f;

    [Header("Enemy Boat")]
    public GameObject enemyBoatPrefab;
    public float enemyBoatSpawnHeight = 0.41f;

    private float nextSpawnTime;
    void Start()
    {
        nextSpawnTime = Time.time + spawnInterval;
    }

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnEnemyBoat();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    void SpawnEnemyBoat()
    {
        if (enemyBoatPrefab == null)
        {
            Debug.LogWarning("Enemy boat prefab is not assigned!");
            return;
        }

        // Generate random position within specified ranges
        float randomX = Random.Range(xRange.x, xRange.y) + transform.position.x;
        float randomZ = Random.Range(yRange.x, yRange.y) + transform.position.z;

        // Spawn enemy boat at specified height
        Vector3 spawnPosition = new Vector3(randomX, enemyBoatSpawnHeight, randomZ);
        GameObject spawnedBoat = Instantiate(enemyBoatPrefab, spawnPosition, Quaternion.identity);

        // Set target to player boat if AIBoatController exists
        AIBoatController aiController = spawnedBoat.GetComponent<AIBoatController>();
        if (aiController != null && BoatController.global != null)
        {
            aiController.target = BoatController.global.transform;
        }

        Debug.Log($"Spawned enemy boat at {spawnPosition}");
    }

    public void SpawnNow()
    {
        SpawnEnemyBoat();
    }

    public void SetSpawnInterval(float newInterval)
    {
        spawnInterval = newInterval;
    }

    // Draw gizmo in the editor to visualize spawn area
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 center = new Vector3(
            (xRange.x + xRange.y) / 2f + transform.position.x,
            enemyBoatSpawnHeight,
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