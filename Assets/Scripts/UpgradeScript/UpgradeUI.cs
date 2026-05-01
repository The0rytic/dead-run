using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeUI : MonoBehaviour
{
    public GameObject panel;
    public UpgradeCard[] cards; // 3 slot card di UI

    public void Show(List<UpgradeData> choices)
    {
        panel.SetActive(true);
        for (int i = 0; i < cards.Length; i++)
        {
            if (i < choices.Count)
                cards[i].Setup(choices[i]);
        }
    }

    public void Hide() => panel.SetActive(false);
}