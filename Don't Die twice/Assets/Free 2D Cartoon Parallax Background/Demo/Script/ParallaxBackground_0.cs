using UnityEngine;

public class ParallaxBackground_0 : MonoBehaviour
{
    [Header("Parallax")]
    public float[] Layer_Speed = new float[5];
    public GameObject[] Layer_Objects = new GameObject[5];

    [Header("Movement")]
    public bool Move_Background = true;
    public float Movement_Direction = 1f;

    private float[] layerWidth = new float[5];

    private void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            if (Layer_Objects[i] == null)
            {
                Transform layer = transform.Find("Layer_" + i);

                if (layer != null)
                    Layer_Objects[i] = layer.gameObject;
            }
        }

        for (int i = 0; i < 5; i++)
        {
            if (Layer_Objects[i] == null)
                continue;

            SpriteRenderer sr =
                Layer_Objects[i].GetComponent<SpriteRenderer>();

            if (sr == null)
                sr = Layer_Objects[i].GetComponentInChildren<SpriteRenderer>();

            if (sr != null && sr.sprite != null)
            {
                layerWidth[i] =
                    sr.sprite.bounds.size.x *
                    Layer_Objects[i].transform.lossyScale.x;
            }
        }
    }

    private void Update()
    {
        if (!Move_Background)
            return;

        for (int i = 0; i < 5; i++)
        {
            if (Layer_Objects[i] == null)
                continue;

            Transform layer = Layer_Objects[i].transform;

            float speed =
                Layer_Speed[i] *
                Movement_Direction;

            layer.position +=
                Vector3.right *
                speed *
                Time.deltaTime;

            if (layerWidth[i] <= 0)
                continue;

            // Рух вправо
            if (Movement_Direction > 0)
            {
                if (layer.position.x >
                    Camera.main.transform.position.x +
                    layerWidth[i])
                {
                    layer.position -=
                        Vector3.right *
                        layerWidth[i];
                }
            }

            // Рух вліво
            else
            {
                if (layer.position.x <
                    Camera.main.transform.position.x -
                    layerWidth[i])
                {
                    layer.position +=
                        Vector3.right *
                        layerWidth[i];
                }
            }
        }
    }
}
