using UnityEngine;
using UnityEngine.Events;

public class PlayerStats : MonoBehaviour
{
    [Header("XP & Level")]
    public int currentLevel = 1;
    public float currentXP = 0f;
    public float xpToNextLevel = 100f;
    public float xpScalingFactor = 1.3f; // tiap level butuh lebih banyak XP

    [Header("Stats (dimodifikasi upgrade)")]
    public float damage = 10f;
    public float fireRate = 0.5f;
    public float moveSpeed = 5f;
    public float maxHealth = 100f;
    public int pierce = 1; // bullet menembus berapa zombie

    [Header("Buff")]
    private bool isBuffActive = false;

    public UnityEvent OnLevelUp; // dipanggil pas level naik
    public static PlayerStats Instance;

    public void AddXP(float amount)
    {
        currentXP += amount;
        if (currentXP >= xpToNextLevel)
        {
            currentXP -= xpToNextLevel;
            currentLevel++;
            xpToNextLevel *= xpScalingFactor;
            OnLevelUp?.Invoke();
        }
    }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ActivateBuff(float duration, float multiplier)
    {
        if (isBuffActive) return;
        StartCoroutine(BuffCoroutine(duration, multiplier));
    }

    private System.Collections.IEnumerator BuffCoroutine(float duration, float multiplier)
    {
        isBuffActive = true;
        float originalDamage = damage;

        damage *= multiplier;

        yield return new WaitForSeconds(duration);

        damage = originalDamage;
        isBuffActive = false;
    }

}
