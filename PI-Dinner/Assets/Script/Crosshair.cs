using UnityEngine;
using UnityEngine.UI;
public class Crosshair : MonoBehaviour
{
    [SerializeField] private Image crosshair;
    [SerializeField] private Sprite crosshairNormal;
    [SerializeField] private Sprite crosshairInteragir;

    private static Crosshair instancia;

    private void Awake()
    {
        instancia = this;
        SetNormal();
    }

    public static void SetNormal()
    {
        if (instancia != null)
            instancia.crosshair.sprite = instancia.crosshairNormal;
    }

    public static void SetInteragir()
    {
        if (instancia != null)
            instancia.crosshair.sprite = instancia.crosshairInteragir;
    }
}
