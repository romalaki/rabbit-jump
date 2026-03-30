using UnityEngine;

public class Move : MonoBehaviour
{

    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 1f;

    private Rigidbody2D rb;
    private float screenHalfWidth;
    private Transform cam;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        float halfHeight = Camera.main.orthographicSize;
        float halfWidth = halfHeight * Screen.width / Screen.height;
        screenHalfWidth = halfWidth;
        cam = Camera.main.transform;
    }

    private void Update()
    {
        Movement();
        WrapScreen();
    }

    private void Movement()
    {
        float input = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(input * moveSpeed, rb.linearVelocity.y);
    }

    private void WrapScreen()
    {
        if (transform.position.x > screenHalfWidth)
        {
            transform.position = new Vector2(-screenHalfWidth, transform.position.y);
        }
        else if (transform.position.x < -screenHalfWidth)
        {
            transform.position = new Vector2(screenHalfWidth, transform.position.y);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Platform") && rb.linearVelocity.y <= 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
}
