using UnityEngine;

public class BulletDamage : MonoBehaviour
{
    [SerializeField] private float damage = 25f;

    [Header("Normal Hit Effect")]
    [SerializeField] private GameObject hitEffectPrefab;

    [Header("Tank Hit Effect")]
    [SerializeField] private GameObject tankHitEffectPrefab;

    [SerializeField] private float tankShieldDuration = 0.2f;

    public void SetDamage(float newDamage)
    {
        damage = newDamage;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player1") ||
            other.CompareTag("Ghost"))
        {
            return;
        }

        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
            return;
        }

        Health health =
            other.GetComponent<Health>();

        if (health == null)
            return;

        float finalDamage = damage;

        // ==========================================
        // TANK
        // ==========================================

        Tank tank =
            other.GetComponent<Tank>();

        if (tank != null)
        {
            finalDamage =
                tank.GetReducedDamage(damage);

            if (tankHitEffectPrefab != null)
            {
                GameObject effect =
                    Instantiate(
                        tankHitEffectPrefab,
                        tank.transform.position,
                        Quaternion.identity
                    );

                // Щит рухається разом з Tank
                effect.transform.SetParent(
                    tank.transform
                );

                effect.transform.localPosition =
                    Vector3.zero;

                Destroy(
                    effect,
                    tankShieldDuration
                );
            }

            Debug.Log(
                "TANK HIT: " +
                damage +
                " -> " +
                finalDamage +
                " damage"
            );
        }
        else
        {
            // ==========================================
            // NORMAL ENEMY HIT
            // ==========================================

            if (hitEffectPrefab != null)
            {
                GameObject effect =
                    Instantiate(
                        hitEffectPrefab,
                        transform.position,
                        Quaternion.identity
                    );

                Destroy(effect, 1f);
            }
        }

        health.TakeDamage(finalDamage);

        Destroy(gameObject);
    }
}




