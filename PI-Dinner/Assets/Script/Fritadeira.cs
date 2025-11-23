using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Fritadeira : MonoBehaviour, IInteragivel
{
    [Header("Tempos")]
    [SerializeField] private float timeToFry = 5f;
    [SerializeField] private float timeToBurn = 9f;

    [Header("Partículas")]
    [SerializeField] private ParticleSystem smokePrefab;

    [Header("Som Fritando")]
    [SerializeField] private AudioClip frySound;
    private AudioSource audioSource;

    [Header("Volume pela Distância")]
    [SerializeField] private Transform player;
    [SerializeField] private float maxHearingDistance = 10f;
    [SerializeField] private float minVolume = 0.05f;

    [Header("Barra de Progresso")]
    [SerializeField] private ProgressoComida progressBarPrefab;

    private List<Pastel> pastels = new List<Pastel>();
    private List<float> timers = new List<float>();
    private List<ParticleSystem> smokeParticles = new List<ParticleSystem>();
    private List<ProgressoComida> bars = new List<ProgressoComida>();

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.loop = true;
        audioSource.playOnAwake = false;
    }

    private void Update()
    {
        AtualizarVolumeComDistancia();

        if (pastels.Count == 0)
        {
            if (audioSource.isPlaying)
                audioSource.Stop();
            return;
        }

        for (int i = 0; i < pastels.Count; i++)
        {
            timers[i] += Time.deltaTime;

            var p = pastels[i];

            if (smokeParticles[i] != null)
                smokeParticles[i].transform.position = p.transform.position + Vector3.up * 0.1f;

            switch (p.CurrentState)
            {
                case Pastel.State.Raw:
                    if (timers[i] >= timeToFry)
                    {
                        p.Fry();    
                        timers[i] = 0f;
                    }
                    break;

                case Pastel.State.Fried:
                    if (timers[i] >= timeToBurn - timeToFry)
                    {
                        p.Burn();   
                        timers[i] = 0f;
                    }
                    break;
            }

           
            if ((p.CurrentState == Pastel.State.Raw || p.CurrentState == Pastel.State.Fried) && !audioSource.isPlaying)
            {
                audioSource.clip = frySound;
                audioSource.Play();
            }

           
            if (bars[i] != null)
            {
                float prog = 0f;

                if (p.CurrentState == Pastel.State.Raw)
                    prog = timers[i] / timeToFry;

                else if (p.CurrentState == Pastel.State.Fried)
                    prog = timers[i] / (timeToBurn - timeToFry);

                bars[i].UpdateBar(prog);
            }
        }
    }

    private void AtualizarVolumeComDistancia()
    {
        if (player == null || !audioSource.isPlaying)
            return;

        float dist = Vector3.Distance(player.position, transform.position);
        float n = Mathf.Clamp01(dist / maxHearingDistance);

        audioSource.volume = Mathf.Lerp(1f, minVolume, n);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out Pastel pastel))
            PlacePastel(pastel);
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out Pastel pastel))
            RemovePastel(pastel);
    }

    private void PlacePastel(Pastel pastel)
    {
        if (pastels.Contains(pastel)) return;

        pastels.Add(pastel);
        pastel.EnterFryer();

        ParticleSystem s = Instantiate(smokePrefab, pastel.transform.position + Vector3.up * 0.1f, Quaternion.identity);
        s.Play();
        smokeParticles.Add(s);

        timers.Add(0f);

        ProgressoComida bar = Instantiate(progressBarPrefab);
        bar.Initialize(pastel.transform);
        bars.Add(bar);
    }

    private void RemovePastel(Pastel pastel)
    {
        int index = pastels.IndexOf(pastel);
        if (index < 0) return;

        pastel.ExitFryer();

        if (smokeParticles[index]) smokeParticles[index].Stop();
        if (bars[index]) Destroy(bars[index].gameObject);

        pastels.RemoveAt(index);
        smokeParticles.RemoveAt(index);
        bars.RemoveAt(index);
        timers.RemoveAt(index);
    }

    public void Interact() { }
    public string GetInteractionText() => "Fritadeira";
}
