using System;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerShooting : MonoBehaviour
{
    public Bullet bulletPrefab;
    public Transform firePoint;      // ponta do rifle (filho vazio do Player)
    public float fireRate = 0.25f;

    [Header("Munição")]
    public int maxAmmo = 60;
    public int startAmmo = 30;
    public int CurrentAmmo { get; private set; }

    [Header("Efeitos e animação (opcional)")]
    public GameObject muzzleFlashPrefab;       // prefab com DirectionalSpriteAnimator (SpriteSet_GunFire)
    public float muzzleFlashLifetime = 0.2f;   // usado se o prefab não se destruir sozinho
    public string shootState = "Attack1";      // estado do SpriteSet do Player (teste Attack3 / Attack4)
    public float shootAnimSpeed = 3f;

    public event Action<int> OnAmmoChanged;

    private PlayerController player;
    private float nextFireTime;

    void Start()
    {
        player = GetComponent<PlayerController>();
        CurrentAmmo = startAmmo;
        OnAmmoChanged?.Invoke(CurrentAmmo);
    }

    void Update()
    {
        if (!player.canMove) return;
        if (Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space)) TryShoot();
    }

    void TryShoot()
    {
        if (Time.time < nextFireTime || CurrentAmmo <= 0) return;
        nextFireTime = Time.time + fireRate;
        CurrentAmmo--;
        OnAmmoChanged?.Invoke(CurrentAmmo);

        Vector3 pos = firePoint != null ? firePoint.position : transform.position;
        Vector2 dir = player.AimDirection;

        Bullet b = Instantiate(bulletPrefab, pos, Quaternion.identity);
        b.Launch(dir);

        if (muzzleFlashPrefab != null)
        {
            GameObject fx = Instantiate(muzzleFlashPrefab, pos, Quaternion.identity);
            DirectionalSpriteAnimator fxAnim = fx.GetComponent<DirectionalSpriteAnimator>();
            if (fxAnim != null)
            {
                fxAnim.SetFacing(dir);
                if (!fxAnim.destroyWhenFinished) Destroy(fx, muzzleFlashLifetime);
            }
            else
            {
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                fx.transform.rotation = Quaternion.Euler(0f, 0f, angle);
                Destroy(fx, muzzleFlashLifetime);
            }
        }

        player.PlayShootAnimation(shootState, shootAnimSpeed);
    }

    public void AddAmmo(int amount)
    {
        CurrentAmmo = Mathf.Min(maxAmmo, CurrentAmmo + amount);
        OnAmmoChanged?.Invoke(CurrentAmmo);
    }
}