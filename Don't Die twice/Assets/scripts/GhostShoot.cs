using System.Collections.Generic;
using UnityEngine;

public class GhostShoot : MonoBehaviour
{
    private GunStats gunStats;
    private List<float> shotTimes;

    private int nextShotIndex;
    private float replayStartTime;

    private bool shootingStarted;

    private WeaponShoot weaponAudio;

    // =====================================================
    // AWAKE
    // =====================================================

    private void Awake()
    {
        FindGun();

        if (gunStats == null)
        {
            Debug.Log(
                "GhostShoot: Gun ще не знайдений. " +
                "Чекаю поки RunManager додасть Gun."
            );
        }
    }

    // =====================================================
    // FIND GUN
    // =====================================================

    private void FindGun()
    {
        gunStats =
            GetComponentInChildren<GunStats>(
                true
            );

        if (gunStats == null)
            return;

        weaponAudio =
            gunStats.GetComponentInChildren<WeaponShoot>(
                true
            );

        Debug.Log(
            "GhostShoot: GUN FOUND = " +
            gunStats.gunName
        );
    }

    // =====================================================
    // START SHOOTING
    // =====================================================

    public void StartShooting(
        List<float> recordedShotTimes,
        float sharedStartTime)
    {
        // Дуже важливо:
        // RunManager додає Gun ПЕРЕД StartShooting,
        // тому тут ще раз шукаємо Gun.
        FindGun();

        shotTimes =
            recordedShotTimes;

        nextShotIndex = 0;

        replayStartTime =
            sharedStartTime;

        shootingStarted = true;

        Debug.Log(
            "GhostShoot: STARTED | SHOTS = " +
            (shotTimes != null
                ? shotTimes.Count
                : 0)
        );

        if (gunStats == null)
        {
            Debug.LogError(
                "GhostShoot: GUN НЕ ЗНАЙДЕНИЙ ПІД ЧАС START SHOOTING!"
            );
        }
        else
        {
            Debug.Log(
                "GhostShoot: USING GUN = " +
                gunStats.gunName
            );
        }
    }

    // =====================================================
    // UPDATE
    // =====================================================

    private void Update()
    {
        // Якщо Gun ще не знайдений —
        // постійно пробуємо знайти його.
        if (gunStats == null)
        {
            FindGun();

            if (gunStats == null)
                return;
        }

        if (!shootingStarted)
            return;

        if (shotTimes == null)
            return;

        float currentTime =
            Time.time -
            replayStartTime;

        while (
            nextShotIndex <
            shotTimes.Count &&
            currentTime >=
            shotTimes[nextShotIndex]
        )
        {
            Shoot();

            nextShotIndex++;
        }
    }

    // =====================================================
    // SHOOT
    // =====================================================

    private void Shoot()
    {
        if (gunStats == null)
        {
            Debug.LogError(
                "GhostShoot: Shoot() → gunStats == NULL!"
            );

            return;
        }

        if (gunStats.bulletPrefab == null)
        {
            Debug.LogError(
                "GhostShoot: " +
                gunStats.gunName +
                " → Bullet Prefab НЕ ПРИЗНАЧЕНИЙ!"
            );

            return;
        }

        if (gunStats.firePoint == null)
        {
            Debug.LogError(
                "GhostShoot: " +
                gunStats.gunName +
                " → FirePoint НЕ ПРИЗНАЧЕНИЙ!"
            );

            return;
        }

        Debug.Log(
            "GHOST SHOOT! | " +
            "TIME = " +
            (
                Time.time -
                replayStartTime
            ).ToString("0.00") +
            " | GUN = " +
            gunStats.gunName
        );

        // =================================================
        // PROJECTILES
        // =================================================

        for (
            int i = 0;
            i < gunStats.projectileCount;
            i++
        )
        {
            ShootProjectile();
        }

        // =================================================
        // MUZZLE FLASH
        // =================================================

        if (gunStats.muzzleFlash != null)
        {
            gunStats.muzzleFlash.Stop(
                true,
                ParticleSystemStopBehavior
                    .StopEmittingAndClear
            );

            gunStats.muzzleFlash.Play();
        }

        // =================================================
        // SHOOT SOUND
        // =================================================

        if (weaponAudio == null)
        {
            weaponAudio =
                gunStats.GetComponentInChildren<WeaponShoot>(
                    true
                );
        }

        if (weaponAudio != null)
        {
            weaponAudio.PlayShootSound();

            Debug.Log(
                "GhostShoot: SHOOT SOUND PLAYED"
            );
        }
        else
        {
            Debug.LogWarning(
                "GhostShoot: WeaponShoot НЕ ЗНАЙДЕНИЙ!"
            );
        }
    }

    // =====================================================
    // SHOOT PROJECTILE
    // =====================================================

    private void ShootProjectile()
    {
        if (gunStats == null)
            return;

        if (gunStats.bulletPrefab == null)
            return;

        if (gunStats.firePoint == null)
            return;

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

        GameObject bullet =
            Instantiate(
                gunStats.bulletPrefab,
                gunStats.firePoint.position,
                rotation
            );

        if (bullet == null)
        {
            Debug.LogError(
                "GhostShoot: Не вдалося створити Bullet!"
            );

            return;
        }

        // =================================================
        // BULLET DAMAGE
        // =================================================

        BulletDamage bulletDamage =
            bullet.GetComponent<BulletDamage>();

        if (bulletDamage != null)
        {
            bulletDamage.SetDamage(
                gunStats.damage
            );
        }
        else
        {
            Debug.LogWarning(
                "GhostShoot: Bullet не має BulletDamage!"
            );
        }

        // =================================================
        // BULLET MOVEMENT
        // =================================================

        Rigidbody2D rb =
            bullet.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity =
                rotation *
                Vector3.right *
                gunStats.bulletSpeed;
        }
        else
        {
            Debug.LogWarning(
                "GhostShoot: Bullet не має Rigidbody2D!"
            );
        }

        Destroy(
            bullet,
            3f
        );

        Debug.Log(
            "GhostShoot: BULLET CREATED"
        );
    }
}


