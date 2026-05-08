using UnityEngine;

public class MenuFlyingObject : MonoBehaviour
{
    public float speed = 2f;
    public Vector3 moveDirection;
    public float rotateSpeed = 30f;

    void Update()
    {
        transform.position += moveDirection.normalized * speed * Time.deltaTime;
        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}