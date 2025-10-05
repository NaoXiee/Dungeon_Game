using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float MovementSpeed = 5f;       // Alapsebesség
    public float SprintMultiplier = 1.5f;  // Sprint sebesség szorzó
    private Rigidbody2D rb;
    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Bemenet beolvasása
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        // Normalizáljuk a vektort, hogy átlósan ne legyen gyorsabb:BUGFIX
        movement = movement.normalized;
    }

    void FixedUpdate()
    {
        // Ellenõrizzük, nyomva van-e a Left Shift (Sprint)
        float speed = MovementSpeed;
        if (Input.GetKey(KeyCode.LeftShift))
        {
            speed *= SprintMultiplier;
        }

        // Fizikai mozgás
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }
}
