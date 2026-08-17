using UnityEngine;

public class AbilityUIAutoHide : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Player")]
    [SerializeField] private Camera gameplayCamera;

    [Header("Fade")]
    [SerializeField] private float visibleAlpha = 1f;
    [SerializeField] private float hiddenAlpha = 0.15f;
    [SerializeField] private float fadeSpeed = 8f;

    [Header("Detection")]
    [SerializeField] private float detectionPadding = 20f;

    private RectTransform rectTransform;

    private GameObject player;

    private void Awake()
    {
        rectTransform =
            GetComponent<RectTransform>();

        if (canvasGroup == null)
        {
            canvasGroup =
                GetComponent<CanvasGroup>();
        }

        if (gameplayCamera == null)
        {
            gameplayCamera =
                Camera.main;
        }
    }

    private void Update()
    {
        FindPlayer();

        if (player == null)
            return;

        if (gameplayCamera == null)
        {
            gameplayCamera =
                Camera.main;

            if (gameplayCamera == null)
                return;
        }

        Vector3 screenPosition =
            gameplayCamera.WorldToScreenPoint(
                player.transform.position
            );

        bool playerUnderUI =
            IsPlayerUnderUI(
                screenPosition
            );

        float targetAlpha =
            playerUnderUI
                ? hiddenAlpha
                : visibleAlpha;

        if (canvasGroup != null)
        {
            canvasGroup.alpha =
                Mathf.Lerp(
                    canvasGroup.alpha,
                    targetAlpha,
                    Time.deltaTime *
                    fadeSpeed
                );
        }
    }

    private void FindPlayer()
    {
        if (player != null)
            return;

        player =
            GameObject.FindGameObjectWithTag(
                "Player1"
            );
    }

    private bool IsPlayerUnderUI(
        Vector3 screenPosition)
    {
        if (rectTransform == null)
            return false;

        if (screenPosition.z < 0f)
            return false;

        RectTransform canvasRect =
            rectTransform;

        Vector2 localPoint;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPosition,
            null,
            out localPoint
        );

        Rect rect =
            canvasRect.rect;

        rect.xMin -= detectionPadding;
        rect.xMax += detectionPadding;
        rect.yMin -= detectionPadding;
        rect.yMax += detectionPadding;

        return rect.Contains(localPoint);
    }
}