using UnityEngine;

public class BackgroundSelector : MonoBehaviour
{
    [SerializeField] private GameObject background1;
    [SerializeField] private GameObject background2;
    [SerializeField] private GameObject background3;
    [SerializeField] private GameObject background4;
    [SerializeField] private GameObject background5;
    [SerializeField] private GameObject background6;
    [SerializeField] private GameObject background7;
    [SerializeField] private GameObject background8;

    private int currentBackground = 0;

    private GameObject[] backgrounds;

    private void Awake()
    {
        backgrounds = new GameObject[]
        {
            background1,
            background2,
            background3,
            background4,
            background5,
            background6,
            background7,
            background8
        };
    }

    private void Start()
    {
        ShowBackground();
    }

    public void NextBackground()
    {
        currentBackground++;

        if (currentBackground >= backgrounds.Length)
            currentBackground = 0;

        ShowBackground();
    }

    public void PreviousBackground()
    {
        currentBackground--;

        if (currentBackground < 0)
            currentBackground = backgrounds.Length - 1;

        ShowBackground();
    }

    private void ShowBackground()
    {
        for (int i = 0; i < backgrounds.Length; i++)
        {
            if (backgrounds[i] != null)
                backgrounds[i].SetActive(i == currentBackground);
        }
    }
}