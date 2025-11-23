using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Crosshair : MonoBehaviour
{
    [SerializeField] private Image crosshair;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite interactSprite;
    [SerializeField] private TMP_Text interactionText;

    private static Crosshair instance;

    private void Awake()
    {
        instance = this;
        SetNormal();
        SetText("");
    }

    public static void SetNormal()
    {
        if (instance != null)
        {
            instance.crosshair.sprite = instance.normalSprite;
            instance.SetText("");
        }
    }

    public static void SetInteract(string text)
    {
        if (instance != null)
        {
           
            if (text != "Grelha" && text != "Lixeira" && text != "Quadro pedido" && text != "Relógio Ponto" && text != "Fritadeira")
            {
                instance.crosshair.sprite = instance.interactSprite;
            }

            instance.SetText(text);
        }
    }

    private void SetText(string text)
    {
        if (interactionText != null)
            interactionText.text = text;
    }
}
