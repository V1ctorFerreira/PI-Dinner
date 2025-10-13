using UnityEngine;
using System.Collections;

public class MusicaAmbiente : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform locationCenter;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource outsideSource;
    [SerializeField] private AudioSource insideSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip outsideMusic;
    [SerializeField] private AudioClip insideMusic;

    [Header("Distancia e Fade")]
    [SerializeField] private float fadeSpeed = 1.5f;
    [SerializeField] private float insideDistance = 10f;

    [Header("Volumes")]
    [Range(0f, 1f)][SerializeField] private float outsideVolume = 1f;
    [Range(0f, 1f)][SerializeField] private float insideVolume = 1f;

    private bool isInside = false;
    private bool isFading = false;

    private void Start()
    {
        if (outsideSource != null)
        {
            outsideSource.clip = outsideMusic;
            outsideSource.loop = true;
            outsideSource.volume = outsideVolume;
            outsideSource.Play();
        }

        if (insideSource != null)
        {
            insideSource.clip = insideMusic;
            insideSource.loop = true;
            insideSource.volume = 0f; 
            insideSource.Play();
        }
    }

    private void Update()
    {
        if (player == null || locationCenter == null || outsideSource == null || insideSource == null) return;

        float distance = Vector3.Distance(player.position, locationCenter.position);

        if (!isInside && distance <= insideDistance)
        {
            isInside = true;
            StartCoroutine(FadeMusic(insideSource, outsideSource, insideVolume, outsideVolume));
        }
        else if (isInside && distance > insideDistance)
        {
            isInside = false;
            StartCoroutine(FadeMusic(outsideSource, insideSource, outsideVolume, insideVolume));
        }
    }

    private IEnumerator FadeMusic(AudioSource fadeIn, AudioSource fadeOut, float targetInVolume, float targetOutVolume)
    {
        if (isFading) yield break;
        isFading = true;

        while (fadeIn.volume < targetInVolume || fadeOut.volume > 0f)
        {
            if (fadeIn.volume < targetInVolume)
                fadeIn.volume += Time.deltaTime * fadeSpeed;
            if (fadeOut.volume > 0f)
                fadeOut.volume -= Time.deltaTime * fadeSpeed;

            yield return null;
        }

        fadeIn.volume = targetInVolume;
        fadeOut.volume = 0f;
        isFading = false;
    }
}
