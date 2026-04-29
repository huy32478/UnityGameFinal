using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    public GameObject healthItemPrefab;
    public GameObject weaponItemPrefab;

    [Range(0f, 1f)]
    public float dropChance = 0.5f;

    public void DropItem()
    {
        if (Random.value <= dropChance)
        {
            GameObject itemToDrop;

            if (Random.value < 0.5f)
            {
                itemToDrop = healthItemPrefab;
            }
            else
            {
                itemToDrop = weaponItemPrefab;
            }

            Instantiate(itemToDrop, transform.position, Quaternion.identity);
        }
    }
}