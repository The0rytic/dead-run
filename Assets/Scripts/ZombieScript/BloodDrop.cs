using UnityEngine;

public class BloodDrop : MonoBehaviour
{
    public int healAmount = 20;
    public float lifetime = 5f;
    public float blinkStartAt = 2f; // mulai kedip X detik sebelum hilang

    private SpriteRenderer sr;
    private float timer;
    private bool isBlinking;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        timer += Time.deltaTime;

        // mulai kedip kalau sudah mendekati waktu habis
        if (!isBlinking && timer >= lifetime - blinkStartAt)
        {
            isBlinking = true;
        }

        if (isBlinking && sr != null)
        {
            float blink = Mathf.PingPong(Time.time * 6f, 1f);
            Color c = sr.color;
            c.a = blink;
            sr.color = c;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.Heal(healAmount);
            }
            Destroy(gameObject);
        }
    }
}