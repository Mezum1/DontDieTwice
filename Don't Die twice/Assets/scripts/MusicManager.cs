using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Audio Source")]
    [SerializeField] private AudioSource audioSource;

    [Header("Music")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameplayMusic;
    [SerializeField] private AudioClip bossMusic;

    [Header("Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 0.5f;

    [Header("Crossfade")]
    [SerializeField] private float crossfadeDuration = 1.5f;

    private Coroutine musicCoroutine;

    private AudioClip currentMusic;

    private bool gameplayStarted;
    private bool bossMusicPlaying;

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

        if (audioSource == null)
        {
            audioSource =
                GetComponent<AudioSource>();
        }

        if (audioSource != null)
        {
            audioSource.loop = true;
            audioSource.playOnAwake = false;
            audioSource.volume = musicVolume;
        }
    }

    private void Start()
    {
        PlayMenuMusic();
    }

    private void Update()
    {
        if (!gameplayStarted)
            return;

        Boss boss =
            FindFirstObjectByType<Boss>();

        bool bossExists =
            boss != null;

        if (bossExists &&
            !bossMusicPlaying)
        {
            bossMusicPlaying = true;

            PlayBossMusic();

            Debug.Log(
                "MusicManager: BOSS MUSIC"
            );
        }
        else if (!bossExists &&
                 bossMusicPlaying)
        {
            bossMusicPlaying = false;

            PlayGameplayMusic();

            Debug.Log(
                "MusicManager: GAMEPLAY MUSIC"
            );
        }
    }

    public void PlayMenuMusic()
    {
        gameplayStarted = false;
        bossMusicPlaying = false;

        PlayMusic(menuMusic);

        Debug.Log(
            "MusicManager: MENU MUSIC"
        );
    }

    public void PlayGameplayMusic()
    {
        gameplayStarted = true;
        bossMusicPlaying = false;

        PlayMusic(gameplayMusic);

        Debug.Log(
            "MusicManager: GAMEPLAY MUSIC"
        );
    }

    public void PlayBossMusic()
    {
        gameplayStarted = true;
        bossMusicPlaying = true;

        PlayMusic(bossMusic);

        Debug.Log(
            "MusicManager: BOSS MUSIC"
        );
    }

    private void PlayMusic(AudioClip newMusic)
    {
        if (audioSource == null)
        {
            Debug.LogError(
                "MusicManager: AudioSource не призначений!"
            );

            return;
        }

        if (newMusic == null)
        {
            Debug.LogError(
                "MusicManager: Music Clip не призначений!"
            );

            return;
        }

        if (currentMusic == newMusic &&
            audioSource.isPlaying)
        {
            return;
        }

        if (musicCoroutine != null)
        {
            StopCoroutine(musicCoroutine);
        }

        musicCoroutine =
            StartCoroutine(
                CrossfadeMusic(newMusic)
            );
    }

    private IEnumerator CrossfadeMusic(
        AudioClip newMusic)
    {
        if (audioSource == null)
            yield break;

        float startVolume =
            audioSource.volume;

        float duration =
            Mathf.Max(
                0.01f,
                crossfadeDuration
            );

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed +=
                Time.unscaledDeltaTime;

            float progress =
                Mathf.Clamp01(
                    elapsed / duration
                );

            audioSource.volume =
                Mathf.Lerp(
                    startVolume,
                    0f,
                    progress
                );

            yield return null;
        }

        audioSource.Stop();

        audioSource.clip =
            newMusic;

        currentMusic =
            newMusic;

        audioSource.volume =
            0f;

        audioSource.Play();

        elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed +=
                Time.unscaledDeltaTime;

            float progress =
                Mathf.Clamp01(
                    elapsed / duration
                );

            audioSource.volume =
                Mathf.Lerp(
                    0f,
                    musicVolume,
                    progress
                );

            yield return null;
        }

        audioSource.volume =
            musicVolume;

        musicCoroutine = null;
    }

    public void FadeOutAndStop()
    {
        if (audioSource == null)
            return;

        if (musicCoroutine != null)
        {
            StopCoroutine(musicCoroutine);
        }

        musicCoroutine =
            StartCoroutine(
                FadeOutCoroutine()
            );
    }

    private IEnumerator FadeOutCoroutine()
    {
        float startVolume =
            audioSource.volume;

        float elapsed = 0f;

        float duration =
            Mathf.Max(
                0.01f,
                crossfadeDuration
            );

        while (elapsed < duration)
        {
            elapsed +=
                Time.unscaledDeltaTime;

            float progress =
                Mathf.Clamp01(
                    elapsed / duration
                );

            audioSource.volume =
                Mathf.Lerp(
                    startVolume,
                    0f,
                    progress
                );

            yield return null;
        }

        audioSource.Stop();

        audioSource.volume =
            musicVolume;

        musicCoroutine = null;
    }

    public void StopMusic()
    {
        if (audioSource == null)
            return;

        if (musicCoroutine != null)
        {
            StopCoroutine(musicCoroutine);
            musicCoroutine = null;
        }

        audioSource.Stop();

        audioSource.volume =
            musicVolume;

        currentMusic = null;
    }

    public void SetVolume(
        float newVolume)
    {
        musicVolume =
            Mathf.Clamp01(
                newVolume
            );

        if (audioSource != null)
        {
            audioSource.volume =
                musicVolume;
        }
    }
}




