using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackCooldown = 1f;

    private float nextAttackTime;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (Time.time < nextAttackTime)
            return;

        if (collision.gameObject.CompareTag("Player1"))
        {
            Health health = collision.gameObject.GetComponent<Health>();

            if (health != null)
            {
                health.TakeDamage(damage);
                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }
}
