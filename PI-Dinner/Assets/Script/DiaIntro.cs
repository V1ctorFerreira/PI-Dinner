using System.Collections;
using UnityEngine;
using TMPro;

public class DiaIntro : MonoBehaviour
{
    [Header("Painel,Text,Som")]
    [SerializeField] private CanvasGroup fadeCanvas;
    [SerializeField] private TextMeshProUGUI dayText;
    [SerializeField] private AudioSource typingSound;
    [SerializeField] private AudioSource[] sonsQueDevemPausar;

    [Header("Player")]
    [SerializeField] private FirstPersonController player;

    [Header("Feed Config")]
    [SerializeField] private string textoDia = "DAY 1";
    [SerializeField] private float tempoFadeOut = 1.5f;
    [SerializeField] private float tempoExibicao = 2f;
    [SerializeField] private float velocidadeDigitar = 0.1f;

    private bool[] sonsQueEstavamTocando;

    void Start()
    {
        
        if (SaveSystem.continuarCarregado)
        {
            fadeCanvas.gameObject.SetActive(false);
            dayText.text = "";
            player.playerCanMove = true;
            player.cameraCanMove = true;

       
            SaveSystem.continuarCarregado = false;

            return;
        }

        StartCoroutine(IntroSequence());
    }

    IEnumerator IntroSequence()
    {
        fadeCanvas.alpha = 1f;
        player.playerCanMove = false;
        player.cameraCanMove = false;
        dayText.text = "";

        sonsQueEstavamTocando = new bool[sonsQueDevemPausar.Length];
        for (int i = 0; i < sonsQueDevemPausar.Length; i++)
        {
            if (sonsQueDevemPausar[i] != null)
            {
                sonsQueEstavamTocando[i] = sonsQueDevemPausar[i].isPlaying;
                sonsQueDevemPausar[i].Pause();
            }
        }

        yield return new WaitForSeconds(0.5f);

        if (typingSound != null)
            typingSound.Play();

        foreach (char c in textoDia)
        {
            dayText.text += c;
            yield return new WaitForSeconds(velocidadeDigitar);
        }

        yield return new WaitForSeconds(tempoExibicao);

        float t = 0f;
        float volumeInicial = typingSound != null ? typingSound.volume : 1f;
        while (t < tempoFadeOut)
        {
            t += Time.deltaTime;
            fadeCanvas.alpha = 1 - (t / tempoFadeOut);
            if (typingSound != null)
                typingSound.volume = Mathf.Lerp(volumeInicial, 0f, t / tempoFadeOut);
            yield return null;
        }

        if (typingSound != null)
        {
            typingSound.Stop();
            typingSound.volume = volumeInicial;
        }

        fadeCanvas.gameObject.SetActive(false);

        for (int i = 0; i < sonsQueDevemPausar.Length; i++)
        {
            if (sonsQueDevemPausar[i] != null && sonsQueEstavamTocando[i])
                sonsQueDevemPausar[i].UnPause();
        }

        player.playerCanMove = true;
        player.cameraCanMove = true;
    }
}
