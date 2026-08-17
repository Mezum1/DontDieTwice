using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthHUD : MonoBehaviour
{
    [Header("Enemy UI")]
    [SerializeField] private GameObject enemyHPUI;
    [SerializeField] private TextMeshProUGUI enemyNameText;
    [SerializeField] private Slider enemyHPBar;
    [SerializeField] private TextMeshProUGUI enemyHPText;

    [Header("Boss UI")]
    [SerializeField] private GameObject bossHPUI;
    [SerializeField] private TextMeshProUGUI bossNameText;
    [SerializeField] private Slider bossHPBar;
    [SerializeField] private TextMeshProUGUI bossHPText;

    [Header("Player UI")]
    [SerializeField] private TextMeshProUGUI playerNameText;
    [SerializeField] private Slider playerHPBar;
    [SerializeField] private TextMeshProUGUI playerHPText;

    private Health currentEnemyHealth;
    private EnemyInfo currentEnemyInfo;

    private Health playerHealth;

    private bool gameStarted;

    private void Start()
    {
        Debug.Log("HealthHUD: START");

        HideEnemyUI();
        HideBossUI();
        HidePlayerUI();
    }

    private void Update()
    {
        if (!gameStarted)
            return;

        FindPlayer();
        FindEnemy();
    }

    public void ShowPlayerHUD()
    {
        gameStarted = true;

        Debug.Log("HealthHUD: GAME STARTED");

        ShowPlayerUI();

        FindPlayer();
        FindEnemy();

        UpdatePlayerUI();
        UpdateEnemyUI();
    }

    // =====================================================
    // PLAYER
    // =====================================================

    private void FindPlayer()
    {
        GameObject player =
            GameObject.FindGameObjectWithTag("Player1");

        if (player == null)
            return;

        Health health =
            player.GetComponent<Health>();

        if (health == null)
            return;

        if (playerHealth == health)
            return;

        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -=
                OnPlayerHealthChanged;
        }

        playerHealth = health;

        playerHealth.OnHealthChanged +=
            OnPlayerHealthChanged;

        Debug.Log(
            "HealthHUD: Player connected = " +
            player.name
        );

        UpdatePlayerUI();
    }

    // =====================================================
    // FIND ENEMY
    // =====================================================

    private void FindEnemy()
    {
        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag("Enemy");

        if (enemies == null ||
            enemies.Length == 0)
        {
            return;
        }

        Health foundEnemy = null;

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null)
                continue;

            if (!enemy.activeInHierarchy)
                continue;

            Health health =
                enemy.GetComponent<Health>();

            if (health == null)
                continue;

            foundEnemy = health;
            break;
        }

        if (foundEnemy == null)
            return;

        Boss boss =
            foundEnemy.GetComponent<Boss>();

        if (boss != null)
        {
            ShowBossUI();

            Debug.Log(
                "HealthHUD: BOSS FOUND = " +
                foundEnemy.gameObject.name
            );
        }
        else
        {
            ShowEnemyUI();

            Debug.Log(
                "HealthHUD: NORMAL ENEMY FOUND = " +
                foundEnemy.gameObject.name
            );
        }

        if (currentEnemyHealth == foundEnemy)
        {
            UpdateEnemyUI();
            return;
        }

        if (currentEnemyHealth != null)
        {
            currentEnemyHealth.OnHealthChanged -=
                OnEnemyHealthChanged;
        }

        currentEnemyHealth = foundEnemy;

        currentEnemyInfo =
            foundEnemy.GetComponent<EnemyInfo>();

        currentEnemyHealth.OnHealthChanged +=
            OnEnemyHealthChanged;

        Debug.Log(
            "HealthHUD: Enemy connected = " +
            foundEnemy.gameObject.name +
            " | HP = " +
            foundEnemy.CurrentHealth +
            "/" +
            foundEnemy.MaxHealth
        );

        UpdateEnemyUI();
    }

    // =====================================================
    // NORMAL ENEMY UI
    // =====================================================

    private void ShowEnemyUI()
    {
        if (enemyHPUI != null)
            enemyHPUI.SetActive(true);

        if (bossHPUI != null)
            bossHPUI.SetActive(false);

        if (enemyNameText != null)
            enemyNameText.gameObject.SetActive(true);

        if (enemyHPBar != null)
            enemyHPBar.gameObject.SetActive(true);

        if (enemyHPText != null)
            enemyHPText.gameObject.SetActive(true);
    }

    // =====================================================
    // BOSS UI
    // =====================================================

    private void ShowBossUI()
    {
        if (enemyHPUI != null)
            enemyHPUI.SetActive(false);

        if (bossHPUI != null)
            bossHPUI.SetActive(true);

        if (bossNameText != null)
            bossNameText.gameObject.SetActive(true);

        if (bossHPBar != null)
            bossHPBar.gameObject.SetActive(true);

        if (bossHPText != null)
            bossHPText.gameObject.SetActive(true);
    }

    private void HideEnemyUI()
    {
        if (enemyHPUI != null)
            enemyHPUI.SetActive(false);
    }

    private void HideBossUI()
    {
        if (bossHPUI != null)
            bossHPUI.SetActive(false);
    }

    // =====================================================
    // ENEMY HEALTH
    // =====================================================

    private void OnEnemyHealthChanged(
        float current,
        float max
    )
    {
        UpdateEnemyUI();
    }

    private void UpdateEnemyUI()
    {
        if (!gameStarted)
            return;

        if (currentEnemyHealth == null)
            return;

        if (!currentEnemyHealth.gameObject.activeInHierarchy)
            return;

        Boss boss =
            currentEnemyHealth.GetComponent<Boss>();

        bool isBoss =
            boss != null;

        if (isBoss)
        {
            ShowBossUI();
        }
        else
        {
            ShowEnemyUI();
        }

        float current =
            currentEnemyHealth.CurrentHealth;

        float max =
            currentEnemyHealth.MaxHealth;

        // =================================================
        // NORMAL ENEMY
        // =================================================

        if (!isBoss)
        {
            if (enemyHPBar != null)
            {
                enemyHPBar.minValue = 0f;
                enemyHPBar.maxValue = max;
                enemyHPBar.value = current;
            }

            if (enemyHPText != null)
            {
                enemyHPText.text =
                    Mathf.CeilToInt(current) +
                    " / " +
                    Mathf.CeilToInt(max);
            }

            if (enemyNameText != null)
            {
                if (currentEnemyInfo != null)
                {
                    enemyNameText.text =
                        currentEnemyInfo.EnemyName;
                }
                else
                {
                    enemyNameText.text =
                        "ENEMY";
                }
            }
        }

        // =================================================
        // BOSS
        // =================================================

        else
        {
            if (bossHPBar != null)
            {
                bossHPBar.minValue = 0f;
                bossHPBar.maxValue = max;
                bossHPBar.value = current;
            }

            if (bossHPText != null)
            {
                bossHPText.text =
                    Mathf.CeilToInt(current) +
                    " / " +
                    Mathf.CeilToInt(max);
            }

            if (bossNameText != null)
            {
                if (currentEnemyInfo != null)
                {
                    bossNameText.text =
                        currentEnemyInfo.EnemyName;
                }
                else
                {
                    bossNameText.text =
                        "BOSS";
                }
            }
        }
    }

    // =====================================================
    // PLAYER HEALTH
    // =====================================================

    private void OnPlayerHealthChanged(
        float current,
        float max
    )
    {
        UpdatePlayerUI();
    }

    private void UpdatePlayerUI()
    {
        if (playerHealth == null)
            return;

        float current =
            playerHealth.CurrentHealth;

        float max =
            playerHealth.MaxHealth;

        if (playerHPBar != null)
        {
            playerHPBar.gameObject.SetActive(true);

            playerHPBar.minValue = 0f;
            playerHPBar.maxValue = max;
            playerHPBar.value = current;
        }

        if (playerHPText != null)
        {
            playerHPText.gameObject.SetActive(true);

            playerHPText.text =
                Mathf.CeilToInt(current) +
                " / " +
                Mathf.CeilToInt(max);
        }

        if (playerNameText != null)
        {
            playerNameText.gameObject.SetActive(true);

            playerNameText.text =
                "PLAYER";
        }
    }

    // =====================================================
    // PLAYER UI
    // =====================================================

    private void ShowPlayerUI()
    {
        if (playerNameText != null)
            playerNameText.gameObject.SetActive(true);

        if (playerHPBar != null)
            playerHPBar.gameObject.SetActive(true);

        if (playerHPText != null)
            playerHPText.gameObject.SetActive(true);
    }

    private void HidePlayerUI()
    {
        if (playerHPBar != null)
            playerHPBar.gameObject.SetActive(false);

        if (playerNameText != null)
            playerNameText.gameObject.SetActive(false);

        if (playerHPText != null)
            playerHPText.gameObject.SetActive(false);
    }

    // =====================================================
    // CLEANUP
    // =====================================================

    private void OnDestroy()
    {
        if (currentEnemyHealth != null)
        {
            currentEnemyHealth.OnHealthChanged -=
                OnEnemyHealthChanged;
        }

        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -=
                OnPlayerHealthChanged;
        }
    }
}