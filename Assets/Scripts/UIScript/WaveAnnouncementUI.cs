using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class WaveAnnouncementUI : MonoBehaviour
{
    public TextMeshProUGUI waveText;
    public float displayDuration = 2.5f;
    public float blinkSpeed = 0.2f;
    private bool isDead = false;

    public void ShowWave(int waveNumber)
    {
        if (isDead) return;
        StopAllCoroutines();
        waveText.text = $"WAVE {waveNumber}";
        StartCoroutine(BlinkThenHide());
    }

    public void ShowDeathScreen()
    {
        isDead = true;
        StopAllCoroutines();
        waveText.text = "YOU DIED";
        StartCoroutine(BlinkThenLoadMenu());
    }

    IEnumerator BlinkThenHide()
    {
        float timer = 0f;
        waveText.gameObject.SetActive(true);

        while (timer < displayDuration)
        {
            waveText.enabled = !waveText.enabled;
            yield return new WaitForSeconds(blinkSpeed);
            timer += blinkSpeed;
        }

        waveText.enabled = true;
        waveText.gameObject.SetActive(false);
    }

    IEnumerator BlinkThenLoadMenu()
    {
        Time.timeScale = 0f;
        float timer = 0f;
        waveText.gameObject.SetActive(true);

        while (timer < displayDuration)
        {
            waveText.enabled = !waveText.enabled;
            yield return new WaitForSecondsRealtime(blinkSpeed);
            timer += blinkSpeed;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void ShowWinScreen()
    {
        isDead = true; // pakai flag yang sama biar tidak keganggu
        StopAllCoroutines();
        waveText.text = "YOU WIN!";
        StartCoroutine(BlinkThenLoadMenu());
    }
}