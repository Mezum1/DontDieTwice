using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using System;

public class MenuTextButton : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    private TextMeshProUGUI text;
    private Action clickAction;

    private Color normalColor;
    private Color hoverColor;

    public void Setup(
        string buttonText,
        bool isPlayAgain,
        Action action)
    {
        clickAction = action;

        text =
            GetComponent<TextMeshProUGUI>();

        if (text == null)
            return;

        text.text = buttonText;

        text.raycastTarget = false;

        text.alignment =
            TextAlignmentOptions.Center;

        text.enableWordWrapping = false;

        if (isPlayAgain)
        {
            text.fontSize = 34f;
            normalColor = Color.white;
        }
        else
        {
            text.fontSize = 27f;

            normalColor =
                new Color(0.65f, 0.65f, 0.65f);
        }

        hoverColor =
            new Color(1f, 0.15f, 0.15f);

        text.color = normalColor;
    }

    public void OnPointerEnter(
        PointerEventData eventData)
    {
        if (text != null)
            text.color = hoverColor;
    }

    public void OnPointerExit(
        PointerEventData eventData)
    {
        if (text != null)
            text.color = normalColor;
    }
}
