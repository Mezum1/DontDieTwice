using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerShoot : MonoBehaviour
{
    private GunStats gunStats;
    private RunRecorder recorder;
    private WeaponShoot weaponAudio;

    private float nextFireTime;

    private int currentAmmo;
    private bool isReloading;

    private float reloadEndTime;
    private bool insertSoundPlayed;

    private TextMeshProUGUI ammoText;

    private void Awake()
    {
        recorder = GetComponent<RunRecorder>();
    }

    private void Start()
    {
        FindGun();

        GameObject ammoObject = GameObject.Find("AmmoText");

        if (ammoObject != null)
        {
            ammoText =
                ammoObject.GetComponent<TextMeshProUGUI>();
        }

        UpdateAmmoUI();
    }

    private void Update()
    {
        if (gunStats == null)
        {
            FindGun();

            if (gunStats == null)
                return;
        }

        // =========================
        // RELOADING
        // =========================

        if (isReloading)
        {
            float timeLeft =
                Mathf.Max(
                    0f,
                    reloadEndTime - Time.time
                );

            if (ammoText != null)
            {
                ammoText.text =
                    "RELOADING " +
                    timeLeft.ToString("0.0") +
                    "s";
            }

            // INSERT MAGAZINE SOUND
            // Запускаємо в середині перезарядки
            if (!insertSoundPlayed &&
                Time.time >=
                reloadEndTime -
                gunStats.reloadTime * 0.5f)
            {
                insertSoundPlayed = true;

                if (weaponAudio != null)
                    weaponAudio.PlayInsertSound();
            }

            if (Time.time >= reloadEndTime)
            {
                FinishReload();
            }

            return;
        }

        // =========================
        // R = RELOAD
        // =========================

        if (Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            StartReload();
            return;
        }

        if (Mouse.current == null)
            return;

        // =========================
        // HOLD LEFT MOUSE
        // =========================

        if (Mouse.current.leftButton.isPressed &&
            Time.time >= nextFireTime)
        {
            Shoot();
        }
    }

    private void FindGun()
    {
        gunStats =
            GetComponentInChildren<GunStats>(true);

        if (gunStats == null)
            return;

        weaponAudio =
            gunStats.GetComponentInChildren<WeaponShoot>(true);

        currentAmmo =
            gunStats.magazineSize;

        UpdateAmmoUI();

        Debug.Log(
            "PlayerShoot: Found GunStats = " +
            gunStats.gunName
        );
    }

    private void Shoot()
    {
        if (currentAmmo <= 0)
        {
            StartReload();
            return;
        }

        if (gunStats.bulletPrefab == null)
        {
            Debug.LogError(
                "PlayerShoot: Bullet Prefab не призначений!"
            );
            return;
        }

        if (gunStats.firePoint == null)
        {
            Debug.LogError(
                "PlayerShoot: Fire Point не призначений!"
            );
            return;
        }

        currentAmmo--;

        nextFireTime =
            Time.time +
            gunStats.fireRate;

        if (recorder != null)
            recorder.RecordShot();

        for (
            int i = 0;
            i < gunStats.projectileCount;
            i++
        )
        {
            ShootProjectile();
        }

        // MUZZLE FLASH
        if (gunStats.muzzleFlash != null)
        {
            gunStats.muzzleFlash.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            gunStats.muzzleFlash.Play();
        }

        // SHOOT SOUND
        if (weaponAudio != null)
            weaponAudio.PlayShootSound();

        UpdateAmmoUI();

        if (currentAmmo <= 0)
        {
            StartReload();
        }
    }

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

        BulletDamage bulletDamage =
            projectile.GetComponent<BulletDamage>();

        if (bulletDamage != null)
        {
            bulletDamage.SetDamage(
                gunStats.damage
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

        Destroy(projectile, 3f);
    }

    private void StartReload()
    {
        if (isReloading)
            return;

        if (currentAmmo >= gunStats.magazineSize)
            return;

        isReloading = true;

        insertSoundPlayed = false;

        reloadEndTime =
            Time.time +
            gunStats.reloadTime;

        // EJECT MAGAZINE SOUND
        if (weaponAudio != null)
            weaponAudio.PlayReloadSound();

        UpdateReloadUI();

        Debug.Log(
            "RELOADING " +
            gunStats.gunName
        );
    }

    private void UpdateReloadUI()
    {
        if (ammoText == null)
            return;

        float timeLeft =
            Mathf.Max(
                0f,
                reloadEndTime - Time.time
            );

        ammoText.text =
            "RELOADING " +
            timeLeft.ToString("0.0") +
            "s";
    }

    private void FinishReload()
    {
        isReloading = false;

        currentAmmo =
            gunStats.magazineSize;

        UpdateAmmoUI();

        Debug.Log(
            "RELOADED " +
            gunStats.gunName
        );
    }

    private void UpdateAmmoUI()
    {
        if (ammoText == null ||
            gunStats == null)
            return;

        ammoText.text =
            currentAmmo +
            " / " +
            gunStats.magazineSize;
    }
}
