using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;

    public GameObject bulletPrefab;
    public Transform leftFirePoint;
    public Transform rightFirePoint;

    public float fireRate = 0.15f;
    private float nextFireTime = 0f;

    public int weaponLevel = 1;

    public float minX = -4.2f;
    public float maxX = 4.2f;
    public float minY = -3.7f;
    public float maxY = 4.2f;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        moveInput = new Vector2(moveX, moveY).normalized;

        if (Input.GetKey(KeyCode.J) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void FixedUpdate()
    {
        Vector2 newPosition = rb.position + moveInput * moveSpeed * Time.fixedDeltaTime;

        newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
        newPosition.y = Mathf.Clamp(newPosition.y, minY, maxY);

        rb.MovePosition(newPosition);
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, leftFirePoint.position, Quaternion.identity);
        Instantiate(bulletPrefab, rightFirePoint.position, Quaternion.identity);
    }

    public void UpgradeWeapon()
    {
        weaponLevel++;

        if (weaponLevel > 3)
        {
            weaponLevel = 3;
        }

        Debug.Log("Weapon Level: " + weaponLevel);
    }
}