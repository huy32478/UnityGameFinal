using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public int currentWave = 1;
    public int enemiesPerWave = 5;

    public float minX = -3.5f;
    public float maxX = 3.5f;
    public float minY = 2.5f;
    public float maxY = 4.2f;

    public float timeBetweenWaves = 3f;

    private bool spawningWave = false;

    void Start()
    {
        StartCoroutine(SpawnWave());
    }

    void Update()
    {
        if (!spawningWave && GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            currentWave++;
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

            Instantiate(enemyPrefab, spawnPos, Quaternion.Euler(0, 0, 180));

            yield return new WaitForSeconds(0.2f);
        }

        spawningWave = false;
    }
}