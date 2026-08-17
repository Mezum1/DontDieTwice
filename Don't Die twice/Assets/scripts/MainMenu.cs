using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [Header("Menus")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject backgroundMenu;
    [SerializeField] private GameObject characterMenu;
    [SerializeField] private GameObject gunsMenu;
    [SerializeField] private GameObject settingsMenu;

    [Header("Menu Background")]
    [SerializeField] private GameObject menuBackground;

    [Header("Gameplay UI")]
    [SerializeField] private GameObject ammoText;
    [SerializeField] private GameObject abilitiesUI;

    [Header("Quit Confirmation")]
    [SerializeField] private GameObject confirmPanelQuit;

    private void Start()
    {
        Time.timeScale = 0f;

        mainMenu.SetActive(true);
        backgroundMenu.SetActive(false);
        characterMenu.SetActive(false);
        gunsMenu.SetActive(false);
        settingsMenu.SetActive(false);

        if (menuBackground != null)
            menuBackground.SetActive(true);

        if (ammoText != null)
            ammoText.SetActive(false);

        if (abilitiesUI != null)
            abilitiesUI.SetActive(false);

        if (confirmPanelQuit != null)
            confirmPanelQuit.SetActive(false);

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayMenuMusic();
        }
    }

    // =====================================================
    // QUIT CONFIRMATION
    // =====================================================

    public void OpenConfirmPanelQuit()
    {
        if (confirmPanelQuit != null)
            confirmPanelQuit.SetActive(true);
    }

    public void CloseConfirmPanelQuit()
    {
        if (confirmPanelQuit != null)
            confirmPanelQuit.SetActive(false);
    }

    // =====================================================
    // BACKGROUND MENU
    // =====================================================

    public void OpenBackgrounds()
    {
        mainMenu.SetActive(false);
        backgroundMenu.SetActive(true);
        characterMenu.SetActive(false);
        gunsMenu.SetActive(false);
        settingsMenu.SetActive(false);
    }

    // =====================================================
    // CHARACTER MENU
    // =====================================================

    public void OpenCharacters()
    {
        mainMenu.SetActive(false);
        backgroundMenu.SetActive(false);
        characterMenu.SetActive(true);
        gunsMenu.SetActive(false);
        settingsMenu.SetActive(false);
    }

    // =====================================================
    // GUNS MENU
    // =====================================================

    public void OpenGuns()
    {
        mainMenu.SetActive(false);
        backgroundMenu.SetActive(false);
        characterMenu.SetActive(false);
        gunsMenu.SetActive(true);
        settingsMenu.SetActive(false);
    }

    // =====================================================
    // SETTINGS MENU
    // =====================================================

    public void OpenSettings()
    {
        mainMenu.SetActive(false);
        backgroundMenu.SetActive(false);
        characterMenu.SetActive(false);
        gunsMenu.SetActive(false);
        settingsMenu.SetActive(true);

        Debug.Log(
            "MainMenu: SETTINGS OPENED"
        );
    }

    // =====================================================
    // BACK TO MAIN MENU
    // =====================================================

    public void BackToMainMenu()
    {
        mainMenu.SetActive(true);
        backgroundMenu.SetActive(false);
        characterMenu.SetActive(false);
        gunsMenu.SetActive(false);
        settingsMenu.SetActive(false);

        if (confirmPanelQuit != null)
            confirmPanelQuit.SetActive(false);

        if (abilitiesUI != null)
            abilitiesUI.SetActive(false);

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayMenuMusic();
        }
    }

    // =====================================================
    // START GAME
    // =====================================================

    public void StartGame()
    {
        mainMenu.SetActive(false);
        backgroundMenu.SetActive(false);
        characterMenu.SetActive(false);
        gunsMenu.SetActive(false);
        settingsMenu.SetActive(false);

        if (confirmPanelQuit != null)
            confirmPanelQuit.SetActive(false);

        if (menuBackground != null)
            menuBackground.SetActive(false);

        if (ammoText != null)
            ammoText.SetActive(true);

        if (abilitiesUI != null)
            abilitiesUI.SetActive(true);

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

    // =====================================================
    // QUIT GAME
    // =====================================================

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}