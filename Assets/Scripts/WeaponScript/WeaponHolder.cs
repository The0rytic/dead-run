using UnityEngine;

public class WeaponHolder : MonoBehaviour
{
    void Update()
    {
        // Ambil posisi mouse dalam world space
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        // Hitung arah dari senjata ke mouse
        Vector2 direction = (mousePos - transform.position);

        // Hitung sudut rotasi
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Terapkan rotasi ke senjata
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void LateUpdate()
    {
        Vector3 scale = transform.localScale;
        scale.y = (transform.eulerAngles.z > 90 && transform.eulerAngles.z < 270) ? -1 : 1;
        transform.localScale = scale;
    }

}
