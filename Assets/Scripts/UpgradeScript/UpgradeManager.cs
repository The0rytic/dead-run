using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    public UpgradeData[] allUpgrades; // drag semua upgrade ke sini di Inspector
    public UpgradeUI upgradeUI;       // referensi ke panel UI-nya

    void Awake() => Instance = this;

    public void ShowUpgradeSelection()
    {
        Time.timeScale = 0f; // pause game
        List<UpgradeData> choices = GetRandomUpgrades(3);
        upgradeUI.Show(choices);
    }

    public void SelectUpgrade(UpgradeData chosen)
    {
        PlayerStats stats = FindAnyObjectByType<PlayerStats>();
        chosen.Apply(stats);
        upgradeUI.Hide();
        Time.timeScale = 1f; // resume game
    }

    List<UpgradeData> GetRandomUpgrades(int count)
    {
        List<UpgradeData> pool = new List<UpgradeData>(allUpgrades);
        List<UpgradeData> result = new List<UpgradeData>();
        for (int i = 0; i < count && pool.Count > 0; i++)
        {
            int idx = Random.Range(0, pool.Count);
            result.Add(pool[idx]);
            pool.RemoveAt(idx);
        }
        return result;
    }
}