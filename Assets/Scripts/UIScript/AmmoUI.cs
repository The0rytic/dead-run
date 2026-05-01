using UnityEngine;
using TMPro;

public class AmmoUI : MonoBehaviour
{
    public TextMeshProUGUI ammoText;  // drag TextMeshPro dari Inspector
    private WeaponManager weaponManager;

    void Start()
    {
        weaponManager = FindFirstObjectByType<WeaponManager>();
    }

    void Update()
    {
        WeaponBase weapon = weaponManager.GetCurrentWeapon()?.GetComponent<WeaponBase>();

        if (weapon != null)
        {
            ammoText.text = weapon.currentAmmo + " / " + weapon.magazineSize;
        }
    }
}