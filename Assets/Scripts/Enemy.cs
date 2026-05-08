using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float changeDirectionTime = 1.2f;

    public float minX = -3.5f;
    public float maxX = 3.5f;
    public float minY = 1.5f;
    public float maxY = 4.2f;

    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 2f;

    // Explosion
    public GameObject explosionPrefab;

    private Vector3 moveDirection;
    private float nextChangeTime;
    private float nextFireTime;

    private bool isDead = false;

    void Start()
    {
        PickNewDirection();
        nextFireTime = Time.time + Random.Range(0.5f, 2f);
    }

    void Update()
    {
        if (isDead) return;

        transform.position += moveDirection * moveSpeed * Time.deltaTime;

        Vector3 pos = transform.position;

        if (pos.x < minX || pos.x > maxX || pos.y < minY || pos.y > maxY)
        {
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            pos.y = Mathf.Clamp(pos.y, minY, maxY);
            transform.position = pos;
            PickNewDirection();
        }

        if (Time.time >= nextChangeTime)
        {
            PickNewDirection();
        }

        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void PickNewDirection()
    {
        moveDirection = new Vector3(
            Random.Range(-1f, 1f),
            Random.Range(-0.5f, 0.5f),
            0
        ).normalized;

        nextChangeTime = Time.time + changeDirectionTime;
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;

        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }

        ItemDrop drop = GetComponent<ItemDrop>();
        if (drop != null)
        {
            drop.DropItem();
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.AddEnemyKill();
        }

        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}