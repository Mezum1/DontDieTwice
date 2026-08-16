using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIButtonSound : MonoBehaviour, IPointerEnterHandler
{
    [Header("Sounds")]
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;

    [Header("Volume")]
    [SerializeField, Range(0f, 1f)] private float hoverVolume = 0.6f;
    [SerializeField, Range(0f, 1f)] private float clickVolume = 0.7f;

    private Button button;

    private static AudioSource sharedAudioSource;

    private void Awake()
    {
        button = GetComponent<Button>();

        if (button != null)
            button.onClick.AddListener(PlayClickSound);

        FindSharedAudioSource();
    }

    private void FindSharedAudioSource()
    {
        GameObject uiAudioObject = GameObject.Find("UIAudio");

        if (uiAudioObject == null)
        {
            Debug.LogError(
                "UIButtonSound: UIAudio не знайдений у сцені!"
            );
            return;
        }

        sharedAudioSource =
            uiAudioObject.GetComponent<AudioSource>();

        if (sharedAudioSource == null)
        {
            Debug.LogError(
                "UIButtonSound: На UIAudio немає AudioSource!"
            );
            return;
        }

        sharedAudioSource.enabled = true;
        sharedAudioSource.playOnAwake = false;
        sharedAudioSource.loop = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverSound == null)
            return;

        if (sharedAudioSource == null)
            FindSharedAudioSource();

        if (sharedAudioSource == null)
            return;

        sharedAudioSource.PlayOneShot(
            hoverSound,
            hoverVolume
        );
    }

    private void PlayClickSound()
    {
        if (clickSound == null)
            return;

        if (sharedAudioSource == null)
            FindSharedAudioSource();

        if (sharedAudioSource == null)
            return;

        sharedAudioSource.PlayOneShot(
            clickSound,
            clickVolume
        );
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(PlayClickSound);
    }
}

