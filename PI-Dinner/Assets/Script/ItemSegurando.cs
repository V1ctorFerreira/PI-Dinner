using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ItemSegurando : MonoBehaviour
{
    public static ItemSegurando Instance;

    [Header("Fire1")]
    [SerializeField] private Image fire1Icon;
   [SerializeField] private TMP_Text textoJogar;
    [Header("Fire2")]
    [SerializeField] private Image fire2Icon;
    [SerializeField] private TMP_Text textoSoltar;

    private void Awake()
    {
        Instance = this;
        Hide(); 
    }

    public void Appear()
    {
        fire1Icon.gameObject.SetActive(true);
        textoJogar.gameObject.SetActive(true);
        fire2Icon.gameObject.SetActive(true);
        textoSoltar.gameObject.SetActive(true);
    }

    public void Hide()
    {
        fire1Icon.gameObject.SetActive(false);
        textoJogar.gameObject.SetActive(false);
        fire2Icon.gameObject.SetActive(false);
        textoSoltar.gameObject.SetActive(false);
    }
}