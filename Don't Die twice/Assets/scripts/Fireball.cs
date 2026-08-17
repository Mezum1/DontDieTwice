using UnityEngine;

public class Fireball : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifetime = 3f;

    [Header("Damage")]
    [SerializeField] private float damage = 25f;

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;

    [Header("Impact Effect")]
    [SerializeField] private GameObject impactEffectPrefab;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb =
            GetComponent<Rigidbody2D>();

        if (audioSource == null)
        {
            audioSource =
                GetComponent<AudioSource>();
        }

        if (rb == null)
        {
            Debug.LogError(
                "Fireball: Rigidbody2D не знайдений!"
            );
        }

        if (audioSource == null)
        {
            Debug.LogWarning(
                "Fireball: AudioSource не знайдений!"
            );
        }
    }

    private void Start()
    {
        Destroy(
            gameObject,
            lifetime
        );

        if (rb != null)
        {
            rb.linearVelocity =
                transform.right *
                speed;
        }

        PlayFireballSound();
    }

    private void PlayFireballSound()
    {
        if (audioSource == null)
            return;

        audioSource.Play();
    }

    private void OnTriggerEnter2D(
        Collider2D other)
    {
        if (!other.CompareTag("Enemy"))
            return;

        Health enemyHealth =
            other.GetComponent<Health>();

        if (enemyHealth == null)
        {
            enemyHealth =
                other.GetComponentInParent<Health>();
        }

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(
                damage
            );

            Debug.Log(
                "FIREBALL HIT | " +
                "ENEMY = " +
                other.gameObject.name +
                " | DAMAGE = " +
                damage
            );
        }
        else
        {
            Debug.LogWarning(
                "Fireball: Health не знайдений на " +
                other.gameObject.name
            );
        }

        CreateImpactEffect();

        Destroy(gameObject);
    }

    private void CreateImpactEffect()
    {
        if (impactEffectPrefab == null)
            return;

        Instantiate(
            impactEffectPrefab,
            transform.position,
            Quaternion.identity
        );
    }
}