using UnityEngine;

public class SettingsTabs : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject controlsPanel;

    private void Start()
    {
        OpenAudio();
    }

    public void OpenAudio()
    {
        if (audioPanel != null)
            audioPanel.SetActive(true);

        if (controlsPanel != null)
            controlsPanel.SetActive(false);
    }

    public void OpenControls()
    {
        if (audioPanel != null)
            audioPanel.SetActive(false);

        if (controlsPanel != null)
            controlsPanel.SetActive(true);
    }
}

