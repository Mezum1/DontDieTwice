using UnityEngine;

public class GunStats : MonoBehaviour
{
    [Header("Basic")]
    public string gunName = "Gun";
    [TextArea(2, 5)]
    public string description = "Gun description.";

    [Header("Damage")]
    public float damage = 25f;

    [Header("Shooting")]
    public float fireRate = 0.2f;
    public float bulletSpeed = 8f;

    [Header("Projectiles")]
    public int projectileCount = 1;
    public float spread = 0f;

    [Header("Magazine")]
    public int magazineSize = 12;
    public float reloadTime = 1.5f;

    [Header("References")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public ParticleSystem muzzleFlash;

    [Header("Preview")]
    public Sprite previewSprite;
}
