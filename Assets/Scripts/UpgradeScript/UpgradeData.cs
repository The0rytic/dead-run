using UnityEngine;

[CreateAssetMenu(fileName = "NewUpgrade", menuName = "Dead Run/Upgrade")]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;
    [TextArea] public string description;
    public Sprite icon;

    public float bonusDamage;
    public float bonusFireRate;
    public float bonusMoveSpeed;
    public float bonusHealth;
    public int bonusPierce;
    public int bonusMagazine;

    public void Apply(PlayerStats stats)
    {
        stats.damage       += bonusDamage;
        stats.fireRate     = Mathf.Max(0.05f, stats.fireRate - bonusFireRate); // makin kecil = makin cepat
        stats.moveSpeed    += bonusMoveSpeed;
        stats.maxHealth    += bonusHealth;
        stats.pierce       += bonusPierce;

        // Tambah magazine semua senjata dengan cara yang lebih aman
        WeaponBase[] weapons = stats.GetComponentsInChildren<WeaponBase>(true);
        foreach (WeaponBase weapon in weapons)
        {
            weapon.AddMagazineCapacity(bonusMagazine);
        }
    }
}
