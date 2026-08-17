using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    public static VolumeSettings Instance;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider gunsSlider;
    [SerializeField] private Slider uiSlider;
    [SerializeField] private Slider enemySlider;

    [Header("Mixer Parameters")]
    [SerializeField] private string musicParameter = "MusicVolume";
    [SerializeField] private string gunsParameter = "GunsVolume";
    [SerializeField] private string uiParameter = "UIVolume";
    [SerializeField] private string enemyParameter = "EnemyVolume";

    [Header("Default Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float defaultVolume = 0.8f;

    private const string MusicKey = "MusicVolume";
    private const string GunsKey = "GunsVolume";
    private const string UIKey = "UIVolume";
    private const string EnemyKey = "EnemyVolume";

    private void Awake()
    {
        if (Instance != null &&
            Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        LoadSettings();

        if (musicSlider != null)
        {
            musicSlider.onValueChanged.AddListener(
                SetMusicVolume
            );
        }

        if (gunsSlider != null)
        {
            gunsSlider.onValueChanged.AddListener(
                SetGunsVolume
            );
        }

        if (uiSlider != null)
        {
            uiSlider.onValueChanged.AddListener(
                SetUIVolume
            );
        }

        if (enemySlider != null)
        {
            enemySlider.onValueChanged.AddListener(
                SetEnemyVolume
            );
        }
    }

    private void OnDestroy()
    {
        if (musicSlider != null)
        {
            musicSlider.onValueChanged.RemoveListener(
                SetMusicVolume
            );
        }

        if (gunsSlider != null)
        {
            gunsSlider.onValueChanged.RemoveListener(
                SetGunsVolume
            );
        }

        if (uiSlider != null)
        {
            uiSlider.onValueChanged.RemoveListener(
                SetUIVolume
            );
        }

        if (enemySlider != null)
        {
            enemySlider.onValueChanged.RemoveListener(
                SetEnemyVolume
            );
        }
    }

    private void LoadSettings()
    {
        float musicVolume =
            PlayerPrefs.GetFloat(
                MusicKey,
                defaultVolume
            );

        float gunsVolume =
            PlayerPrefs.GetFloat(
                GunsKey,
                defaultVolume
            );

        float uiVolume =
            PlayerPrefs.GetFloat(
                UIKey,
                defaultVolume
            );

        float enemyVolume =
            PlayerPrefs.GetFloat(
                EnemyKey,
                defaultVolume
            );

        if (musicSlider != null)
            musicSlider.value = musicVolume;

        if (gunsSlider != null)
            gunsSlider.value = gunsVolume;

        if (uiSlider != null)
            uiSlider.value = uiVolume;

        if (enemySlider != null)
            enemySlider.value = enemyVolume;

        ApplyMusicVolume(musicVolume);
        ApplyGunsVolume(gunsVolume);
        ApplyUIVolume(uiVolume);
        ApplyEnemyVolume(enemyVolume);
    }

    public void SetMusicVolume(float value)
    {
        ApplyMusicVolume(value);

        PlayerPrefs.SetFloat(
            MusicKey,
            value
        );

        PlayerPrefs.Save();
    }

    public void SetGunsVolume(float value)
    {
        ApplyGunsVolume(value);

        PlayerPrefs.SetFloat(
            GunsKey,
            value
        );

        PlayerPrefs.Save();
    }

    public void SetUIVolume(float value)
    {
        ApplyUIVolume(value);

        PlayerPrefs.SetFloat(
            UIKey,
            value
        );

        PlayerPrefs.Save();
    }

    public void SetEnemyVolume(float value)
    {
        ApplyEnemyVolume(value);

        PlayerPrefs.SetFloat(
            EnemyKey,
            value
        );

        PlayerPrefs.Save();
    }

    private void ApplyMusicVolume(float value)
    {
        SetMixerVolume(
            musicParameter,
            value
        );
    }

    private void ApplyGunsVolume(float value)
    {
        SetMixerVolume(
            gunsParameter,
            value
        );
    }

    private void ApplyUIVolume(float value)
    {
        SetMixerVolume(
            uiParameter,
            value
        );
    }

    private void ApplyEnemyVolume(float value)
    {
        SetMixerVolume(
            enemyParameter,
            value
        );
    }

    private void SetMixerVolume(
        string parameter,
        float value)
    {
        if (audioMixer == null)
        {
            Debug.LogError(
                "VolumeSettings: Audio Mixer не призначений!"
            );

            return;
        }

        float volumeInDecibels;

        if (value <= 0.001f)
        {
            volumeInDecibels = -80f;
        }
        else
        {
            volumeInDecibels =
                Mathf.Log10(value) * 20f;
        }

        audioMixer.SetFloat(
            parameter,
            volumeInDecibels
        );
    }

    public void ResetVolumes()
    {
        if (musicSlider != null)
            musicSlider.value = defaultVolume;

        if (gunsSlider != null)
            gunsSlider.value = defaultVolume;

        if (uiSlider != null)
            uiSlider.value = defaultVolume;

        if (enemySlider != null)
            enemySlider.value = defaultVolume;

        PlayerPrefs.SetFloat(
            MusicKey,
            defaultVolume
        );

        PlayerPrefs.SetFloat(
            GunsKey,
            defaultVolume
        );

        PlayerPrefs.SetFloat(
            UIKey,
            defaultVolume
        );

        PlayerPrefs.SetFloat(
            EnemyKey,
            defaultVolume
        );

        PlayerPrefs.Save();
    }
}

