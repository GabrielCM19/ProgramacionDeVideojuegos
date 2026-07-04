using UnityEngine;

public class player : MonoBehaviour
{
    public float velocidad = 7f;

    private Rigidbody2D rb2D;
    private float movimiento;
    private Vector3 escalaInicial;

    public float jumpForce = 5f;
    private bool isGrounded = true;
    public Transform groundCheck;
    public float groundRadius = 0.1f;
    public LayerMask groundLayer;

    public float climbSpeed = 4f;

    private bool isClimbing = false;
    private bool isInLadder = false;

    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        escalaInicial = transform.localScale;
    }

    void Update()
    {
        movimiento = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // Mientras esté dentro de la escalera no hay gravedad
        if (isInLadder)
        {
            rb2D.gravityScale = 0;

            // Solo empieza a trepar cuando se pulsa arriba o abajo
            if (Mathf.Abs(vertical) > 0)
                isClimbing = true;

            float velocidadVertical = 0;

            if (isClimbing)
                velocidadVertical = vertical * climbSpeed;

            rb2D.linearVelocity = new Vector2(
                movimiento * velocidad,
                velocidadVertical
            );

            // Mirar hacia donde camina
            if (movimiento != 0)
            {
                transform.localScale = new Vector3(
                    Mathf.Sign(movimiento) * Mathf.Abs(escalaInicial.x),
                    escalaInicial.y,
                    escalaInicial.z
                );
            }

            // Saltar desde la escalera
            if (Input.GetKeyDown(KeyCode.Space))
            {
                isClimbing = false;
                isInLadder = false;
                rb2D.gravityScale = 1;
                rb2D.linearVelocity = new Vector2(
                    rb2D.linearVelocity.x,
                    jumpForce
                );
            }

            return;
        }

        // Movimiento normal
        rb2D.gravityScale = 1;

        rb2D.linearVelocity = new Vector2(
            movimiento * velocidad,
            rb2D.linearVelocity.y
        );

        if (movimiento != 0)
        {
            transform.localScale = new Vector3(
                Mathf.Sign(movimiento) * Mathf.Abs(escalaInicial.x),
                escalaInicial.y,
                escalaInicial.z
            );
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb2D.linearVelocity = new Vector2(
                rb2D.linearVelocity.x,
                jumpForce
            );
        }
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundRadius,
            groundLayer
        );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("pickup_item"))
        {
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("escalera"))
        {
            isInLadder = true;
            isClimbing = false;

            // Se queda quieto al entrar
            rb2D.gravityScale = 0;
            rb2D.linearVelocity = Vector2.zero;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("escalera"))
        {
            isInLadder = false;
            isClimbing = false;
            rb2D.gravityScale = 1;
        }
    }
}