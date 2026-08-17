using UnityEngine;
using UnityEngine.InputSystem;

public class ControlsManager : MonoBehaviour
{
    public static ControlsManager Instance;

    private const string MoveUpKey = "Control_MoveUp";
    private const string MoveDownKey = "Control_MoveDown";
    private const string MoveLeftKey = "Control_MoveLeft";
    private const string MoveRightKey = "Control_MoveRight";
    private const string DashKey = "Control_Dash";
    private const string FireballKey = "Control_Fireball";

    private const int DefaultMoveUp = (int)Key.W;
    private const int DefaultMoveDown = (int)Key.S;
    private const int DefaultMoveLeft = (int)Key.A;
    private const int DefaultMoveRight = (int)Key.D;
    private const int DefaultDash = (int)Key.E;
    private const int DefaultFireball = (int)Key.F;

    public Key MoveUp { get; private set; }
    public Key MoveDown { get; private set; }
    public Key MoveLeft { get; private set; }
    public Key MoveRight { get; private set; }

    public Key Dash { get; private set; }
    public Key Fireball { get; private set; }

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

        LoadControls();
    }

    private void LoadControls()
    {
        MoveUp = LoadKey(
            MoveUpKey,
            DefaultMoveUp
        );

        MoveDown = LoadKey(
            MoveDownKey,
            DefaultMoveDown
        );

        MoveLeft = LoadKey(
            MoveLeftKey,
            DefaultMoveLeft
        );

        MoveRight = LoadKey(
            MoveRightKey,
            DefaultMoveRight
        );

        Dash = LoadKey(
            DashKey,
            DefaultDash
        );

        Fireball = LoadKey(
            FireballKey,
            DefaultFireball
        );
    }

    private Key LoadKey(
        string key,
        int defaultValue)
    {
        int value =
            PlayerPrefs.GetInt(
                key,
                defaultValue
            );

        return (Key)value;
    }

    public void SetMoveUp(Key key)
    {
        MoveUp = key;
        SaveKey(MoveUpKey, key);
    }

    public void SetMoveDown(Key key)
    {
        MoveDown = key;
        SaveKey(MoveDownKey, key);
    }

    public void SetMoveLeft(Key key)
    {
        MoveLeft = key;
        SaveKey(MoveLeftKey, key);
    }

    public void SetMoveRight(Key key)
    {
        MoveRight = key;
        SaveKey(MoveRightKey, key);
    }

    public void SetDash(Key key)
    {
        Dash = key;
        SaveKey(DashKey, key);
    }

    public void SetFireball(Key key)
    {
        Fireball = key;
        SaveKey(FireballKey, key);
    }

    private void SaveKey(
        string playerPrefsKey,
        Key key)
    {
        PlayerPrefs.SetInt(
            playerPrefsKey,
            (int)key
        );

        PlayerPrefs.Save();
    }

    public void ResetControls()
    {
        MoveUp = (Key)DefaultMoveUp;
        MoveDown = (Key)DefaultMoveDown;
        MoveLeft = (Key)DefaultMoveLeft;
        MoveRight = (Key)DefaultMoveRight;

        Dash = (Key)DefaultDash;
        Fireball = (Key)DefaultFireball;

        SaveKey(
            MoveUpKey,
            MoveUp
        );

        SaveKey(
            MoveDownKey,
            MoveDown
        );

        SaveKey(
            MoveLeftKey,
            MoveLeft
        );

        SaveKey(
            MoveRightKey,
            MoveRight
        );

        SaveKey(
            DashKey,
            Dash
        );

        SaveKey(
            FireballKey,
            Fireball
        );
    }
}

