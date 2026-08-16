using UnityEngine;

public class MenuBackground : MonoBehaviour
{
    [SerializeField] private float speed = 0.5f;
    [SerializeField] private float distance = 2f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        float movement = Mathf.Sin(Time.unscaledTime * speed) * distance;

        transform.position = new Vector3(
            startPosition.x + movement,
            startPosition.y,
            startPosition.z
        );
    }
}