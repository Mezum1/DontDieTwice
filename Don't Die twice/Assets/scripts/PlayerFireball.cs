using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerFireball : MonoBehaviour
{
    [Header("Fireball")]
    [SerializeField] private GameObject fireballPrefab;
    [SerializeField] private Transform fireballPoint;

    [Header("Cooldown")]
    [SerializeField] private float fireballCooldown = 2f;

    public float CooldownRemaining
    {
        get
        {
            return Mathf.Max(
                0f,
                cooldownTimer
            );
        }
    }

    public float FireballCooldown
    {
        get
        {
            return fireballCooldown;
        }
    }

    private float cooldownTimer;

    private RunRecorder runRecorder;

    private void Awake()
    {
        runRecorder =
            GetComponent<RunRecorder>();

        if (runRecorder == null)
        {
            Debug.LogWarning(
                "PlayerFireball: RunRecorder не знайдений на " +
                gameObject.name
            );
        }
    }

    private void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -=
                Time.deltaTime;

            if (cooldownTimer < 0f)
            {
                cooldownTimer = 0f;
            }
        }

        ReadFireballInput();
    }

    private void ReadFireballInput()
    {
        if (ControlsManager.Instance == null)
            return;

        Keyboard keyboard =
            Keyboard.current;

        if (keyboard == null)
            return;

        Key fireballKey =
            ControlsManager.Instance.Fireball;

        if (
            keyboard[fireballKey]
                .wasPressedThisFrame
        )
        {
            TryFireball();
        }
    }

    private void TryFireball()
    {
        if (cooldownTimer > 0f)
            return;

        if (fireballPrefab == null)
        {
            Debug.LogError(
                "PlayerFireball: Fireball Prefab НЕ ПРИЗНАЧЕНИЙ!"
            );

            return;
        }

        if (fireballPoint == null)
        {
            Debug.LogError(
                "PlayerFireball: FireballPoint НЕ ПРИЗНАЧЕНИЙ!"
            );

            return;
        }

        Instantiate(
            fireballPrefab,
            fireballPoint.position,
            fireballPoint.rotation
        );

        cooldownTimer =
            fireballCooldown;

        if (runRecorder != null)
        {
            runRecorder.RecordFireball();
        }

        Debug.Log(
            "PLAYER FIRED FIREBALL!"
        );
    }
}