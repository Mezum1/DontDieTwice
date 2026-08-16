using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    public float MaxHealth => maxHealth;

    public float CurrentHealth
    {
        get;
        private set;
    }

    public event Action<float, float> OnHealthChanged;

    private bool isDead;

    private Boss bossComponent;

    // =====================================================
    // AWAKE
    // =====================================================

    private void Awake()
    {
        CurrentHealth =
            maxHealth;

        isDead = false;

        bossComponent =
            GetComponent<Boss>();
    }

    // =====================================================
    // START
    // =====================================================

    private void Start()
    {
        // ---------------------------------------------
        // BOSS
        // ---------------------------------------------

        if (bossComponent != null)
        {
            SetupBossHealth();

            Debug.Log(
                gameObject.name +
                " | BOSS | ROUND " +
                GetCurrentRound() +
                " | MAX HP = " +
                maxHealth
            );

            OnHealthChanged?.Invoke(
                CurrentHealth,
                maxHealth
            );

            return;
        }

        // ---------------------------------------------
        // NORMAL ENEMY / SHOOTER / TANK
        // ---------------------------------------------

        if (
            CompareTag("Enemy") ||
            gameObject.name.Contains("Enemy")
        )
        {
            if (RunManager.Instance != null)
            {
                int round =
                    RunManager.Instance.currentRound;

                float bonusHP =
                    (round - 1) * 25f;

                SetMaxHealth(
                    maxHealth + bonusHP
                );

                Debug.Log(
                    gameObject.name +
                    " | ROUND " +
                    round +
                    " | MAX HP = " +
                    maxHealth
                );
            }
        }
    }

    // =====================================================
    // BOSS HEALTH
    // =====================================================

    private void SetupBossHealth()
    {
        int round =
            GetCurrentRound();

        float bonusHP =
            (round - 1) * 25f;

        SetMaxHealth(
            maxHealth + bonusHP
        );
    }

    // =====================================================
    // GET ROUND
    // =====================================================

    private int GetCurrentRound()
    {
        if (RunManager.Instance == null)
            return 1;

        return Mathf.Max(
            1,
            RunManager.Instance.currentRound
        );
    }

    // =====================================================
    // SET MAX HEALTH
    // =====================================================

    public void SetMaxHealth(
        float newMaxHealth)
    {
        maxHealth =
            Mathf.Max(
                1f,
                newMaxHealth
            );

        CurrentHealth =
            maxHealth;

        OnHealthChanged?.Invoke(
            CurrentHealth,
            maxHealth
        );
    }

    // =====================================================
    // TAKE DAMAGE
    // =====================================================

    public void TakeDamage(
        float damage)
    {
        if (isDead)
            return;

        if (damage <= 0f)
            return;

        CurrentHealth -=
            damage;

        CurrentHealth =
            Mathf.Clamp(
                CurrentHealth,
                0f,
                maxHealth
            );

        OnHealthChanged?.Invoke(
            CurrentHealth,
            maxHealth
        );

        Debug.Log(
            gameObject.name +
            " | DAMAGE = " +
            damage +
            " | HP = " +
            CurrentHealth +
            "/" +
            maxHealth
        );

        if (CurrentHealth <= 0f)
        {
            Die();
        }
    }

    // =====================================================
    // DIE
    // =====================================================

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        // =================================================
        // PLAYER
        // =================================================

        if (CompareTag("Player1"))
        {
            Debug.Log(
                "PLAYER DIED"
            );

            if (
                GameOverUI.Instance != null
            )
            {
                GameOverUI.Instance.TriggerGameOver();
            }

            gameObject.SetActive(false);

            return;
        }

        // =================================================
        // BOSS
        // =================================================

        if (bossComponent != null)
        {
            Debug.Log(
                "BOSS DEFEATED!"
            );

            if (
                GameOverUI.Instance != null
            )
            {
                GameOverUI.Instance.TriggerBossDefeated();
            }

            gameObject.SetActive(false);

            return;
        }

        // =================================================
        // NORMAL ENEMY / SHOOTER / TANK
        // =================================================

        if (
            CompareTag("Enemy") ||
            gameObject.name.Contains("Enemy")
        )
        {
            Debug.Log(
                "ENEMY DEFEATED = " +
                gameObject.name
            );

            if (
                GameOverUI.Instance != null
            )
            {
                GameOverUI.Instance.TriggerRoundCleared();
            }

            gameObject.SetActive(false);

            return;
        }

        // =================================================
        // OTHER
        // =================================================

        gameObject.SetActive(false);
    }
}



