using UnityEngine;

public class Asteroid : MonoBehaviour
{
    public float fallSpeed = 2f;
    public float rotateSpeed = 80f;
    public int damage = 1;

    public GameObject explosionPrefab;

    private bool isDestroyed = false;

    void Update()
    {
        if (isDestroyed) return;

        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);
    }

    public void DestroyAsteroid()
    {
        if (isDestroyed) return;

        isDestroyed = true;

        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.AddMeteorDestroyed();
        }

        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDestroyed) return;

        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }

            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}