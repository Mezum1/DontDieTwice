using System.Collections;
using UnityEngine;

public class Boss : MonoBehaviour
{
    [Header("Burst Attack")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform burstPoint;

    [Header("Base Stats")]
    [SerializeField] private int baseBulletCount = 8;
    [SerializeField] private float baseBulletSpeed = 6f;
    [SerializeField] private float baseBulletDamage = 20f;
    [SerializeField] private float baseBurstCooldown = 5f;

    [Header("Scaling Per Boss")]
    [SerializeField] private int extraBulletsPerBoss = 2;
    [SerializeField] private float extraDamagePerBoss = 5f;
    [SerializeField] private float extraBulletSpeedPerBoss = 0.5f;
    [SerializeField] private float cooldownReductionPerBoss = 0.7f;

    [Header("Limits")]
    [SerializeField] private int maximumBulletCount = 20;
    [SerializeField] private float minimumBurstCooldown = 2f;
    [SerializeField] private float maximumBulletSpeed = 10f;

    [Header("Bullet Spawn")]
    [SerializeField] private float bulletSpawnOffset = 1f;

    [Header("Burst Timing")]
    [SerializeField] private float firstBurstDelay = 2f;

    [Header("Charge")]
    [SerializeField] private float chargeDuration = 0.8f;
    [SerializeField] private float visualPulseAmount = 0.15f;
    [SerializeField] private float visualPulseSpeed = 12f;

    [Header("Visual")]
    [SerializeField] private Transform bossVisual;
    [SerializeField] private ParticleSystem bossChargeEffect;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip bossChargeSound;
    [SerializeField] private AudioClip bossBurstSound;

    [Header("Rotation")]
    [SerializeField] private float burstRotationOffset = 0f;

    private float nextBurstTime;

    private bool firstBurstDone;
    private bool isCharging;

    private int currentBulletCount;
    private float currentBulletSpeed;
    private float currentBulletDamage;
    private float currentBurstCooldown;

    private EnemyAI enemyAI;

    private Vector3 originalVisualScale;

    // =====================================================
    // START
    // =====================================================

    private void Start()
    {
        CalculateBossScaling();

        enemyAI =
            GetComponent<EnemyAI>();

        if (bossVisual == null)
        {
            Transform visual =
                transform.Find("EnemyVisual");

            if (visual != null)
            {
                bossVisual = visual;
            }
        }

        if (bossVisual != null)
        {
            originalVisualScale =
                bossVisual.localScale;
        }

        if (audioSource == null)
        {
            audioSource =
                GetComponent<AudioSource>();
        }

        nextBurstTime =
            Time.time +
            firstBurstDelay;

        firstBurstDone = false;

        Debug.Log(
            "BOSS STARTED | " +
            "ROUND = " +
            GetCurrentRound() +
            " | BULLETS = " +
            currentBulletCount +
            " | SPEED = " +
            currentBulletSpeed +
            " | DAMAGE = " +
            currentBulletDamage +
            " | COOLDOWN = " +
            currentBurstCooldown
        );
    }

    // =====================================================
    // UPDATE
    // =====================================================

    private void Update()
    {
        if (isCharging)
            return;

        if (!firstBurstDone)
        {
            if (Time.time >= nextBurstTime)
            {
                firstBurstDone = true;

                StartCoroutine(
                    ChargeAndBurst()
                );
            }

            return;
        }

        if (Time.time >= nextBurstTime)
        {
            StartCoroutine(
                ChargeAndBurst()
            );

            nextBurstTime =
                Time.time +
                currentBurstCooldown;
        }
    }

    // =====================================================
    // CHARGE + BURST
    // =====================================================

    private IEnumerator ChargeAndBurst()
    {
        if (isCharging)
            yield break;

        isCharging = true;

        // -------------------------------------------------
        // STOP MOVEMENT
        // -------------------------------------------------

        if (enemyAI != null)
        {
            enemyAI.enabled = false;
        }

        Debug.Log(
            "BOSS: CHARGING..."
        );

        // -------------------------------------------------
        // CHARGE SOUND
        // -------------------------------------------------

        if (
            audioSource != null &&
            bossChargeSound != null
        )
        {
            audioSource.PlayOneShot(
                bossChargeSound
            );
        }

        // -------------------------------------------------
        // CHARGE PARTICLES
        // -------------------------------------------------

        if (bossChargeEffect != null)
        {
            bossChargeEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            bossChargeEffect.Play();
        }

        // -------------------------------------------------
        // CHARGE ANIMATION
        // -------------------------------------------------

        float startTime =
            Time.time;

        while (
            Time.time <
            startTime +
            chargeDuration
        )
        {
            AnimateBossCharge();

            yield return null;
        }

        // -------------------------------------------------
        // RESET VISUAL
        // -------------------------------------------------

        if (bossVisual != null)
        {
            bossVisual.localScale =
                originalVisualScale;
        }

        // -------------------------------------------------
        // STOP PARTICLES
        // -------------------------------------------------

        if (bossChargeEffect != null)
        {
            bossChargeEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );
        }

        // -------------------------------------------------
        // BURST SOUND
        // -------------------------------------------------

        if (
            audioSource != null &&
            bossBurstSound != null
        )
        {
            audioSource.PlayOneShot(
                bossBurstSound
            );
        }

        // -------------------------------------------------
        // BURST
        // -------------------------------------------------

        UseBurstAttack();

        Debug.Log(
            "BOSS: BURST FINISHED"
        );

        // -------------------------------------------------
        // ENABLE MOVEMENT
        // -------------------------------------------------

        if (enemyAI != null)
        {
            enemyAI.enabled = true;
        }

        isCharging = false;

        nextBurstTime =
            Time.time +
            currentBurstCooldown;
    }

    // =====================================================
    // CHARGE ANIMATION
    // =====================================================

    private void AnimateBossCharge()
    {
        if (bossVisual == null)
            return;

        float pulse =
            Mathf.Sin(
                Time.time *
                visualPulseSpeed
            );

        float scaleMultiplier =
            1f +
            (
                pulse *
                visualPulseAmount
            );

        bossVisual.localScale =
            originalVisualScale *
            scaleMultiplier;
    }

    // =====================================================
    // BOSS SCALING
    // =====================================================

    private void CalculateBossScaling()
    {
        int round =
            GetCurrentRound();

        // Boss rounds:
        // 5  = Boss #1
        // 10 = Boss #2
        // 15 = Boss #3
        // 20 = Boss #4

        int bossNumber =
            Mathf.Max(
                1,
                round / 5
            );

        int scalingLevel =
            bossNumber - 1;

        // -------------------------------------------------
        // BULLET COUNT
        // -------------------------------------------------

        currentBulletCount =
            baseBulletCount +
            (
                extraBulletsPerBoss *
                scalingLevel
            );

        currentBulletCount =
            Mathf.Clamp(
                currentBulletCount,
                1,
                maximumBulletCount
            );

        // -------------------------------------------------
        // BULLET DAMAGE
        // -------------------------------------------------

        currentBulletDamage =
            baseBulletDamage +
            (
                extraDamagePerBoss *
                scalingLevel
            );

        // -------------------------------------------------
        // BULLET SPEED
        // -------------------------------------------------

        currentBulletSpeed =
            baseBulletSpeed +
            (
                extraBulletSpeedPerBoss *
                scalingLevel
            );

        currentBulletSpeed =
            Mathf.Min(
                currentBulletSpeed,
                maximumBulletSpeed
            );

        // -------------------------------------------------
        // BURST COOLDOWN
        // -------------------------------------------------

        currentBurstCooldown =
            baseBurstCooldown -
            (
                cooldownReductionPerBoss *
                scalingLevel
            );

        currentBurstCooldown =
            Mathf.Max(
                minimumBurstCooldown,
                currentBurstCooldown
            );
    }

    // =====================================================
    // GET CURRENT ROUND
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
    // BURST ATTACK
    // =====================================================

    private void UseBurstAttack()
    {
        if (bulletPrefab == null)
        {
            Debug.LogError(
                "Boss: Bullet Prefab НЕ ПРИЗНАЧЕНИЙ!"
            );

            return;
        }

        if (burstPoint == null)
        {
            Debug.LogError(
                "Boss: Burst Point НЕ ПРИЗНАЧЕНИЙ!"
            );

            return;
        }

        if (currentBulletCount <= 0)
            return;

        Debug.Log(
            "BOSS BURST | " +
            currentBulletCount +
            " BULLETS | SPEED = " +
            currentBulletSpeed +
            " | DAMAGE = " +
            currentBulletDamage
        );

        float angleStep =
            360f /
            currentBulletCount;

        for (
            int i = 0;
            i < currentBulletCount;
            i++
        )
        {
            float angle =
                angleStep * i +
                burstRotationOffset;

            SpawnBullet(angle);
        }
    }

    // =====================================================
    // SPAWN BULLET
    // =====================================================

    private void SpawnBullet(
        float angle)
    {
        Quaternion rotation =
            Quaternion.Euler(
                0f,
                0f,
                angle
            );

        Vector2 direction =
            rotation *
            Vector2.right;

        Vector3 spawnPosition =
            burstPoint.position +
            (Vector3)(
                direction *
                bulletSpawnOffset
            );

        GameObject bullet =
            Instantiate(
                bulletPrefab,
                spawnPosition,
                rotation
            );

        if (bullet == null)
            return;

        // -------------------------------------------------
        // REMOVE PLAYER BULLET DAMAGE
        // -------------------------------------------------

        BulletDamage playerBulletDamage =
            bullet.GetComponent<BulletDamage>();

        if (playerBulletDamage != null)
        {
            Destroy(
                playerBulletDamage
            );
        }

        // -------------------------------------------------
        // ENEMY BULLET DAMAGE
        // -------------------------------------------------

        EnemyBulletDamage enemyBullet =
            bullet.GetComponent<EnemyBulletDamage>();

        if (enemyBullet != null)
        {
            enemyBullet.SetDamage(
                currentBulletDamage
            );

            enemyBullet.SetShooter(
                gameObject
            );
        }
        else
        {
            Debug.LogError(
                "Boss: Bullet prefab не має EnemyBulletDamage!"
            );
        }

        // -------------------------------------------------
        // IGNORE BOSS COLLIDER
        // -------------------------------------------------

        Collider2D[] bossColliders =
            GetComponentsInChildren<Collider2D>(
                true
            );

        Collider2D[] bulletColliders =
            bullet.GetComponentsInChildren<Collider2D>(
                true
            );

        foreach (
            Collider2D bossCollider
            in bossColliders
        )
        {
            if (bossCollider == null)
                continue;

            foreach (
                Collider2D bulletCollider
                in bulletColliders
            )
            {
                if (bulletCollider == null)
                    continue;

                Physics2D.IgnoreCollision(
                    bulletCollider,
                    bossCollider,
                    true
                );
            }
        }

        // -------------------------------------------------
        // BULLET MOVEMENT
        // -------------------------------------------------

        Rigidbody2D rb =
            bullet.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity =
                direction *
                currentBulletSpeed;
        }
        else
        {
            Debug.LogWarning(
                "Boss: Bullet не має Rigidbody2D!"
            );
        }

        // -------------------------------------------------
        // DESTROY AFTER TIME
        // -------------------------------------------------

        Destroy(
            bullet,
            5f
        );
    }
}









