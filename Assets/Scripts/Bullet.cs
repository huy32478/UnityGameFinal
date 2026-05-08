using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 12f;

    void Update()
    {
        transform.position += Vector3.up * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Enemy thường
        if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponentInParent<Enemy>();

            if (enemy != null)
            {
                enemy.Die();
            }

            Destroy(gameObject);
        }

        // Boss
        if (other.CompareTag("Boss"))
        {
            Boss boss = other.GetComponentInParent<Boss>();

            if (boss != null)
            {
                boss.TakeDamage(1);
            }

            Destroy(gameObject);
        }

        // Thiên thạch
        if (other.CompareTag("Asteroid"))
        {
            Asteroid asteroid = other.GetComponentInParent<Asteroid>();

            if (asteroid != null)
            {
                asteroid.DestroyAsteroid();
            }

            Destroy(gameObject);
        }
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}