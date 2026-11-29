using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    public float speed = 12f;
    public int damage = 25;
    public float lifetime = 1f;

    [Header("Partículas (opcional)")]
    public GameObject muzzleFlashPrefab;   // clarão ao disparar
    public GameObject hitEffectPrefab;     // sangue ao acertar um zumbi

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        Destroy(gameObject, lifetime);
    }

    public void Launch(Vector2 direction)
    {
        rb.linearVelocity = direction.normalized * speed;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        if (muzzleFlashPrefab != null) SpawnEffect(muzzleFlashPrefab, transform.position);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) return;
        if (other.isTrigger) return; // ignora zonas (telhado, pickups etc.)

        Health h = other.GetComponentInParent<Health>();
        if (h != null)
        {
            h.TakeDamage(damage);
            if (hitEffectPrefab != null) SpawnEffect(hitEffectPrefab, transform.position);
        }

        Destroy(gameObject);
    }

    static void SpawnEffect(GameObject prefab, Vector3 position)
    {
        GameObject fx = Instantiate(prefab, position, Quaternion.identity);
        Destroy(fx, 2f);
    }
}