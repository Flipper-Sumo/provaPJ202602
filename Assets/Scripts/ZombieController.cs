using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class ZombieController : MonoBehaviour
{
    public static event Action<ZombieController> OnAnyZombieDied;
    public static int HordeAlive { get; private set; }

    [Header("Tipo")]
    public string zombieName = "Andarilho";
    public bool isHorde;                    // marcado pelo spawner da horda final

    [Header("Atributos")]
    public float speed = 1.2f;
    public float detectionRange = 10f;      // 0 = sempre persegue
    public int contactDamage = 8;
    public float attackRange = 0.9f;
    public float attackCooldown = 1f;
    public int scoreValue = 10;
    public bool flipWithDirection = false;  // vire se o sprite for lateral

    [Header("Animação (nomes dos estados no Animator)")]
    public string idleState = "Idle";
    public string moveState = "Walk";       // Turista: "Run"
    public string attackState = "Attack1";
    public string hitState = "TakeDamage";
    public string dieState = "Die";

    [Header("Efeitos (opcional)")]
    public GameObject hitEffectPrefab;      // ex.: partícula de sangue
    public float deathDelay = 1.5f;

    private Rigidbody2D rb;
    private Health health;
    private Animator animator;
    private SpriteRenderer sr;
    private Transform player;
    private Health playerHealth;

    private float nextAttackTime;
    private float attackAnimUntil;
    private float stunUntil;
    private string currentState;
    private bool dead;
    private int lastHp;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        HordeAlive = 0;
        OnAnyZombieDied = null;
    }

    public static void ResetHorde() => HordeAlive = 0;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        animator = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        lastHp = health.maxHealth;
        health.OnHealthChanged += HandleHealthChanged;
        health.OnDied += HandleDied;
    }

    void OnDestroy()
    {
        if (health != null)
        {
            health.OnHealthChanged -= HandleHealthChanged;
            health.OnDied -= HandleDied;
        }
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<Health>();
        }
        if (isHorde) HordeAlive++;
    }

    void FixedUpdate()
    {
        if (dead) return;

        if (player == null || (playerHealth != null && playerHealth.IsDead))
        {
            Stop();
            PlayState(idleState);
            return;
        }

        if (Time.time < stunUntil)
        {
            Stop();
            return;
        }

        Vector2 toPlayer = (Vector2)player.position - rb.position;
        float dist = toPlayer.magnitude;

        if (detectionRange > 0f && dist > detectionRange)
        {
            Stop();
            PlayState(idleState);
            return;
        }

        if (dist <= attackRange)
        {
            Stop();
            if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                attackAnimUntil = Time.time + 0.5f;
                if (playerHealth != null) playerHealth.TakeDamage(contactDamage);
                PlayState(attackState, true);
            }
            else if (Time.time >= attackAnimUntil)
            {
                PlayState(idleState);
            }
            return;
        }

        Vector2 dir = toPlayer / dist;
        rb.linearVelocity = dir * speed;
        PlayState(moveState);
        if (flipWithDirection && sr != null) sr.flipX = dir.x < 0f;
    }

    void HandleHealthChanged(int current, int max)
    {
        if (dead) return;

        if (current < lastHp)
        {
            stunUntil = Time.time + 0.2f;
            if (current > 0) PlayState(hitState, true);
            if (hitEffectPrefab != null)
            {
                GameObject fx = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
                Destroy(fx, 1f);
            }
        }
        lastHp = current;
    }

    void HandleDied(Health h)
    {
        dead = true;
        Stop();
        rb.simulated = false; // some colisão, balas passam
        PlayState(dieState, true);

        if (isHorde) HordeAlive = Mathf.Max(0, HordeAlive - 1);
        if (GameManager.Instance != null) GameManager.Instance.AddScore(scoreValue);
        OnAnyZombieDied?.Invoke(this);

        Destroy(gameObject, deathDelay);
    }

    void Stop()
    {
        rb.linearVelocity = Vector2.zero;
    }

    // Só troca de estado se ele existir no Animator (não quebra se o nome estiver errado)
    void PlayState(string stateName, bool force = false)
    {
        if (animator == null || animator.runtimeAnimatorController == null) return;
        if (string.IsNullOrEmpty(stateName)) return;
        if (!force && stateName == currentState) return;

        int hash = Animator.StringToHash(stateName);
        if (!animator.HasState(0, hash)) return;

        animator.Play(hash, 0, 0f);
        currentState = stateName;
    }
}