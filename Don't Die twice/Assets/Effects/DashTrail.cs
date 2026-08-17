using System.Collections;
using UnityEngine;

public class DashTrail : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer characterVisual;

    [Header("Trail")]
    [SerializeField] private int trailCount = 5;
    [SerializeField] private float trailLifetime = 0.3f;
    [SerializeField] private float spawnDelay = 0.035f;

    [Header("Appearance")]
    [SerializeField] private float firstAlpha = 0.3f;
    [SerializeField] private float lastAlpha = 0.04f;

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
                "DashTrail: SpriteRenderer НЕ ЗНАЙДЕНИЙ на " +
                gameObject.name
            );
        }
    }

    public void CreateTrail()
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
            CreateTrailEffect()
        );
    }

    private IEnumerator CreateTrailEffect()
    {
        for (int i = 0; i < trailCount; i++)
        {
            CreateTrailImage(i);

            yield return new WaitForSeconds(
                spawnDelay
            );
        }
    }

    private void CreateTrailImage(int index)
    {
        if (characterVisual == null)
            return;

        GameObject trail =
            new GameObject("DashTrail");

        trail.transform.position =
            characterVisual.transform.position;

        trail.transform.rotation =
            characterVisual.transform.rotation;

        trail.transform.localScale =
            characterVisual.transform.lossyScale;

        SpriteRenderer renderer =
            trail.AddComponent<SpriteRenderer>();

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

        float progress =
            trailCount <= 1
                ? 0f
                : (float)index /
                  (trailCount - 1);

        float alpha =
            Mathf.Lerp(
                firstAlpha,
                lastAlpha,
                progress
            );

        Color color =
            characterVisual.color;

        color.a =
            alpha;

        renderer.color =
            color;

        StartCoroutine(
            FadeTrail(
                renderer
            )
        );
    }

    private IEnumerator FadeTrail(
        SpriteRenderer renderer
    )
    {
        if (renderer == null)
            yield break;

        float timer = 0f;

        Color startColor =
            renderer.color;

        while (
            timer < trailLifetime
        )
        {
            if (renderer == null)
                yield break;

            timer += Time.deltaTime;

            float progress =
                Mathf.Clamp01(
                    timer / trailLifetime
                );

            Color color =
                startColor;

            color.a =
                Mathf.Lerp(
                    startColor.a,
                    0f,
                    progress
                );

            renderer.color =
                color;

            yield return null;
        }

        if (renderer != null)
        {
            Destroy(
                renderer.gameObject
            );
        }
    }
}