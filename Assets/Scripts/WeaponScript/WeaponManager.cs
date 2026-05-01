using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [Header("Weapon Slots")]
    public GameObject mainWeapon;        // Rifle
    public GameObject secondaryWeapon;   // Pistol
    public GameObject shotgunWeapon;     // Shotgun
    public GameObject meleeWeapon;       // Bat

    private GameObject currentWeapon;
    private int currentIndex = 0; // 0 = main, 1 = secondary, 2 = shotgun, 3 = melee

    void Start()
    {
        EquipWeapon(0);
    }

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f) NextWeapon();
        if (scroll < 0f) PreviousWeapon();

        if (Input.GetKeyDown(KeyCode.Alpha1)) EquipWeapon(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) EquipWeapon(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) EquipWeapon(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) EquipWeapon(3);
    }

    void NextWeapon()
    {
        currentIndex++;
        if (currentIndex > 3) currentIndex = 0;
        EquipWeapon(currentIndex);
    }

    void PreviousWeapon()
    {
        currentIndex--;
        if (currentIndex < 0) currentIndex = 3;
        EquipWeapon(currentIndex);
    }

    public void EquipWeapon(int index)
    {
        currentIndex = index;

        // Matikan semua SpriteRenderer
        mainWeapon.GetComponent<SpriteRenderer>().enabled = false;
        secondaryWeapon.GetComponent<SpriteRenderer>().enabled = false;
        shotgunWeapon.GetComponent<SpriteRenderer>().enabled = false;
        meleeWeapon.GetComponent<SpriteRenderer>().enabled = false;

        // Aktifkan SpriteRenderer senjata yang dipilih
        switch (index)
        {
            case 0: currentWeapon = mainWeapon; break;
            case 1: currentWeapon = secondaryWeapon; break;
            case 2: currentWeapon = shotgunWeapon; break;
            case 3: currentWeapon = meleeWeapon; break;
        }

        currentWeapon.GetComponent<SpriteRenderer>().enabled = true;
    }

    public GameObject GetCurrentWeapon()
    {
        return currentWeapon;
    }

    public int GetCurrentIndex()
    {
        return currentIndex;
    }
    
}
