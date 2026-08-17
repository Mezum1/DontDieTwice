using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Dash")]
    [SerializeField] private float dashDistance = 3f;
    [SerializeField] private float dashCooldown = 1.5f;

    [Header("Dash Collision")]
    [SerializeField] private LayerMask dashBlockLayers;
    [SerializeField] private float dashSkin = 0.03f;

    [Header("Dash Sound")]
    [SerializeField] private AudioSource dashAudioSource;

    [Header("Dash Effect")]
    [SerializeField] private DashEffect dashEffect;

    [Header("Dash Impact")]
    [SerializeField] private DashImpact dashImpact;

    [Header("Dash Trail")]
    [SerializeField] private DashTrail dashTrail;

    private Rigidbody2D rb;
    private Collider2D playerCollider;

    private Vector2 moveInput;
    private Vector2 lastMoveDirection = Vector2.down;

    private float dashTimer;
    private bool dashRequested;

    public float DashCooldownRemaining => dashTimer;

    public float DashCooldown => dashCooldown;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        playerCollider =
            GetComponent<Collider2D>();

        if (dashAudioSource == null)
        {
            dashAudioSource =
                GetComponent<AudioSource>();
        }

        if (dashEffect == null)
        {
            dashEffect =
                GetComponent<DashEffect>();
        }

        if (dashEffect == null)
        {
            dashEffect =
                GetComponentInChildren<DashEffect>(true);
        }

        if (dashImpact == null)
        {
            dashImpact =
                GetComponent<DashImpact>();
        }

        if (dashImpact == null)
        {
            dashImpact =
                GetComponentInChildren<DashImpact>(true);
        }

        if (dashTrail == null)
        {
            dashTrail =
                GetComponent<DashTrail>();
        }

        if (dashTrail == null)
        {
            dashTrail =
                GetComponentInChildren<DashTrail>(true);
        }

        if (rb == null)
        {
            Debug.LogError(
                "PlayerMovement: Rigidbody2D НЕ ЗНАЙДЕНИЙ на " +
                gameObject.name
            );
        }

        if (playerCollider == null)
        {
            Debug.LogError(
                "PlayerMovement: Collider2D НЕ ЗНАЙДЕНИЙ на " +
                gameObject.name
            );
        }

        Debug.Log(
            "PlayerMovement: INITIALIZED | " +
            "Player = " +
            gameObject.name +
            " | DashEffect = " +
            (
                dashEffect != null
                    ? "OK"
                    : "NULL"
            ) +
            " | DashImpact = " +
            (
                dashImpact != null
                    ? "OK"
                    : "NULL"
            ) +
            " | DashTrail = " +
            (
                dashTrail != null
                    ? "OK"
                    : "NULL"
            )
        );
    }

    private void Update()
    {
        ReadMovementInput();
        ReadDashInput();

        if (dashTimer > 0f)
        {
            dashTimer -= Time.deltaTime;

            if (dashTimer < 0f)
            {
                dashTimer = 0f;
            }
        }
    }

    private void ReadMovementInput()
    {
        moveInput = Vector2.zero;

        if (ControlsManager.Instance == null)
            return;

        Keyboard keyboard =
            Keyboard.current;

        if (keyboard == null)
            return;

        Key moveUp =
            ControlsManager.Instance.MoveUp;

        Key moveDown =
            ControlsManager.Instance.MoveDown;

        Key moveLeft =
            ControlsManager.Instance.MoveLeft;

        Key moveRight =
            ControlsManager.Instance.MoveRight;

        if (keyboard[moveUp].isPressed)
            moveInput.y += 1f;

        if (keyboard[moveDown].isPressed)
            moveInput.y -= 1f;

        if (keyboard[moveLeft].isPressed)
            moveInput.x -= 1f;

        if (keyboard[moveRight].isPressed)
            moveInput.x += 1f;

        moveInput =
            moveInput.normalized;

        if (moveInput != Vector2.zero)
        {
            lastMoveDirection =
                moveInput;
        }
    }

    private void ReadDashInput()
    {
        if (ControlsManager.Instance == null)
            return;

        Keyboard keyboard =
            Keyboard.current;

        if (keyboard == null)
            return;

        Key dashKey =
            ControlsManager.Instance.Dash;

        if (keyboard[dashKey].wasPressedThisFrame)
        {
            TryDash();
        }
    }

    private void TryDash()
    {
        if (dashTimer > 0f)
            return;

        dashRequested = true;

        dashTimer =
            dashCooldown;

        Debug.Log(
            "PlayerMovement: DASH!"
        );
    }

    private void FixedUpdate()
    {
        if (rb == null)
            return;

        if (dashRequested)
        {
            PerformDash();

            dashRequested = false;

            return;
        }

        rb.MovePosition(
            rb.position +
            moveInput *
            moveSpeed *
            Time.fixedDeltaTime
        );
    }

    private void PerformDash()
    {
        Vector2 oldPosition =
            rb.position;

        Vector2 dashDirection =
            lastMoveDirection.normalized;

        float actualDashDistance =
            GetSafeDashDistance(
                dashDirection
            );

        // ============================================
        // DASH IMPACT
        // ============================================

        if (dashImpact != null)
        {
            dashImpact.CreateImpact(
                oldPosition
            );
        }

        // ============================================
        // OLD AFTERIMAGE
        // ============================================

        if (dashEffect != null)
        {
            dashEffect.CreateAfterimage();
        }

        // ============================================
        // DASH TRAIL
        // ============================================

        if (dashTrail != null)
        {
            dashTrail.CreateTrail();
        }

        // ============================================
        // MOVE
        // ============================================

        Vector2 dashPosition =
            oldPosition +
            dashDirection *
            actualDashDistance;

        rb.MovePosition(
            dashPosition
        );

        // ============================================
        // SOUND
        // ============================================

        if (dashAudioSource != null)
        {
            dashAudioSource.Play();
        }

        Debug.Log(
            "DASH DISTANCE = " +
            actualDashDistance.ToString("0.00") +
            " / " +
            dashDistance.ToString("0.00")
        );
    }

    private float GetSafeDashDistance(
        Vector2 direction
    )
    {
        if (playerCollider == null)
        {
            return dashDistance;
        }

        if (dashBlockLayers.value == 0)
        {
            Debug.LogWarning(
                "PlayerMovement: Dash Block Layers НЕ НАЛАШТОВАНИЙ! " +
                "Dash може проходити крізь стіни."
            );

            return dashDistance;
        }

        RaycastHit2D[] hits =
            new RaycastHit2D[10];

        ContactFilter2D filter =
            new ContactFilter2D();

        filter.useLayerMask = true;
        filter.layerMask =
            dashBlockLayers;

        filter.useTriggers = false;

        int hitCount =
            playerCollider.Cast(
                direction,
                filter,
                hits,
                dashDistance
            );

        float safeDistance =
            dashDistance;

        for (int i = 0; i < hitCount; i++)
        {
            if (hits[i].collider == null)
                continue;

            float hitDistance =
                hits[i].distance;

            float possibleDistance =
                hitDistance -
                dashSkin;

            if (possibleDistance < safeDistance)
            {
                safeDistance =
                    Mathf.Max(
                        0f,
                        possibleDistance
                    );
            }
        }

        return safeDistance;
    }
}