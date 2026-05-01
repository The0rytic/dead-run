using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class XPBarController : MonoBehaviour
{
    public PlayerStats playerStats; // Drag PlayerStats ke sini
    public Image xpFillImage;       // Drag XP_Fill ke sini
    public TextMeshProUGUI levelText; // Drag Level_Text ke sini

    private float targetFillAmount;

    void Update()
    {
        if (playerStats == null) return;

        // Update teks level
        if (levelText != null)
            levelText.text = "LV." + playerStats.currentLevel;

        // Hitung target fill (0 sampai 1)
        targetFillAmount = playerStats.currentXP / playerStats.xpToNextLevel;

        // Animasi smooth agar bar tidak melompat (seperti 20 Minutes Till Dawn)
        xpFillImage.fillAmount = Mathf.Lerp(xpFillImage.fillAmount, targetFillAmount, Time.deltaTime * 10f);
    }
}
