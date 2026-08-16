using UnityEngine;

public class EnemyBulletDamage : MonoBehaviour
{
    private float damage;

    // Хто випустив кулю.
    private GameObject shooter;

    public void SetDamage(float newDamage)
    {
        damage = newDamage;
    }

    public void SetShooter(GameObject newShooter)
    {
        shooter = newShooter;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleHit(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleHit(collision.collider);
    }

    private void HandleHit(Collider2D other)
    {
        if (other == null)
            return;

        // ==========================================
        // ЗНАХОДИМО ROOT ОБ'ЄКТ
        // ==========================================

        GameObject target =
            GetRootObject(other);

        if (target == null)
            return;

        // ==========================================
        // ENEMY → ENEMY
        // ==========================================
        // Куля ворога ніколи не наносить
        // damage іншому ворогу.

        if (IsEnemy(target))
        {
            Destroy(gameObject);
            return;
        }

        // ==========================================
        // PLAYER
        // ==========================================

        if (target.CompareTag("Player1"))
        {
            target.SendMessage(
                "TakeDamage",
                damage,
                SendMessageOptions.DontRequireReceiver
            );

            Destroy(gameObject);
            return;
        }
    }

    // ==========================================
    // FIND ROOT
    // ==========================================

    private GameObject GetRootObject(
        Collider2D collider)
    {
        if (collider == null)
            return null;

        // Якщо collider знаходиться
        // на самому Enemy.
        if (collider.CompareTag("Enemy"))
            return collider.gameObject;

        // Шукаємо Health у батьків.
        Health health =
            collider.GetComponentInParent<Health>();

        if (health != null)
        {
            return health.gameObject;
        }

        // Якщо це Player.
        Transform root =
            collider.transform.root;

        if (root != null)
            return root.gameObject;

        return collider.gameObject;
    }

    // ==========================================
    // IS ENEMY
    // ==========================================

    private bool IsEnemy(GameObject target)
    {
        if (target == null)
            return false;

        // Основний варіант.
        if (target.CompareTag("Enemy"))
            return true;

        // Додатковий захист:
        // якщо на root є Health і назва
        // містить Enemy.
        if (target.GetComponent<Health>() != null &&
            target.name.Contains("Enemy"))
        {
            return true;
        }

        return false;
    }
}




