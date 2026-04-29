using UnityEngine;

public class Item : MonoBehaviour
{
    public enum ItemType
    {
        Health,
        WeaponUpgrade
    }

    public ItemType itemType;
    public float fallSpeed = 2.5f;

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (itemType == ItemType.Health)
            {
                PlayerHealth health = other.GetComponent<PlayerHealth>();
                if (health != null)
                {
                    health.Heal(1);
                }
            }

            if (itemType == ItemType.WeaponUpgrade)
            {
                PlayerController player = other.GetComponent<PlayerController>();
                if (player != null)
                {
                    player.UpgradeWeapon();
                }
            }

            Destroy(gameObject);
        }
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}