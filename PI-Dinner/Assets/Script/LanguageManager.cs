using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class LanguageManager : MonoBehaviour
{
    public static LanguageManager Instance;

    public enum Language { Portuguese, English }
    public Language currentLanguage = Language.Portuguese;

    [Header("Botões das bandeiras")]
    [SerializeField] private Button buttonBrasil;
    [SerializeField] private Button buttonEUA;

    [Header("Painel de idioma e animação do menu")]
    [SerializeField] private GameObject painelIdioma;
    [SerializeField] private Animator menuAnimator;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        if (buttonBrasil != null)
            buttonBrasil.onClick.AddListener(() => SelecionarIdioma(Language.Portuguese));

        if (buttonEUA != null)
            buttonEUA.onClick.AddListener(() => SelecionarIdioma(Language.English));

       
        if (PlayerPrefs.HasKey("Idioma"))
        {
            currentLanguage = (Language)PlayerPrefs.GetInt("Idioma");
            AtualizarTextos();
        }
    }

    public void SelecionarIdioma(Language lang)
    {
        currentLanguage = lang;

        PlayerPrefs.SetInt("Idioma", (int)lang);
        PlayerPrefs.Save();

        AtualizarTextos();

        if (painelIdioma != null) painelIdioma.SetActive(false);
        if (menuAnimator != null) menuAnimator.SetTrigger("MostrarMenu");
    }

    public void AtualizarTextos()
    {
        
        var tmpTexts = Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None);
        var uiTexts = Object.FindObjectsByType<UnityEngine.UI.Text>(FindObjectsSortMode.None);

        foreach (var txt in tmpTexts)
        {
            txt.text = AutoTranslator.Translate(txt.text, currentLanguage);
        }

        foreach (var txt in uiTexts)
        {
            txt.text = AutoTranslator.Translate(txt.text, currentLanguage);
        }
    }
}
