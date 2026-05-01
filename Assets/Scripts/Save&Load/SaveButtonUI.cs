using UnityEngine;

public class SaveButtonUI : MonoBehaviour
{
    private PlayerMovement playerMovement;

    void Start()
    {
        playerMovement = FindObjectOfType<PlayerMovement>();
    }

    public void OnSavePressed()
    {
        playerMovement.SaveGame();
    }
}