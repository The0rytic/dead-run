using UnityEngine;

public class PistolWeapon : WeaponBase
{
    public GameObject bulletPrefab;
    public float bulletSpeed = 10f;
    public int baseDamage = 15; // Base damage for the pistol
    public float lifetime = 1.5f;
    public AudioSource audioSource;
    public AudioClip shootSound;

    private PlayerStats stats;

    void Start()
    {
        stats = GetComponentInParent<PlayerStats>();
    }

    public override void Fire()
    {
        int currentDamage = baseDamage; // Start with base damage
        if (stats != null) 
        {
            currentDamage = (int)(baseDamage + stats.damage); // Add player stats damage
        }
        ShootBullet(bulletSpeed, currentDamage, lifetime);
    }

    void ShootBullet(float speed, int dmg, float life)
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        BulletBehaviour bb = bullet.AddComponent<BulletBehaviour>();
        bb.speed = speed;
        bb.damage = dmg;
        bb.lifetime = life;

        audioSource.PlayOneShot(shootSound);   // ← TAMBAH INI
        
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        bb.direction = ((Vector2)(mousePos - firePoint.position)).normalized;
    }
}
