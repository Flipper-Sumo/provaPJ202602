using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float speed = 4f;
    public bool canMove = true;

    [Header("Animação (opcional)")]
    public Animator animator;

    // Direção para onde o player está mirando (usada pelo PlayerShooting)
    public Vector2 AimDirection { get; private set; } = Vector2.right;

    private Rigidbody2D rb;
    private Vector2 movement;
    private Camera cam;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        cam = Camera.main;
        if (animator == null) animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!canMove)
        {
            movement = Vector2.zero;
            return;
        }

        float h = 0f, v = 0f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))    v += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))  v -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) h += 1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))  h -= 1f;
        movement = new Vector2(h, v).normalized;

        // Mira no mouse
        Vector3 mouse = cam.ScreenToWorldPoint(new Vector3(
            Input.mousePosition.x, Input.mousePosition.y, -cam.transform.position.z));
        Vector2 dir = (Vector2)mouse - rb.position;
        if (dir.sqrMagnitude > 0.01f) AimDirection = dir.normalized;

        UpdateAnimator();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement * speed;
    }

    void UpdateAnimator()
    {
        if (animator == null || animator.runtimeAnimatorController == null) return;
        animator.SetFloat("MoveX", AimDirection.x);
        animator.SetFloat("MoveY", AimDirection.y);
        animator.SetBool("IsMoving", movement != Vector2.zero);
    }
}