using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class GameOverUI : MonoBehaviour
{
    public static GameOverUI Instance;

    [Header("Normal Round UI")]
    public GameObject uiPanel;
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI runSavedText;

    [Header("Boss Warning UI")]
    public GameObject bossWarningPanel;
    public TextMeshProUGUI bossWarningText;
    public TextMeshProUGUI bossRoundText;

    [Header("Boss HP UI")]
    public GameObject bossHPUI;

    [Header("Final Menu")]
    public GameObject finalMenu;
    public TextMeshProUGUI finalTitle;

    private GameObject playAgainObject;
    private GameObject quitObject;

    private bool isRoundEnding = false;

    // =====================================================
    // AWAKE
    // =====================================================

    private void Awake()
    {
        Instance = this;

        FindFinalMenuObjects();

        if (finalMenu != null)
            finalMenu.SetActive(false);

        if (bossWarningPanel != null)
            bossWarningPanel.SetActive(false);

        if (bossHPUI != null)
            bossHPUI.SetActive(false);
    }

    // =====================================================
    // FIND FINAL MENU
    // =====================================================

    private void FindFinalMenuObjects()
    {
        if (finalMenu == null)
        {
            GameObject[] allObjects =
                Resources.FindObjectsOfTypeAll<GameObject>();

            foreach (GameObject obj in allObjects)
            {
                if (obj.name == "FinalTitleMenu" &&
                    obj.hideFlags == HideFlags.None &&
                    obj.scene.isLoaded)
                {
                    finalMenu = obj;
                    break;
                }
            }
        }

        if (finalMenu == null)
        {
            Debug.LogError(
                "GameOverUI: FinalTitleMenu не знайдений на сцені!"
            );

            return;
        }

        Transform[] objects =
            finalMenu.GetComponentsInChildren<Transform>(true);

        foreach (Transform obj in objects)
        {
            string objectName =
                obj.name.ToLower();

            if (objectName.Contains("finaltitle") &&
                !objectName.Contains("menu"))
            {
                TextMeshProUGUI text =
                    obj.GetComponent<TextMeshProUGUI>();

                if (text != null)
                    finalTitle = text;
            }

            if (objectName.Contains("playagain"))
            {
                playAgainObject = obj.gameObject;
            }

            if (objectName.Contains("quit"))
            {
                quitObject = obj.gameObject;
            }
        }

        SetupButtons();
    }

    // =====================================================
    // BUTTON SETUP
    // =====================================================

    private void SetupButtons()
    {
        if (playAgainObject != null)
        {
            SetupButtonComponent(
                playAgainObject,
                PlayAgain,
                new Color32(0, 150, 255, 255)
            );
        }

        if (quitObject != null)
        {
            SetupButtonComponent(
                quitObject,
                QuitGame,
                new Color32(255, 100, 100, 255)
            );
        }
    }

    private void SetupButtonComponent(
        GameObject obj,
        UnityEngine.Events.UnityAction action,
        Color hoverColor)
    {
        Button button =
            obj.GetComponent<Button>();

        if (button == null)
            button = obj.AddComponent<Button>();

        TextMeshProUGUI tmpText =
            obj.GetComponentInChildren<TextMeshProUGUI>(true);

        if (tmpText != null)
            tmpText.raycastTarget = true;

        Image img =
            obj.GetComponent<Image>();

        if (img != null)
            img.raycastTarget = true;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);

        AddHoverEffect(
            obj,
            hoverColor,
            Color.white
        );
    }

    private void AddHoverEffect(
        GameObject buttonObj,
        Color hoverColor,
        Color normalColor)
    {
        TextMeshProUGUI tmpText =
            buttonObj.GetComponentInChildren<TextMeshProUGUI>(true);

        ButtonHoverEffect hoverEffect =
            buttonObj.GetComponent<ButtonHoverEffect>();

        if (hoverEffect == null)
        {
            hoverEffect =
                buttonObj.AddComponent<ButtonHoverEffect>();
        }

        hoverEffect.Initialize(
            tmpText,
            hoverColor,
            normalColor
        );
    }

    // =====================================================
    // PLAYER DIED
    // =====================================================

    public void TriggerGameOver()
    {
        if (isRoundEnding)
            return;

        isRoundEnding = true;

        StopAllCoroutines();

        if (RunManager.Instance == null)
        {
            isRoundEnding = false;
            return;
        }

        RunManager.Instance.consecutiveLosses++;

        RunManager.Instance.SaveCurrentRun();

        Time.timeScale = 0f;

        CleanUpOldEnemiesAndBullets();

        // ---------------------------------------------
        // TWO LOSSES = FINAL MENU
        // ---------------------------------------------

        if (
            RunManager.Instance.consecutiveLosses >= 2
        )
        {
            ShowFinalGameOver();
            return;
        }

        // ---------------------------------------------
        // FIRST LOSS = RETRY + GHOST
        // ---------------------------------------------

        StartCoroutine(
            ShowRetrySequence()
        );
    }

    // =====================================================
    // RETRY SEQUENCE
    // =====================================================

    private IEnumerator ShowRetrySequence()
    {
        HideBossWarning();

        if (bossHPUI != null)
            bossHPUI.SetActive(false);

        if (uiPanel != null)
            uiPanel.SetActive(true);

        if (statusText != null)
        {
            statusText.text =
                "<color=red>GAME OVER</color>";
        }

        if (runSavedText != null)
        {
            runSavedText.text =
                "<color=#3399FF>RUN SAVED</color>";

            runSavedText.gameObject.SetActive(true);
        }

        yield return new WaitForSecondsRealtime(
            1.5f
        );

        if (runSavedText != null)
            runSavedText.gameObject.SetActive(false);

        if (statusText != null)
            statusText.text = "3";

        yield return new WaitForSecondsRealtime(
            1f
        );

        if (statusText != null)
            statusText.text = "2";

        yield return new WaitForSecondsRealtime(
            1f
        );

        if (statusText != null)
            statusText.text = "1";

        yield return new WaitForSecondsRealtime(
            1f
        );

        if (uiPanel != null)
            uiPanel.SetActive(false);

        Time.timeScale = 1f;

        isRoundEnding = false;

        RunManager.Instance.RetryCurrentRound();
    }

    // =====================================================
    // NORMAL ENEMY DEFEATED
    // =====================================================

    public void TriggerRoundCleared()
    {
        if (isRoundEnding)
            return;

        isRoundEnding = true;

        StopAllCoroutines();

        Time.timeScale = 0f;

        CleanUpOldEnemiesAndBullets();

        if (bossHPUI != null)
            bossHPUI.SetActive(false);

        RunManager.Instance.consecutiveLosses = 0;

        StartCoroutine(
            ShowRoundClearedSequence()
        );
    }

    // =====================================================
    // NORMAL ROUND CLEARED
    // =====================================================

    private IEnumerator ShowRoundClearedSequence()
    {
        HideBossWarning();

        if (uiPanel != null)
            uiPanel.SetActive(true);

        if (statusText != null)
        {
            statusText.text =
                "<color=green>ROUND CLEARED!</color>";
        }

        if (runSavedText != null)
        {
            runSavedText.text =
                "<color=yellow>ROUND " +
                (
                    RunManager.Instance.currentRound + 1
                ) +
                "</color>";

            runSavedText.gameObject.SetActive(true);
        }

        yield return new WaitForSecondsRealtime(
            1f
        );

        if (runSavedText != null)
            runSavedText.gameObject.SetActive(false);

        // ---------------------------------------------
        // NEXT ROUND NUMBER
        // ---------------------------------------------

        int nextRound =
            RunManager.Instance.currentRound + 1;

        // ---------------------------------------------
        // BOSS NEXT ROUND
        // ---------------------------------------------

        if (IsBossRound(nextRound))
        {
            if (uiPanel != null)
                uiPanel.SetActive(false);

            yield return StartCoroutine(
                ShowBossWarningSequence(
                    nextRound
                )
            );

            Time.timeScale = 1f;

            isRoundEnding = false;

            RunManager.Instance.StartNextRound();

            yield break;
        }

        // ---------------------------------------------
        // NORMAL NEXT ROUND
        // ---------------------------------------------

        if (statusText != null)
            statusText.text = "3";

        yield return new WaitForSecondsRealtime(
            1f
        );

        if (statusText != null)
            statusText.text = "2";

        yield return new WaitForSecondsRealtime(
            1f
        );

        if (statusText != null)
            statusText.text = "1";

        yield return new WaitForSecondsRealtime(
            1f
        );

        if (uiPanel != null)
            uiPanel.SetActive(false);

        Time.timeScale = 1f;

        isRoundEnding = false;

        RunManager.Instance.StartNextRound();
    }

    // =====================================================
    // BOSS DEFEATED
    // =====================================================

    public void TriggerBossDefeated()
    {
        if (isRoundEnding)
            return;

        isRoundEnding = true;

        StopAllCoroutines();

        Time.timeScale = 0f;

        CleanUpOldEnemiesAndBullets();

        RunManager.Instance.consecutiveLosses = 0;

        if (bossHPUI != null)
            bossHPUI.SetActive(false);

        StartCoroutine(
            ShowBossDefeatedSequence()
        );
    }

    // =====================================================
    // BOSS DEFEATED SEQUENCE
    // =====================================================

    private IEnumerator ShowBossDefeatedSequence()
    {
        HideBossWarning();

        if (uiPanel != null)
            uiPanel.SetActive(true);

        if (statusText != null)
        {
            statusText.text =
                "<color=#FFAA00>BOSS DEFEATED!</color>";
        }

        if (runSavedText != null)
        {
            runSavedText.text =
                "<color=yellow>ROUND " +
                (
                    RunManager.Instance.currentRound + 1
                ) +
                "</color>";

            runSavedText.gameObject.SetActive(true);
        }

        yield return new WaitForSecondsRealtime(
            1.5f
        );

        if (runSavedText != null)
            runSavedText.gameObject.SetActive(false);

        int nextRound =
            RunManager.Instance.currentRound + 1;

        if (IsBossRound(nextRound))
        {
            if (uiPanel != null)
                uiPanel.SetActive(false);

            yield return StartCoroutine(
                ShowBossWarningSequence(
                    nextRound
                )
            );
        }
        else
        {
            if (statusText != null)
                statusText.text = "3";

            yield return new WaitForSecondsRealtime(
                1f
            );

            if (statusText != null)
                statusText.text = "2";

            yield return new WaitForSecondsRealtime(
                1f
            );

            if (statusText != null)
                statusText.text = "1";

            yield return new WaitForSecondsRealtime(
                1f
            );
        }

        if (uiPanel != null)
            uiPanel.SetActive(false);

        Time.timeScale = 1f;

        isRoundEnding = false;

        RunManager.Instance.StartNextRound();
    }

    // =====================================================
    // BOSS WARNING
    // =====================================================

    private IEnumerator ShowBossWarningSequence(
        int bossRound)
    {
        Time.timeScale = 0f;

        if (uiPanel != null)
            uiPanel.SetActive(false);

        if (bossHPUI != null)
            bossHPUI.SetActive(false);

        if (bossWarningPanel != null)
            bossWarningPanel.SetActive(true);

        if (bossWarningText != null)
        {
            bossWarningText.text =
                "<color=red>BOSS</color>";
        }

        if (bossRoundText != null)
        {
            bossRoundText.text =
                "ROUND " +
                bossRound;
        }

        Debug.Log(
            "BOSS WARNING | ROUND = " +
            bossRound
        );

        yield return new WaitForSecondsRealtime(
            1.5f
        );

        if (bossWarningText != null)
            bossWarningText.text = "3";

        yield return new WaitForSecondsRealtime(
            1f
        );

        if (bossWarningText != null)
            bossWarningText.text = "2";

        yield return new WaitForSecondsRealtime(
            1f
        );

        if (bossWarningText != null)
            bossWarningText.text = "1";

        yield return new WaitForSecondsRealtime(
            1f
        );

        HideBossWarning();

        Debug.Log(
            "BOSS WARNING FINISHED | ROUND = " +
            bossRound
        );
    }

    // =====================================================
    // IS BOSS ROUND
    // =====================================================

    private bool IsBossRound(int round)
    {
        if (RunManager.Instance == null)
            return false;

        // RunManager currently uses every 5 rounds.
        // This also protects us if the value changes later.
        int bossEvery =
            5;

        return (
            bossEvery > 0 &&
            round % bossEvery == 0
        );
    }

    // =====================================================
    // HIDE BOSS WARNING
    // =====================================================

    private void HideBossWarning()
    {
        if (bossWarningPanel != null)
            bossWarningPanel.SetActive(false);
    }

    // =====================================================
    // FINAL GAME OVER
    // =====================================================

    private void ShowFinalGameOver()
    {
        Time.timeScale = 0f;

        HideBossWarning();

        if (bossHPUI != null)
            bossHPUI.SetActive(false);

        if (uiPanel != null)
            uiPanel.SetActive(false);

        FindFinalMenuObjects();

        if (finalMenu == null)
        {
            Debug.LogError(
                "GameOverUI: FinalTitleMenu не знайдений!"
            );

            return;
        }

        finalMenu.SetActive(true);

        if (finalTitle != null)
        {
            finalTitle.text =
                "DON'T DIE TWICE";

            finalTitle.color =
                Color.red;

            finalTitle.alignment =
                TextAlignmentOptions.Center;

            RectTransform title =
                finalTitle.GetComponent<RectTransform>();

            title.anchorMin =
                new Vector2(0.5f, 0.5f);

            title.anchorMax =
                new Vector2(0.5f, 0.5f);

            title.pivot =
                new Vector2(0.5f, 0.5f);

            title.anchoredPosition =
                new Vector2(0f, 150f);

            title.sizeDelta =
                new Vector2(700f, 100f);

            finalTitle.fontSize = 60;
        }

        if (playAgainObject != null)
        {
            playAgainObject.SetActive(true);

            RectTransform rect =
                playAgainObject.GetComponent<RectTransform>();

            rect.anchorMin =
                new Vector2(0.5f, 0.5f);

            rect.anchorMax =
                new Vector2(0.5f, 0.5f);

            rect.pivot =
                new Vector2(0.5f, 0.5f);

            rect.anchoredPosition =
                new Vector2(0f, 20f);

            rect.sizeDelta =
                new Vector2(220f, 60f);

            TextMeshProUGUI text =
                playAgainObject.GetComponentInChildren<TextMeshProUGUI>(
                    true
                );

            if (text != null)
            {
                text.text =
                    "PLAY AGAIN";

                text.alignment =
                    TextAlignmentOptions.Center;
            }
        }

        if (quitObject != null)
        {
            quitObject.SetActive(true);

            RectTransform rect =
                quitObject.GetComponent<RectTransform>();

            rect.anchorMin =
                new Vector2(0.5f, 0.5f);

            rect.anchorMax =
                new Vector2(0.5f, 0.5f);

            rect.pivot =
                new Vector2(0.5f, 0.5f);

            rect.anchoredPosition =
                new Vector2(0f, -70f);

            rect.sizeDelta =
                new Vector2(220f, 60f);

            TextMeshProUGUI text =
                quitObject.GetComponentInChildren<TextMeshProUGUI>(
                    true
                );

            if (text != null)
            {
                text.text =
                    "QUIT";

                text.alignment =
                    TextAlignmentOptions.Center;
            }
        }
    }

    // =====================================================
    // PLAY AGAIN
    // =====================================================

    private void PlayAgain()
    {
        Time.timeScale = 1f;

        Scene currentScene =
            SceneManager.GetActiveScene();

        SceneManager.LoadScene(
            currentScene.buildIndex
        );
    }

    // =====================================================
    // QUIT
    // =====================================================

    private void QuitGame()
    {
        Debug.Log(
            "QUIT GAME"
        );

        Time.timeScale = 1f;

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // =====================================================
    // CLEANUP
    // =====================================================

    private void CleanUpOldEnemiesAndBullets()
    {
        GameObject[] allObjects =
            FindObjectsByType<GameObject>(
                FindObjectsInactive.Exclude
            );

        foreach (GameObject obj in allObjects)
        {
            if (obj == null)
                continue;

            if (
                obj.name == "EnemySpawn" ||
                obj.name == "PlayerSpawn"
            )
            {
                continue;
            }

            // Do NOT destroy Ghost here.
            // Ghost is needed for retry.
            if (obj.CompareTag("Ghost"))
                continue;

            if (
                obj.name.Contains("Bullet")
            )
            {
                Destroy(obj);
            }
        }
    }
}

// =========================================================
// BUTTON HOVER
// =========================================================

public class ButtonHoverEffect :
    MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    private TextMeshProUGUI tmpText;

    private Color hoverColor;
    private Color normalColor;

    public void Initialize(
        TextMeshProUGUI text,
        Color hover,
        Color normal)
    {
        tmpText = text;

        hoverColor = hover;
        normalColor = normal;

        if (tmpText != null)
            normalColor = tmpText.color;
    }

    public void OnPointerEnter(
        PointerEventData eventData)
    {
        if (tmpText != null)
            tmpText.color = hoverColor;
    }

    public void OnPointerExit(
        PointerEventData eventData)
    {
        if (tmpText != null)
            tmpText.color = normalColor;
    }
}
