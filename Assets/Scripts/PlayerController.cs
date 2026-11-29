using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float speed = 4f;
    public bool canMove = true;

    [Header("Animação (nomes dos estados no SpriteSet)")]
    public string idleState = "Idle";
    public string moveState = "Run";
    public string hitState = "TakeDamage";
    public string dieState = "Die";

    // Direção para onde o player está mirando (usada pelo PlayerShooting)
    public Vector2 AimDirection { get; private set; } = Vector2.down;

    private Rigidbody2D rb;
    private DirectionalSpriteAnimator anim;
    private Health health;
    private Vector2 movement;
    private Camera cam;
    private bool dead;
    private int lastHp;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        cam = Camera.main;
        anim = GetComponent<DirectionalSpriteAnimator>();

        health = GetComponent<Health>();
        if (health != null)
        {
            lastHp = health.CurrentHealth;
            health.OnHealthChanged += HandleHealthChanged;
            health.OnDied += HandleDied;
        }
    }

    void OnDestroy()
    {
        if (health != null)
        {
            health.OnHealthChanged -= HandleHealthChanged;
            health.OnDied -= HandleDied;
        }
    }

    void Update()
    {
        if (dead || !canMove)
        {
            movement = Vector2.zero;
            if (!dead && anim != null) anim.SetState(idleState);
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

        if (anim != null)
        {
            anim.SetFacing(AimDirection);
            anim.SetState(movement != Vector2.zero ? moveState : idleState);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement * speed;
    }

    // Usado pelo PlayerShooting
    public void PlayShootAnimation(string state, float speedMultiplier)
    {
        if (anim != null && !dead && !string.IsNullOrEmpty(state)) anim.PlayOnce(state, speedMultiplier);
    }

    void HandleHealthChanged(int current, int max)
    {
        if (dead) return;
        if (current < lastHp && current > 0 && anim != null) anim.PlayOnce(hitState, 2.5f);
        lastHp = current;
    }

    void HandleDied(Health h)
    {
        dead = true;
        canMove = false;
        movement = Vector2.zero;
        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (anim != null) anim.PlayHold(dieState);
    }
}