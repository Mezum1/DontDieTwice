using UnityEngine;
using UnityEngine.UI;

public class WorldHealthBar : MonoBehaviour
{
    [SerializeField] private bool isPlayerBar;

    private Slider healthSlider;
    private Health health;
    private Transform target;

    private void Awake()
    {
        healthSlider = GetComponent<Slider>();

        if (healthSlider == null)
        {
            healthSlider = GetComponentInChildren<Slider>(true);
        }
    }

    private void Start()
    {
        FindTarget();

        Invoke(nameof(FindTarget), 0.1f);
        Invoke(nameof(FindTarget), 0.5f);
    }

    private void Update()
    {
        if (health == null || target == null)
        {
            FindTarget();
            return;
        }

        if (!target.gameObject.activeInHierarchy)
        {
            FindTarget();
            return;
        }

        if (healthSlider != null)
        {
            healthSlider.maxValue = health.MaxHealth;
            healthSlider.value = health.CurrentHealth;
        }

        transform.position =
            target.position + new Vector3(0f, 1.2f, 0f);

        // Полоска завжди рівна
        transform.rotation = Quaternion.identity;
    }

    private void FindTarget()
    {
        health = null;
        target = null;

        // Якщо HealthBar знаходиться всередині Player або Enemy
        Health parentHealth = GetComponentInParent<Health>();

        if (parentHealth != null)
        {
            health = parentHealth;
            target = parentHealth.transform;
            SetupHealthBar();
            return;
        }

        // =========================
        // PLAYER
        // =========================
        if (isPlayerBar)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player1");

            // Якщо Player1 не знайдений,
            // шукаємо першого Player по назві
            if (player == null)
            {
                player = GameObject.Find("Player");
            }

            // Додатковий пошук Player
            if (player == null)
            {
                Health[] allHealths =
                    FindObjectsByType<Health>(
                        FindObjectsInactive.Include,
                        FindObjectsSortMode.None
                    );

                foreach (Health h in allHealths)
                {
                    if (h == null)
                        continue;

                    if (h.CompareTag("Enemy"))
                        continue;

                    if (h.gameObject.name.Contains("Enemy"))
                        continue;

                    if (h.gameObject.name.Contains("Ghost"))
                        continue;

                    if (h.gameObject.name.Contains("Player"))
                    {
                        player = h.gameObject;
                        break;
                    }
                }
            }

            if (player != null)
            {
                Health playerHealth =
                    player.GetComponent<Health>();

                if (playerHealth != null)
                {
                    health = playerHealth;
                    target = player.transform;

                    // Щоб перший Player теж отримав правильний тег
                    if (!player.CompareTag("Player1"))
                    {
                        player.tag = "Player1";
                    }
                }
            }
        }

        // =========================
        // ENEMY
        // =========================
        else
        {
            EnemyAI enemy =
                FindFirstObjectByType<EnemyAI>();

            if (enemy != null)
            {
                Health enemyHealth =
                    enemy.GetComponent<Health>();

                if (enemyHealth != null)
                {
                    health = enemyHealth;
                    target = enemy.transform;
                }
            }
        }

        SetupHealthBar();
    }

    private void SetupHealthBar()
    {
        if (health != null && healthSlider != null)
        {
            healthSlider.maxValue = health.MaxHealth;
            healthSlider.value = health.CurrentHealth;
        }
    }
}