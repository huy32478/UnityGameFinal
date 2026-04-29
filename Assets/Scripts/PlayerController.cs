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
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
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