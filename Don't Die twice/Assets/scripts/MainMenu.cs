using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject backgroundMenu;
    [SerializeField] private GameObject characterMenu;
    [SerializeField] private GameObject menuBackground;
    [SerializeField] private GameObject gunsMenu;

    private void Start()
    {
        Time.timeScale = 0f;

        mainMenu.SetActive(true);
        backgroundMenu.SetActive(false);
        characterMenu.SetActive(false);
        gunsMenu.SetActive(false);

        if (menuBackground != null)
            menuBackground.SetActive(true);

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayMenuMusic();
        }
    }

    public void OpenBackgrounds()
    {
        mainMenu.SetActive(false);
        backgroundMenu.SetActive(true);
        characterMenu.SetActive(false);
        gunsMenu.SetActive(false);
    }

    public void OpenCharacters()
    {
        mainMenu.SetActive(false);
        backgroundMenu.SetActive(false);
        characterMenu.SetActive(true);
        gunsMenu.SetActive(false);
    }

    public void OpenGuns()
    {
        mainMenu.SetActive(false);
        backgroundMenu.SetActive(false);
        characterMenu.SetActive(false);
        gunsMenu.SetActive(true);
    }

    public void BackToMainMenu()
    {
        mainMenu.SetActive(true);
        backgroundMenu.SetActive(false);
        characterMenu.SetActive(false);
        gunsMenu.SetActive(false);

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayMenuMusic();
        }
    }

    public void StartGame()
    {
        mainMenu.SetActive(false);
        backgroundMenu.SetActive(false);
        characterMenu.SetActive(false);
        gunsMenu.SetActive(false);

        if (menuBackground != null)
            menuBackground.SetActive(false);

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayGameplayMusic();
        }

        Time.timeScale = 1f;

        HealthHUD healthHUD =
            FindFirstObjectByType<HealthHUD>();

        if (healthHUD != null)
        {
            healthHUD.ShowPlayerHUD();
        }
        else
        {
            Debug.LogWarning(
                "MainMenu: HealthHUD не знайдений!"
            );
        }

        if (RunManager.Instance != null)
        {
            RunManager.Instance.StartGame();
        }
        else
        {
            Debug.LogError(
                "MainMenu: RunManager.Instance не знайдений!"
            );
        }
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

