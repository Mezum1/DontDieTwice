using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class KeyBindButton : MonoBehaviour
{
    public enum ControlType
    {
        MoveUp,
        MoveDown,
        MoveLeft,
        MoveRight,
        Dash,
        Fireball
    }

    [Header("Control")]
    [SerializeField] private ControlType controlType;

    [Header("Key Text")]
    [SerializeField] private TMP_Text keyText;

    [Header("Listening")]
    [SerializeField] private string listeningText = "...";

    private Button button;
    private bool waitingForKey;

    private void Awake()
    {
        button = GetComponent<Button>();

        if (button != null)
        {
            button.onClick.AddListener(StartListening);
        }

        if (keyText != null)
        {
            keyText.raycastTarget = false;
        }

        UpdateDisplay();
    }

    private void Update()
    {
        if (!waitingForKey)
            return;

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        foreach (var key in keyboard.allKeys)
        {
            if (!key.wasPressedThisFrame)
                continue;

            Key selectedKey = key.keyCode;

            if (selectedKey == Key.Escape)
            {
                CancelListening();
                return;
            }

            if (selectedKey == Key.None)
                continue;

            ApplyKey(selectedKey);

            waitingForKey = false;

            UpdateDisplay();

            return;
        }
    }

    private void StartListening()
    {
        if (ControlsManager.Instance == null)
        {
            Debug.LogError(
                "KeyBindButton: ControlsManager.Instance не знайдений!"
            );

            return;
        }

        waitingForKey = true;

        if (keyText != null)
        {
            keyText.text = listeningText;
        }
    }

    private void CancelListening()
    {
        waitingForKey = false;

        UpdateDisplay();
    }

    private void ApplyKey(Key key)
    {
        switch (controlType)
        {
            case ControlType.MoveUp:
                ControlsManager.Instance.SetMoveUp(key);
                break;

            case ControlType.MoveDown:
                ControlsManager.Instance.SetMoveDown(key);
                break;

            case ControlType.MoveLeft:
                ControlsManager.Instance.SetMoveLeft(key);
                break;

            case ControlType.MoveRight:
                ControlsManager.Instance.SetMoveRight(key);
                break;

            case ControlType.Dash:
                ControlsManager.Instance.SetDash(key);
                break;

            case ControlType.Fireball:
                ControlsManager.Instance.SetFireball(key);
                break;
        }
    }

    private Key GetCurrentKey()
    {
        if (ControlsManager.Instance == null)
            return Key.None;

        switch (controlType)
        {
            case ControlType.MoveUp:
                return ControlsManager.Instance.MoveUp;

            case ControlType.MoveDown:
                return ControlsManager.Instance.MoveDown;

            case ControlType.MoveLeft:
                return ControlsManager.Instance.MoveLeft;

            case ControlType.MoveRight:
                return ControlsManager.Instance.MoveRight;

            case ControlType.Dash:
                return ControlsManager.Instance.Dash;

            case ControlType.Fireball:
                return ControlsManager.Instance.Fireball;
        }

        return Key.None;
    }

    private void UpdateDisplay()
    {
        if (ControlsManager.Instance == null)
            return;

        if (keyText == null)
            return;

        Key currentKey = GetCurrentKey();

        keyText.text = currentKey.ToString();

        keyText.raycastTarget = false;
    }

    public void RefreshDisplay()
    {
        waitingForKey = false;

        UpdateDisplay();
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(StartListening);
        }
    }
}

