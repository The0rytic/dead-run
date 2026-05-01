using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    private WeaponManager weaponManager;

    void Start()
    {
        weaponManager = GetComponentInChildren<WeaponManager>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            WeaponBase weapon = weaponManager.GetCurrentWeapon()?.GetComponent<WeaponBase>();
            if (weapon != null)
                weapon.TryFire();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            WeaponBase weapon = weaponManager.GetCurrentWeapon()?.GetComponent<WeaponBase>();
            if (weapon != null && !weapon.isReloading)
                StartCoroutine(weapon.Reload());
        }
    }
}