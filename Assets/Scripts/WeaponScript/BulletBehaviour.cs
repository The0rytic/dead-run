using UnityEngine;

public class BulletBehaviour : MonoBehaviour
{
    public float speed;
    public int damage;
    public float lifetime;
    public Vector2 direction;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Abaikan kalau kena Player
        if (other.CompareTag("Player")) return;

        ZombieHealth zh = other.GetComponent<ZombieHealth>();
        if (zh != null)
        {
            zh.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        if (other.CompareTag("Pemanis"))
        {
            Destroy(gameObject);
        }
    }
}
