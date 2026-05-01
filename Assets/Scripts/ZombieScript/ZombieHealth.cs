using UnityEngine;
using UnityEngine.Events;

public class ZombieHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 50;
    public int currentHealth;

    [Header("Events")]
    public UnityEvent onDamage;
    public UnityEvent onDeath;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return; // ← langsung berhenti kalau sudah mati

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        onDamage?.Invoke();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void TakeDamage(int amount, Vector2 knockbackForce)
    {
        if (isDead) return; // ← sama di sini juga

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        onDamage?.Invoke();

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.AddForce(knockbackForce, ForceMode2D.Impulse);

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        isDead = true; // ← set true di awal Die()
        
        // Drop darah
        ZombieAI ai = GetComponent<ZombieAI>();
        if (ai != null && ai.bloodDropPrefab != null)
        {
            if (Random.value <= ai.dropChance)
            {
                Instantiate(ai.bloodDropPrefab, transform.position, Quaternion.identity);
            }
        }

        GetComponent<ZombieAI>().PlayDeathAnimation();
        Destroy(gameObject, 1.0f);
    }
}