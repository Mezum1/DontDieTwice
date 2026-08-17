using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class AbilityKeyText : MonoBehaviour
{
    public enum Ability
    {
        Dash,
        Fireball
    }

    [Header("Ability")]
    [SerializeField] private Ability ability;

    [Header("Text")]
    [SerializeField] private TMP_Text keyText;

    private void Awake()
    {
        if (keyText == null)
        {
            keyText = GetComponent<TMP_Text>();
        }
    }

    private void OnEnable()
    {
        RefreshKey();
    }

    private void Update()
    {
        RefreshKey();
    }

    public void RefreshKey()
    {
        if (keyText == null)
            return;

        if (ControlsManager.Instance == null)
            return;

        Key currentKey;

        if (ability == Ability.Dash)
        {
            currentKey = ControlsManager.Instance.Dash;
        }
        else
        {
            currentKey = ControlsManager.Instance.Fireball;
        }

        keyText.text = currentKey.ToString().ToUpper();
    }
}