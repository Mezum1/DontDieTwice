using System.Collections;
using UnityEngine;

public class DashImpact : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer characterVisual;

    [Header("Impact")]
    [SerializeField] private float impactDuration = 0.18f;
    [SerializeField] private float startScale = 0.35f;
    [SerializeField] private float endScale = 1.2f;

    [Header("Appearance")]
    [SerializeField] private float startAlpha = 0.45f;
    [SerializeField] private float endAlpha = 0f;

    private void Awake()
    {
        FindCharacterVisual();
    }

    private void FindCharacterVisual()
    {
        if (characterVisual != null)
            return;

        Transform visual =
            transform.Find("Character Visual");

        if (visual != null)
        {
            characterVisual =
                visual.GetComponent<SpriteRenderer>();
        }

        if (characterVisual == null)
        {
            characterVisual =
                GetComponentInChildren<SpriteRenderer>(true);
        }

        if (characterVisual == null)
        {
            Debug.LogError(
                "DashImpact: SpriteRenderer НЕ ЗНАЙДЕНИЙ на " +
                gameObject.name
            );
        }
    }

    public void CreateImpact(Vector2 position)
    {
        if (characterVisual == null)
        {
            FindCharacterVisual();
        }

        if (characterVisual == null)
            return;

        if (characterVisual.sprite == null)
            return;

        StartCoroutine(
            CreateImpactEffect(position)
        );
    }

    private IEnumerator CreateImpactEffect(
        Vector2 position
    )
    {
        GameObject impact =
            new GameObject("DashImpact");

        impact.transform.position =
            position;

        impact.transform.rotation =
            characterVisual.transform.rotation;

        impact.transform.localScale =
            Vector3.one * startScale;

        SpriteRenderer renderer =
            impact.AddComponent<SpriteRenderer>();

        renderer.sprite =
            characterVisual.sprite;

        renderer.flipX =
            characterVisual.flipX;

        renderer.flipY =
            characterVisual.flipY;

        renderer.sortingLayerID =
            characterVisual.sortingLayerID;

        renderer.sortingOrder =
            characterVisual.sortingOrder - 1;

        Color startColor =
            characterVisual.color;

        startColor.a =
            startAlpha;

        renderer.color =
            startColor;

        float timer = 0f;

        while (timer < impactDuration)
        {
            if (renderer == null)
                yield break;

            timer += Time.deltaTime;

            float progress =
                Mathf.Clamp01(
                    timer / impactDuration
                );

            float scale =
                Mathf.Lerp(
                    startScale,
                    endScale,
                    progress
                );

            impact.transform.localScale =
                Vector3.one * scale;

            Color color =
                startColor;

            color.a =
                Mathf.Lerp(
                    startAlpha,
                    endAlpha,
                    progress
                );

            renderer.color =
                color;

            yield return null;
        }

        if (impact != null)
        {
            Destroy(impact);
        }
    }
}