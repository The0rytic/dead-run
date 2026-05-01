using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeCard : MonoBehaviour
{
    public TMP_Text nameText;
    public TMP_Text descText;
    public Image iconImage;

    private UpgradeData data;
    private float appearTime; // waktu kapan kartu ini muncul

    public void Setup(UpgradeData upgradeData)
    {
        data = upgradeData;
        nameText.text = data.upgradeName;
        descText.text = data.description;
        if (data.icon != null) iconImage.sprite = data.icon;

        appearTime = Time.unscaledTime; // pakai unscaledTime karena game mungkin di-pause
    }

    public void OnClick()
    {
        // kalau belum lewat 1 detik sejak muncul, abaikan klik
        if (Time.unscaledTime - appearTime < 1f) return;
        
        UpgradeManager.Instance.SelectUpgrade(data);
    }
}