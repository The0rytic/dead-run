using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    public Transform lightTransform;
    public float rotationOffset = 0f; // bisa diatur di Inspector

    void Update()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dir = mousePos - transform.position;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        lightTransform.rotation = Quaternion.Euler(0, 0, angle + rotationOffset);
    }
}
