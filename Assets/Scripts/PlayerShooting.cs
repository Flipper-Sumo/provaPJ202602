using System;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerShooting : MonoBehaviour
{
    public Bullet bulletPrefab;
    public Transform firePoint;      // opcional: ponta do rifle
    public float fireRate = 0.25f;

    [Header("Munição")]
    public int maxAmmo = 60;
    public int startAmmo = 30;
    public int CurrentAmmo { get; private set; }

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
        Bullet b = Instantiate(bulletPrefab, pos, Quaternion.identity);
        b.Launch(player.AimDirection);
    }

    public void AddAmmo(int amount)
    {
        CurrentAmmo = Mathf.Min(maxAmmo, CurrentAmmo + amount);
        OnAmmoChanged?.Invoke(CurrentAmmo);
    }
}