using UnityEngine;

public class WordPuzzleManager : MonoBehaviour
{
    public static WordPuzzleManager Instance;

    private string secretWord = "ESCAPE";
    private int currentLetterIndex = 0;
    private bool currentLetterCollected = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // dipanggil ZombieSpawner untuk cek apakah huruf sudah diinjak
    public bool IsCurrentLetterCollected()
    {
        return currentLetterCollected;
    }

    // dipanggil RuneSymbol saat pemain menginjak huruf
    public void OnLetterTouched(char letter)
    {
        if (currentLetterCollected) return;

        char correctLetter = secretWord[currentLetterIndex];

        if (letter == correctLetter)
        {
            currentLetterCollected = true;

            // hapus semua rune yang tersisa
            foreach (GameObject rune in GameObject.FindGameObjectsWithTag("Rune"))
            {
                Destroy(rune);
            }
        }
    }

    // dipanggil ZombieSpawner saat wave baru dimulai
    public void OnNextWave()
    {
        currentLetterIndex++;
        currentLetterCollected = false;
    }

    // untuk RuneSpawner — huruf apa yang harus benar di wave ini
    public char GetCurrentCorrectLetter()
    {
        return secretWord[currentLetterIndex];
    }
}