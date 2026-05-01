using System.Collections;
using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    public Transform firePoint;

    public int magazineSize = 10;   // kapasitas magazin
    public int currentAmmo;         // peluru sekarang
    public float reloadTime = 1.5f; // durasi reload
    public bool isReloading = false;

    public abstract void Fire();

    protected virtual void Awake()
    {
        currentAmmo = magazineSize;
    }

    public void TryFire()
    {
        if (isReloading) return;        // lagi reload, gabisa tembak
        if (currentAmmo <= 0)           // peluru habis, auto reload
        {
            StartCoroutine(Reload());
            return;
        }
        currentAmmo--;                  // kurangi peluru
        Fire();                         // tembak
    }

    public IEnumerator Reload()
    {
        isReloading = true;
        yield return new WaitForSeconds(reloadTime);  // tunggu reload selesai
        currentAmmo = magazineSize;     // isi penuh lagi
        isReloading = false;
    }

    // Fungsi baru untuk menangani penambahan magazine dari upgrade secara real-time
    public void AddMagazineCapacity(int bonus)
    {
        magazineSize += bonus;
        currentAmmo += bonus; // Opsional: Langsung tambah peluru saat ini agar tidak perlu reload
    }
}
