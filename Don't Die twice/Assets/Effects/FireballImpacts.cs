using System.Collections;
using UnityEngine;

public class FireballImpact : MonoBehaviour
{
    [Header("Effect")]
    [SerializeField] private float duration = 0.25f;
    [SerializeField] private float startScale = 0.4f;
    [SerializeField] private float endScale = 1.4f;

    [Header("Appearance")]
    [SerializeField] private float startAlpha = 0.8f;
    [SerializeField] private float endAlpha = 0f;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer =
            GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        StartCoroutine(
            PlayEffect()
        );
    }

    private IEnumerator PlayEffect()
    {
        float timer = 0f;

        Vector3 startScaleVector =
            Vector3.one *
            startScale;

        Vector3 endScaleVector =
            Vector3.one *
            endScale;

        transform.localScale =
            startScaleVector;

        Color startColor =
            spriteRenderer != null
                ? spriteRenderer.color
                : Color.white;

        startColor.a =
            startAlpha;

        if (spriteRenderer != null)
        {
            spriteRenderer.color =
                startColor;
        }

        while (
            timer < duration
        )
        {
            timer +=
                Time.deltaTime;

            float progress =
                Mathf.Clamp01(
                    timer / duration
                );

            transform.localScale =
                Vector3.Lerp(
                    startScaleVector,
                    endScaleVector,
                    progress
                );

            if (spriteRenderer != null)
            {
                Color color =
                    startColor;

                color.a =
                    Mathf.Lerp(
                        startAlpha,
                        endAlpha,
                        progress
                    );

                spriteRenderer.color =
                    color;
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}