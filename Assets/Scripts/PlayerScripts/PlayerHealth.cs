using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("UI")]
    public Image hpBarImage;

    [Header("Health Settings")]
    public int maxHealth = 100;
    public float currentHealth;

    [Header("Events")]
    public UnityEvent onDamage;
    public UnityEvent onDeath;
    public UnityEvent onHeal;
    public WaveAnnouncementUI waveUI;

    private PlayerStats stats;
    private bool isDead = false;

    void Start()
    {
        stats = GetComponent<PlayerStats>();
        if (stats != null) maxHealth = (int)stats.maxHealth;
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (stats != null)
        {
            maxHealth = (int)stats.maxHealth;
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();

        onDamage?.Invoke();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();

        onHeal?.Invoke();
    }

    void Die()
    {
        if (isDead) return; // tambah ini
        isDead = true;      // tambah ini
        onDeath?.Invoke();
        if (waveUI != null) waveUI.ShowDeathScreen();
    }

    void UpdateHealthBar()
    {
        if (hpBarImage != null)
            hpBarImage.fillAmount = (float)currentHealth / maxHealth;
    }
}