using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    public float MovementSpeed = 5f;       // Alapsebesség
    public float SprintMultiplier = 1.5f;  // Sprint sebesség szorzó
    private Rigidbody2D rb;
    private Vector2 movement;
    public Animator anim;
    public int Facingdirection = 1;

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

        if (movement.x > 0 && transform.localScale.x<0 ||
            movement.x < 0 && transform.localScale.x > 0)
        {
            ChangeDirection();
        }
            anim.SetFloat("Horizontal", Mathf.Abs(movement.x));
        anim.SetFloat("Vertical", Mathf.Abs(movement.y));
        // Fizikai mozgás
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    void ChangeDirection()
    {
        Facingdirection *= -1;
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);


    }
}
