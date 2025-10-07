using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Grelha : MonoBehaviour, IInteragivel
{
    [Header("Tempos de cozimento")]
    [SerializeField] private float timeToCook = 5f;
    [SerializeField] private float timeToBurn = 10f;

    [Header("Partícula de fumaça")]
    [SerializeField] private ParticleSystem smokeParticlePrefab;

    [Header("Som Assando")]
    [SerializeField] private AudioClip cookingSound;
    private AudioSource audioSource;

    private List<CarneFatiada> meats = new List<CarneFatiada>();
    private List<ParticleSystem> smokeParticles = new List<ParticleSystem>();
    private List<float> timers = new List<float>();

    private List<Salsicha> sausages = new List<Salsicha>();
    private List<ParticleSystem> sausageSmoke = new List<ParticleSystem>();
    private List<float> sausageTimers = new List<float>();

    private void Awake()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.loop = true;
        audioSource.playOnAwake = false;
    }

    private void Update()
    {
        if (meats.Count == 0 && sausages.Count == 0)
        {
            if (audioSource.isPlaying)
                audioSource.Stop();
            return;
        }

        for (int i = 0; i < meats.Count; i++)
        {
            timers[i] += Time.deltaTime;

            if (smokeParticles[i] != null)
                smokeParticles[i].transform.position = meats[i].transform.position + Vector3.up * 0.01f;

            var state = meats[i].CurrentState;

            if ((state == CarneFatiada.State.Raw || state == CarneFatiada.State.Cooked))
            {
                if (!smokeParticles[i].isPlaying)
                    smokeParticles[i].Play();

                if (!audioSource.isPlaying && cookingSound != null)
                    audioSource.PlayOneShot(cookingSound);
            }

            if (state == CarneFatiada.State.Burned)
            {
                if (smokeParticles[i].isPlaying)
                    smokeParticles[i].Stop();
            }

            if (state == CarneFatiada.State.Raw && timers[i] >= timeToCook)
            {
                meats[i].Cook();
                timers[i] = 0f;
            }
            else if (state == CarneFatiada.State.Cooked && timers[i] >= timeToBurn - timeToCook)
            {
                meats[i].Burn();
                timers[i] = 0f;
            }
        }

        for (int i = 0; i < sausages.Count; i++)
        {
            sausageTimers[i] += Time.deltaTime;

            if (sausageSmoke[i] != null)
                sausageSmoke[i].transform.position = sausages[i].transform.position + Vector3.up * 0.01f;

            var state = sausages[i].CurrentState;

            if ((state == Salsicha.State.Raw || state == Salsicha.State.Cooked))
            {
                if (!sausageSmoke[i].isPlaying)
                    sausageSmoke[i].Play();

                if (!audioSource.isPlaying && cookingSound != null)
                    audioSource.PlayOneShot(cookingSound);
            }

            if (state == Salsicha.State.Burned)
            {
                if (sausageSmoke[i].isPlaying)
                    sausageSmoke[i].Stop();
            }

            if (state == Salsicha.State.Raw && sausageTimers[i] >= timeToCook)
            {
                sausages[i].Cook();
                sausageTimers[i] = 0f;
            }
            else if (state == Salsicha.State.Cooked && sausageTimers[i] >= timeToBurn - timeToCook)
            {
                sausages[i].Burn();
                sausageTimers[i] = 0f;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out CarneFatiada carne))
        {
            PlaceMeat(carne);
        }
        else if (collision.gameObject.TryGetComponent(out Salsicha salsicha))
        {
            PlaceSausage(salsicha);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out CarneFatiada carne))
        {
            RemoveMeat(carne);
        }
        else if (collision.gameObject.TryGetComponent(out Salsicha salsicha))
        {
            RemoveSausage(salsicha);
        }
    }

    private void PlaceMeat(CarneFatiada meat)
    {
        if (!meats.Contains(meat))
        {
            meats.Add(meat);
            ParticleSystem smoke = smokeParticlePrefab != null ? Instantiate(smokeParticlePrefab) : null;
            if (smoke != null) smoke.Stop();
            smokeParticles.Add(smoke);
            timers.Add(0f);

            if (cookingSound != null && !audioSource.isPlaying)
                audioSource.Play();
        }
    }

    private void RemoveMeat(CarneFatiada meat)
    {
        int index = meats.IndexOf(meat);
        if (index >= 0)
        {
            if (smokeParticles[index] != null && smokeParticles[index].isPlaying)
                smokeParticles[index].Stop();

            meats.RemoveAt(index);
            smokeParticles.RemoveAt(index);
            timers.RemoveAt(index);
        }

        if (meats.Count == 0 && sausages.Count == 0 && audioSource.isPlaying)
            audioSource.Stop();
    }

    private void PlaceSausage(Salsicha salsicha)
    {
        if (!sausages.Contains(salsicha))
        {
            sausages.Add(salsicha);
            sausageTimers.Add(0f);
            ParticleSystem smoke = smokeParticlePrefab != null ? Instantiate(smokeParticlePrefab) : null;
            if (smoke != null) smoke.Stop();
            sausageSmoke.Add(smoke);

            if (cookingSound != null && !audioSource.isPlaying)
                audioSource.Play();
        }
    }

    private void RemoveSausage(Salsicha salsicha)
    {
        int index = sausages.IndexOf(salsicha);
        if (index >= 0)
        {
            if (sausageSmoke[index] != null)
                sausageSmoke[index].Stop();

            sausages.RemoveAt(index);
            sausageSmoke.RemoveAt(index);
            sausageTimers.RemoveAt(index);
        }

        if (meats.Count == 0 && sausages.Count == 0 && audioSource.isPlaying)
            audioSource.Stop();
    }

    public void Interact() { }

    public string GetInteractionText()
    {
        return "Grelha";
    }
}
