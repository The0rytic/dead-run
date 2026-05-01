using UnityEngine;
using TMPro;

public class RuneSymbol : MonoBehaviour
{
    private char myLetter;
    private TextMeshPro tmp;

    public void Init(char letter)
    {
        myLetter = letter;
        tmp = GetComponent<TextMeshPro>();
        tmp.text = letter.ToString();

         // kalau huruf salah, matiin collider
        char correctLetter = WordPuzzleManager.Instance.GetCurrentCorrectLetter();
        GetComponent<Collider2D>().enabled = (myLetter == correctLetter);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        WordPuzzleManager.Instance.OnLetterTouched(myLetter);
        Destroy(gameObject);
    }
}