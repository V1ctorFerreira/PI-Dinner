using UnityEngine;
using UnityEngine.UI;

public class Crosshair : MonoBehaviour
{
    [SerializeField] private Image crosshair;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite interactSprite;

    private static Crosshair instance;

    private void Awake()
    {
        instance = this;
        SetNormal();
    }

    public static void SetNormal()
    {
        if (instance != null)
            instance.crosshair.sprite = instance.normalSprite;
    }

    public static void SetInteract()
    {
        if (instance != null)
            instance.crosshair.sprite = instance.interactSprite;
    }
}
