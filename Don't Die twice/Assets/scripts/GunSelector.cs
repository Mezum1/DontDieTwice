using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GunSelector : MonoBehaviour
{
    [Header("Guns")]
    [SerializeField] private GameObject[] gunPrefabs;

    [Header("Preview")]
    [SerializeField] private Image gunPreview;

    [Header("UI Text")]
    [SerializeField] private TextMeshProUGUI gunNameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI damageText;
    [SerializeField] private TextMeshProUGUI fireRateText;
    [SerializeField] private TextMeshProUGUI magazineText;
    [SerializeField] private TextMeshProUGUI reloadText;

    [Header("Stat Bars")]
    [SerializeField] private Slider damageSlider;
    [SerializeField] private Slider fireRateSlider;
    [SerializeField] private Slider magazineSlider;
    [SerializeField] private Slider reloadSlider;

    private int currentGun;

    private void Start()
    {
        currentGun = PlayerPrefs.GetInt("SelectedGun", 0);

        if (gunPrefabs == null || gunPrefabs.Length == 0)
        {
            Debug.LogError("GunSelector: Gun Prefabs не призначені!");
            return;
        }

        if (currentGun < 0 || currentGun >= gunPrefabs.Length)
            currentGun = 0;

        ShowGun();
    }

    public void NextGun()
    {
        if (gunPrefabs == null || gunPrefabs.Length == 0)
            return;

        currentGun++;

        if (currentGun >= gunPrefabs.Length)
            currentGun = 0;

        ShowGun();
        SaveGun();
    }

    public void PreviousGun()
    {
        if (gunPrefabs == null || gunPrefabs.Length == 0)
            return;

        currentGun--;

        if (currentGun < 0)
            currentGun = gunPrefabs.Length - 1;

        ShowGun();
        SaveGun();
    }

    private void ShowGun()
    {
        GameObject prefab = gunPrefabs[currentGun];

        if (prefab == null)
            return;

        GunStats stats = prefab.GetComponent<GunStats>();

        if (stats == null)
        {
            Debug.LogError(
                "GunSelector: У " +
                prefab.name +
                " немає GunStats!"
            );
            return;
        }

        // PREVIEW
        if (gunPreview != null)
        {
            gunPreview.sprite = stats.previewSprite;
            gunPreview.preserveAspect = true;
        }

        // NAME
        if (gunNameText != null)
            gunNameText.text = stats.gunName;

        // DESCRIPTION
        if (descriptionText != null)
            descriptionText.text = stats.description;

        // TEXT STATS
        if (damageText != null)
            damageText.text =
                "DAMAGE: " +
                stats.damage.ToString("0");

        if (fireRateText != null)
            fireRateText.text =
                "FIRE RATE: " +
                stats.fireRate.ToString("0.00");

        if (magazineText != null)
            magazineText.text =
                "MAGAZINE: " +
                stats.magazineSize;

        if (reloadText != null)
            reloadText.text =
                "RELOAD: " +
                stats.reloadTime.ToString("0.0") +
                "s";

        // DAMAGE
        if (damageSlider != null)
        {
            damageSlider.minValue = 0f;
            damageSlider.maxValue = 100f;
            damageSlider.value =
                Mathf.Clamp(stats.damage, 0f, 100f);
        }

        // FIRE RATE
        // Менший fireRate = швидша зброя = більша смужка
        if (fireRateSlider != null)
        {
            fireRateSlider.minValue = 0f;
            fireRateSlider.maxValue = 100f;

            float fireRatePercent =
                Mathf.InverseLerp(
                    1.5f,
                    0.05f,
                    stats.fireRate
                ) * 100f;

            fireRateSlider.value =
                fireRatePercent;
        }

        // MAGAZINE
        if (magazineSlider != null)
        {
            magazineSlider.minValue = 0f;
            magazineSlider.maxValue = 50f;

            magazineSlider.value =
                Mathf.Clamp(
                    stats.magazineSize,
                    0,
                    50
                );
        }

        // RELOAD
        // Менший reloadTime = швидша перезарядка
        if (reloadSlider != null)
        {
            reloadSlider.minValue = 0f;
            reloadSlider.maxValue = 100f;

            float reloadPercent =
                Mathf.InverseLerp(
                    4f,
                    0.5f,
                    stats.reloadTime
                ) * 100f;

            reloadSlider.value =
                reloadPercent;
        }

        Debug.Log(
            "SELECTED GUN = " +
            stats.gunName
        );
    }

    private void SaveGun()
    {
        PlayerPrefs.SetInt(
            "SelectedGun",
            currentGun
        );

        PlayerPrefs.Save();

        Debug.Log(
            "SAVED GUN = " +
            currentGun
        );
    }

    public int GetSelectedGun()
    {
        return currentGun;
    }
}