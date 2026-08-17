using UnityEngine;

public class ControlsUI : MonoBehaviour
{
    [Header("Key Bind Buttons")]
    [SerializeField] private KeyBindButton moveUpButton;
    [SerializeField] private KeyBindButton moveDownButton;
    [SerializeField] private KeyBindButton moveLeftButton;
    [SerializeField] private KeyBindButton moveRightButton;
    [SerializeField] private KeyBindButton dashButton;
    [SerializeField] private KeyBindButton fireballButton;

    [Header("Reset Confirmation")]
    [SerializeField] private GameObject confirmPanel;

    private void Start()
    {
        RefreshAllButtons();

        if (confirmPanel != null)
            confirmPanel.SetActive(false);
    }

    public void AskResetControls()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(true);
    }

    public void ResetControls()
    {
        if (ControlsManager.Instance == null)
        {
            Debug.LogError(
                "ControlsUI: ControlsManager.Instance не знайдений!"
            );

            return;
        }

        ControlsManager.Instance.ResetControls();

        RefreshAllButtons();

        if (confirmPanel != null)
            confirmPanel.SetActive(false);

        Debug.Log(
            "ControlsUI: CONTROLS RESET TO DEFAULT"
        );
    }

    public void CancelResetControls()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(false);
    }

    public void RefreshAllButtons()
    {
        if (moveUpButton != null)
            moveUpButton.RefreshDisplay();

        if (moveDownButton != null)
            moveDownButton.RefreshDisplay();

        if (moveLeftButton != null)
            moveLeftButton.RefreshDisplay();

        if (moveRightButton != null)
            moveRightButton.RefreshDisplay();

        if (dashButton != null)
            dashButton.RefreshDisplay();

        if (fireballButton != null)
            fireballButton.RefreshDisplay();
    }
}