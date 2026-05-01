using UnityEngine;

public class WeaponBat : WeaponBase
{
    public int damage = 30;
    public float range = 1f;

    public override void Fire()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(firePoint.position, range);

        foreach (Collider2D hit in hits)
        {
            ZombieHealth zh = hit.GetComponent<ZombieHealth>();
            if (zh != null)
            {
                zh.TakeDamage(damage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(firePoint.position, range);
    }
}
