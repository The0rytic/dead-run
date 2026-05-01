using UnityEngine;
using System.Collections.Generic;

public class RuneSpawner : MonoBehaviour
{
    [Header("Setup")]
    public GameObject runeSymbolPrefab;
    public Transform[] spawnPoints;
    public int decoyCount = 2; // jumlah huruf pengecoh

    private string allLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    void Start()
    {
        SpawnRunes();
    }

    public void SpawnRunes()
    {
        // hapus rune lama kalau ada
        foreach (Transform point in spawnPoints)
        {
            // cari rune yang sudah ada di sekitar spawn point
            Collider2D col = Physics2D.OverlapCircle(point.position, 0.5f);
            if (col != null && col.GetComponent<RuneSymbol>() != null)
                Destroy(col.gameObject);
        }

        char correctLetter = WordPuzzleManager.Instance.GetCurrentCorrectLetter();
        List<char> lettersToSpawn = new List<char>();

        // tambahkan huruf benar
        lettersToSpawn.Add(correctLetter);

        // tambahkan huruf pengecoh random
        for (int i = 0; i < decoyCount; i++)
        {
            char decoy = GetRandomDecoy(correctLetter, lettersToSpawn);
            lettersToSpawn.Add(decoy);
        }

        // shuffle posisi spawn
        List<Transform> selectedPoints = PickRandomPoints(lettersToSpawn.Count);
        Shuffle(lettersToSpawn);

        // spawn tiap huruf
        for (int i = 0; i < lettersToSpawn.Count; i++)
        {
            GameObject rune = Instantiate(runeSymbolPrefab, selectedPoints[i].position, Quaternion.identity);
            rune.GetComponent<RuneSymbol>().Init(lettersToSpawn[i]);
        }
    }

    char GetRandomDecoy(char correct, List<char> usedLetters)
    {
        char decoy;
        do
        {
            decoy = allLetters[Random.Range(0, allLetters.Length)];
        } while (decoy == correct || usedLetters.Contains(decoy));
        return decoy;
    }

    List<Transform> PickRandomPoints(int count)
    {
        List<Transform> pool = new List<Transform>(spawnPoints);
        List<Transform> selected = new List<Transform>();

        for (int i = 0; i < count; i++)
        {
            int rand = Random.Range(0, pool.Count);
            selected.Add(pool[rand]);
            pool.RemoveAt(rand);
        }
        return selected;
    }

    void Shuffle(List<char> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int rand = Random.Range(0, i + 1);
            char temp = list[i];
            list[i] = list[rand];
            list[rand] = temp;
        }
    }
}