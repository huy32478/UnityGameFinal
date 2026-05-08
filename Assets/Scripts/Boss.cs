using UnityEngine;

public class Boss : MonoBehaviour
{
    public int maxHealth = 30;
    private int currentHealth;

    public float moveSpeed = 1.5f;
    public float minX = -3.2f;
    public float maxX = 3.2f;

    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 1f;
    private float nextFireTime;

    public GameObject explosionPrefab;

    private int direction = 1;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        nextFireTime = Time.time + 1f;
    }

    void Update()
    {
        if (isDead) return;

        transform.position += Vector3.right * direction * moveSpeed * Time.deltaTime;

        if (transform.position.x >= maxX) direction = -1;
        if (transform.position.x <= minX) direction = 1;

        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.AddEnemyKill();
        }

        Destroy(gameObject);
    }
}