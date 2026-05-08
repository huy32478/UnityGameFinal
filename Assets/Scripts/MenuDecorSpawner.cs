using UnityEngine;

public class MenuDecorSpawner : MonoBehaviour
{
    public GameObject[] decorPrefabs;

    public float minSpawnTime = 1.5f;
    public float maxSpawnTime = 4f;

    public float leftX = -5.5f;
    public float rightX = 5.5f;
    public float minY = -3.5f;
    public float maxY = 3.5f;

    void Start()
    {
        Invoke("SpawnDecor", 1f);
    }

    void SpawnDecor()
    {
        if (decorPrefabs.Length == 0) return;

        GameObject prefab = decorPrefabs[Random.Range(0, decorPrefabs.Length)];

        bool spawnFromLeft = Random.value < 0.5f;

        float spawnX = spawnFromLeft ? leftX : rightX;
        float spawnY = Random.Range(minY, maxY);

        Vector3 spawnPos = new Vector3(spawnX, spawnY, 0);

        GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);

        MenuFlyingObject flying = obj.GetComponent<MenuFlyingObject>();
        if (flying == null)
        {
            flying = obj.AddComponent<MenuFlyingObject>();
        }

        float dirX = spawnFromLeft ? 1f : -1f;
        float dirY = Random.Range(-0.15f, 0.15f);

        flying.moveDirection = new Vector3(dirX, dirY, 0);
        flying.speed = Random.Range(1.2f, 2.2f);

        // Nếu là tàu thì bay thẳng, không xoay
        if (prefab.name.Contains("Enemy") || prefab.name.Contains("Ship"))
        {
            flying.rotateSpeed = 0f;

            if (spawnFromLeft)
            {
                obj.transform.rotation = Quaternion.Euler(0, 0, -90);
            }
            else
            {
                obj.transform.rotation = Quaternion.Euler(0, 0, 90);
            }
        }
        else
        {
            // Thiên thạch thì xoay ngẫu nhiên
            flying.rotateSpeed = Random.Range(-25f, 25f);
        }

        float scale = Random.Range(0.2f, 0.35f);
        obj.transform.localScale = new Vector3(scale, scale, 1);

        Invoke("SpawnDecor", Random.Range(minSpawnTime, maxSpawnTime));
    }
}