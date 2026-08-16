using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [System.Serializable]
    public class GunChance
    {
        public GameObject gunPrefab;

        [Range(0f, 100f)]
        public float chance = 1f;
    }

    [Header("Gun Roulette")]
    [SerializeField] private GunChance[] guns;

    [Header("Gun Position")]
    [SerializeField] private Transform shooterGun;

    [Header("Gun Appearance")]
    [SerializeField] private float gunScale = 0.6f;
    [SerializeField] private Vector3 gunOffset = Vector3.zero;

    [Header("Combat")]
    [SerializeField] private float shootingDistance = 8f;
    [SerializeField] private float stopDistance = 5f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;

    [Header("Shooting")]
    [SerializeField] private float extraShootDelay = 0.15f;

    private Transform player;

    private GameObject currentGun;

    private GunStats gunStats;

    private WeaponShoot weaponAudio;

    private float nextFireTime;

    private void Start()
    {
        FindPlayer();
        ChooseRandomGun();
    }

    private void Update()
    {
        if (player == null)
        {
            FindPlayer();

            if (player == null)
                return;
        }

        if (currentGun == null ||
            gunStats == null)
            return;

        float distance =
            Vector2.Distance(
                transform.position,
                player.position
            );

        // Завжди дивимося на Player.
        AimEnemyAtPlayer();

        // Рухаємося залежно від дистанції.
        HandleMovement(distance);

        // Якщо Player занадто далеко —
        // поки не стріляємо.
        if (distance > shootingDistance)
            return;

        // Якщо Player близько —
        // НЕ припиняємо стріляти.
        // Enemy просто відходить і продовжує стріляти.
        if (Time.time >= nextFireTime)
        {
            Shoot();
        }
    }

    // =====================================================
    // FIND PLAYER
    // =====================================================

    private void FindPlayer()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player1");

        if (playerObject != null)
        {
            player =
                playerObject.transform;
        }
    }

    // =====================================================
    // AIM WHOLE ENEMY
    // =====================================================

    private void AimEnemyAtPlayer()
    {
        if (player == null)
            return;

        Vector2 direction =
            player.position -
            transform.position;

        if (direction.sqrMagnitude < 0.001f)
            return;

        float angle =
            Mathf.Atan2(
                direction.y,
                direction.x
            ) * Mathf.Rad2Deg;

        transform.rotation =
            Quaternion.Euler(
                0f,
                0f,
                angle
            );
    }

    // =====================================================
    // MOVEMENT
    // =====================================================

    private void HandleMovement(float distance)
    {
        if (player == null)
            return;

        Vector2 direction =
            player.position -
            transform.position;

        // PLAYER ДАЛЕКО
        // Підходимо до нього.
        if (distance > shootingDistance)
        {
            transform.position =
                Vector2.MoveTowards(
                    transform.position,
                    player.position,
                    moveSpeed *
                    Time.deltaTime
                );

            return;
        }

        // PLAYER ЗАНАДТО БЛИЗЬКО
        // Відходимо назад.
        if (distance < stopDistance)
        {
            Vector2 awayDirection =
                -direction.normalized;

            transform.position +=
                (Vector3)(
                    awayDirection *
                    moveSpeed *
                    Time.deltaTime
                );

            return;
        }

        // Відстань нормальна:
        // стоїмо на місці і стріляємо.
    }

    // =====================================================
    // RANDOM GUN
    // =====================================================

    private void ChooseRandomGun()
    {
        if (guns == null ||
            guns.Length == 0)
        {
            Debug.LogError(
                "EnemyShooter: Guns не призначені!"
            );

            return;
        }

        if (shooterGun == null)
        {
            Debug.LogError(
                "EnemyShooter: ShooterGun не призначений!"
            );

            return;
        }

        GameObject selectedGun =
            GetRandomGun();

        if (selectedGun == null)
        {
            Debug.LogError(
                "EnemyShooter: Не вдалося вибрати Gun!"
            );

            return;
        }

        currentGun =
            Instantiate(
                selectedGun,
                shooterGun
            );

        currentGun.transform.localPosition =
            gunOffset;

        currentGun.transform.localRotation =
            Quaternion.identity;

        currentGun.transform.localScale =
            Vector3.one *
            gunScale;

        gunStats =
            currentGun.GetComponentInChildren<GunStats>(
                true
            );

        if (gunStats == null)
        {
            Debug.LogError(
                "EnemyShooter: У " +
                currentGun.name +
                " немає GunStats!"
            );

            return;
        }

        weaponAudio =
            currentGun.GetComponentInChildren<WeaponShoot>(
                true
            );

        Debug.Log(
            "ENEMY SHOOTER GOT: " +
            gunStats.gunName
        );
    }

    // =====================================================
    // WEIGHTED RANDOM
    // =====================================================

    private GameObject GetRandomGun()
    {
        float totalChance = 0f;

        foreach (GunChance gun in guns)
        {
            if (gun == null ||
                gun.gunPrefab == null)
                continue;

            totalChance +=
                Mathf.Max(
                    0f,
                    gun.chance
                );
        }

        if (totalChance <= 0f)
            return null;

        float randomValue =
            Random.Range(
                0f,
                totalChance
            );

        float currentChance = 0f;

        foreach (GunChance gun in guns)
        {
            if (gun == null ||
                gun.gunPrefab == null)
                continue;

            currentChance +=
                Mathf.Max(
                    0f,
                    gun.chance
                );

            if (randomValue <= currentChance)
            {
                return gun.gunPrefab;
            }
        }

        return null;
    }

    // =====================================================
    // SHOOT
    // =====================================================

    private void Shoot()
    {
        if (gunStats == null)
            return;

        if (gunStats.bulletPrefab == null)
        {
            Debug.LogError(
                "EnemyShooter: У " +
                gunStats.gunName +
                " немає Bullet Prefab!"
            );

            return;
        }

        if (gunStats.firePoint == null)
        {
            Debug.LogError(
                "EnemyShooter: У " +
                gunStats.gunName +
                " немає FirePoint!"
            );

            return;
        }

        nextFireTime =
            Time.time +
            gunStats.fireRate +
            extraShootDelay;

        for (
            int i = 0;
            i < gunStats.projectileCount;
            i++
        )
        {
            ShootProjectile();
        }

        if (gunStats.muzzleFlash != null)
        {
            gunStats.muzzleFlash.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            gunStats.muzzleFlash.Play();
        }

        if (weaponAudio != null)
        {
            weaponAudio.PlayShootSound();
        }
    }

    // =====================================================
    // PROJECTILE
    // =====================================================

    private void ShootProjectile()
    {
        float randomAngle =
            Random.Range(
                -gunStats.spread,
                gunStats.spread
            );

        Quaternion rotation =
            gunStats.firePoint.rotation *
            Quaternion.Euler(
                0f,
                0f,
                randomAngle
            );

        GameObject projectile =
            Instantiate(
                gunStats.bulletPrefab,
                gunStats.firePoint.position,
                rotation
            );

        // Куля Enemy не повинна мати
        // Player BulletDamage.
        BulletDamage playerBulletDamage =
            projectile.GetComponent<BulletDamage>();

        if (playerBulletDamage != null)
        {
            Destroy(playerBulletDamage);
        }

        EnemyBulletDamage enemyBullet =
            projectile.GetComponent<EnemyBulletDamage>();

        if (enemyBullet != null)
        {
            enemyBullet.SetDamage(
                gunStats.damage
            );

            enemyBullet.SetShooter(
                gameObject
            );
        }
        else
        {
            Debug.LogError(
                "EnemyShooter: Bullet prefab " +
                projectile.name +
                " не має EnemyBulletDamage!"
            );
        }

        Rigidbody2D rb =
            projectile.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity =
                rotation *
                Vector3.right *
                gunStats.bulletSpeed;
        }

        Destroy(
            projectile,
            3f
        );
    }
}











