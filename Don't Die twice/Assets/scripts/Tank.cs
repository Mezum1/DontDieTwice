using UnityEngine;

public class Tank : MonoBehaviour
{
    [Header("Tank Stats")]
    [SerializeField] private float baseHealth = 300f;

    [Header("Damage Reduction")]
    [Range(0f, 0.9f)]
    [SerializeField] private float damageReduction = 0.5f;

    public float BaseHealth => baseHealth;
    public float DamageReduction => damageReduction;

    public float GetReducedDamage(float damage)
    {
        if (damage <= 0f)
            return 0f;

        return damage * (1f - damageReduction);
    }
}

