using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Carro : MonoBehaviour, IInteragivel
{
    [Header("Configurações de Cena")]
    [SerializeField] private string nomeCena = "Dia2";

    [Header("Fade e Som")]
    [SerializeField] private CanvasGroup fadeCanvas; 
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private AudioClip somEntrarCarro;
    private AudioSource audioSource;

    private bool podeEntrar = false;
    private bool emTransicao = false;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void Interact()
    {
        if (podeEntrar && !emTransicao)
        {
            StartCoroutine(EntrarNoCarro());
        }
    }

    private IEnumerator EntrarNoCarro()
    {
        emTransicao = true;

     
        if (somEntrarCarro != null)
        {
            audioSource.PlayOneShot(somEntrarCarro);
        }

        
        if (fadeCanvas != null)
        {
            yield return StartCoroutine(FadeIn());
        }

       
        if (somEntrarCarro != null)
        {
            yield return new WaitForSeconds(somEntrarCarro.length * 0.5f);
        }

        SceneManager.LoadScene(nomeCena);
    }

    private IEnumerator FadeIn()
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fadeCanvas.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            yield return null;
        }
    }

    public string GetInteractionText()
    {
        return podeEntrar ? "Entrar" : "Carro";
    }

    public void EnableCarInteraction()
    {
        podeEntrar = true;
        Crosshair.SetNormal();
    }
}
