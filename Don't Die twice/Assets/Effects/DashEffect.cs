using System.Collections;
using UnityEngine;

public class DashEffect : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer characterVisual;

    [Header("Afterimage")]
    [SerializeField] private int afterimageCount = 4;
    [SerializeField] private float afterimageLifetime = 0.28f;
    [SerializeField] private float spawnDelay = 0.045f;

    [Header("Appearance")]
    [SerializeField] private float firstAlpha = 0.35f;
    [SerializeField] private float lastAlpha = 0.08f;

    private void Awake()
    {
        FindCharacterVisual();

        Debug.Log(
            "DashEffect: AWAKE | OBJECT = " +
            gameObject.name +
            " | SPRITE = " +
            (
                characterVisual != null
                    ? characterVisual.name
                    : "NULL"
            )
        );
    }

    private void FindCharacterVisual()
    {
        if (characterVisual != null)
            return;

        Transform characterVisualTransform =
            transform.Find("Character Visual");

        if (characterVisualTransform != null)
        {
            characterVisual =
                characterVisualTransform.GetComponent<SpriteRenderer>();
        }

        if (characterVisual == null)
        {
            SpriteRenderer[] renderers =
                GetComponentsInChildren<SpriteRenderer>(true);

            foreach (SpriteRenderer renderer in renderers)
            {
                if (renderer.gameObject.name == "Character Visual")
                {
                    characterVisual = renderer;
                    break;
                }
            }
        }

        if (characterVisual == null)
        {
            SpriteRenderer[] renderers =
                GetComponentsInChildren<SpriteRenderer>(true);

            if (renderers.Length > 0)
            {
                characterVisual = renderers[0];
            }
        }

        if (characterVisual == null)
        {
            Debug.LogError(
                "DashEffect: SpriteRenderer НЕ ЗНАЙДЕНИЙ на " +
                gameObject.name
            );
        }
    }

    public void CreateAfterimage()
    {
        if (characterVisual == null)
        {
            FindCharacterVisual();
        }

        if (characterVisual == null)
        {
            Debug.LogError(
                "DashEffect: НЕМАЄ Character Visual!"
            );

            return;
        }

        if (characterVisual.sprite == null)
        {
            Debug.LogError(
                "DashEffect: У Character Visual немає Sprite!"
            );

            return;
        }

        Debug.Log(
            "DashEffect: CREATE | PLAYER = " +
            transform.root.name
        );

        StartCoroutine(CreateAfterimages());
    }

    private IEnumerator CreateAfterimages()
    {
        for (int i = 0; i < afterimageCount; i++)
        {
            CreateSingleAfterimage(i);

            yield return new WaitForSeconds(
                spawnDelay
            );
        }
    }

    private void CreateSingleAfterimage(int index)
    {
        if (characterVisual == null)
            return;

        GameObject afterimage =
            new GameObject("DashAfterimage");

        afterimage.transform.position =
            characterVisual.transform.position;

        afterimage.transform.rotation =
            characterVisual.transform.rotation;

        afterimage.transform.localScale =
            characterVisual.transform.lossyScale;

        SpriteRenderer renderer =
            afterimage.AddComponent<SpriteRenderer>();

        renderer.sprite =
            characterVisual.sprite;

        renderer.flipX =
            characterVisual.flipX;

        renderer.flipY =
            characterVisual.flipY;

        renderer.sortingLayerID =
            characterVisual.sortingLayerID;

        // ВАЖЛИВО:
        // ставимо той самий sorting order,
        // щоб afterimage гарантовано було видно.
        renderer.sortingOrder =
            characterVisual.sortingOrder;

        float progress =
            afterimageCount <= 1
                ? 0f
                : (float)index /
                  (afterimageCount - 1);

        float alpha =
            Mathf.Lerp(
                firstAlpha,
                lastAlpha,
                progress
            );

        Color color =
            characterVisual.color;

        color.a = alpha;

        renderer.color = color;

        StartCoroutine(
            FadeAfterimage(renderer)
        );
    }

    private IEnumerator FadeAfterimage(
        SpriteRenderer renderer
    )
    {
        if (renderer == null)
            yield break;

        float timer = 0f;

        Color startColor =
            renderer.color;

        while (
            timer < afterimageLifetime
        )
        {
            if (renderer == null)
                yield break;

            timer += Time.deltaTime;

            float progress =
                timer /
                afterimageLifetime;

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