using UnityEngine;
using UnityEngine.UI;

public class CharacterSelector : MonoBehaviour
{
    [Header("Characters")]
    [SerializeField] private Sprite[] characters;

    [Header("Preview")]
    [SerializeField] private Image characterPreview;

    private int currentCharacter;

    private void Start()
    {
        currentCharacter = PlayerPrefs.GetInt("SelectedCharacter", 0);

        if (characters != null && characters.Length > 0)
        {
            ShowCharacter();
        }
    }

    public void NextCharacter()
    {
        if (characters == null || characters.Length == 0)
            return;

        currentCharacter++;

        if (currentCharacter >= characters.Length)
            currentCharacter = 0;

        SaveCharacter();
        ShowCharacter();

        Debug.Log("SELECTED CHARACTER = " + currentCharacter);
    }

    public void PreviousCharacter()
    {
        if (characters == null || characters.Length == 0)
            return;

        currentCharacter--;

        if (currentCharacter < 0)
            currentCharacter = characters.Length - 1;

        SaveCharacter();
        ShowCharacter();

        Debug.Log("SELECTED CHARACTER = " + currentCharacter);
    }

    private void ShowCharacter()
    {
        if (characterPreview != null)
            characterPreview.sprite = characters[currentCharacter];
    }

    private void SaveCharacter()
    {
        PlayerPrefs.SetInt("SelectedCharacter", currentCharacter);
        PlayerPrefs.Save();

        Debug.Log("SAVED CHARACTER = " + currentCharacter);
    }
}