using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameObject asteroidPrefab;

    public float minSpawnTime = 3f;
    public float maxSpawnTime = 7f;

    public float minX = -4f;
    public float maxX = 4f;
    public float spawnY = 5.5f;

    void Start()
    {
        Invoke("SpawnAsteroid", Random.Range(minSpawnTime, maxSpawnTime));
    }

    void SpawnAsteroid()
    {
        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, 0);

        Instantiate(asteroidPrefab, spawnPos, Quaternion.identity);

        Invoke("SpawnAsteroid", Random.Range(minSpawnTime, maxSpawnTime));
    }
}