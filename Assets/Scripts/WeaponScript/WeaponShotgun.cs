using UnityEngine;

public class ShotgunWeapon : WeaponBase
{
    public GameObject bulletPrefab;
    public int pelletCount = 5;
    public float spreadAngle = 15f;
    public float bulletSpeed = 12f;
    public int baseDamage = 8; // Base damage for the shotgun
    public float lifetime = 1f;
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

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 baseDir = ((Vector2)(mousePos - firePoint.position)).normalized;

        for (int i = 0; i < pelletCount; i++)
        {
            float angle = Random.Range(-spreadAngle, spreadAngle);
            Vector2 dir = Quaternion.Euler(0, 0, angle) * baseDir;

            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            BulletBehaviour bb = bullet.AddComponent<BulletBehaviour>();
            bb.speed = bulletSpeed;
            bb.damage = currentDamage;
            bb.lifetime = lifetime;
        
            audioSource.PlayOneShot(shootSound);

            bb.direction = dir;
        }
    }
}
