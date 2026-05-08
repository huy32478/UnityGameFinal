using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject enemyShip2Prefab;

    // Boss
    public GameObject bossPrefab;

    public int currentWave = 1;
    public int enemiesPerWave = 5;

    public float minX = -3.5f;
    public float maxX = 3.5f;
    public float minY = 2.5f;
    public float maxY = 4.2f;

    public float timeBetweenWaves = 3f;

    private bool spawningWave = false;
    private bool bossWaveActive = false;

    void Start()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.SetWave(currentWave);
        }

        StartCoroutine(SpawnWave());
    }

    void Update()
    {
        // Nếu đang là wave boss
        if (bossWaveActive)
        {
            if (GameObject.FindGameObjectsWithTag("Boss").Length == 0)
            {
                bossWaveActive = false;

                currentWave++;

                if (GameManager.instance != null)
                {
                    GameManager.instance.SetWave(currentWave);
                }

                StartCoroutine(SpawnWave());
            }

            return;
        }

        // Wave thường
        if (!spawningWave && GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            currentWave++;

            // Wave 10 = Boss
            if (currentWave == 10)
            {
                SpawnBoss();
                return;
            }

            enemiesPerWave += 2;

            if (GameManager.instance != null)
            {
                GameManager.instance.SetWave(currentWave);
            }

            StartCoroutine(SpawnWave());
        }
    }

    IEnumerator SpawnWave()
    {
        spawningWave = true;

        yield return new WaitForSeconds(timeBetweenWaves);

        for (int i = 0; i < enemiesPerWave; i++)
        {
            float randomX = Random.Range(minX, maxX);
            float randomY = Random.Range(minY, maxY);

            Vector3 spawnPos = new Vector3(randomX, randomY, 0);

            GameObject enemyToSpawn;

            if (Random.value < 0.7f)
            {
                enemyToSpawn = enemyPrefab;
            }
            else
            {
                enemyToSpawn = enemyShip2Prefab;
            }

            Instantiate(enemyToSpawn, spawnPos, Quaternion.Euler(0, 0, 180));

            yield return new WaitForSeconds(0.2f);
        }

        spawningWave = false;
    }

    void SpawnBoss()
    {
        bossWaveActive = true;

        if (GameManager.instance != null)
        {
            GameManager.instance.SetWave(currentWave);
        }

        Vector3 bossPos = new Vector3(0, 3.5f, 0);

        Instantiate(bossPrefab, bossPos, Quaternion.Euler(0, 0, 180));
    }
}