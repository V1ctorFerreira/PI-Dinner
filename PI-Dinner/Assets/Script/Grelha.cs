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
        if (meats.Count == 0)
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
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out CarneFatiada meat))
        {
            PlaceMeat(meat);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out CarneFatiada meat))
        {
            RemoveMeat(meat);
        }
    }

    public void PlaceMeat(CarneFatiada meat)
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

    public void RemoveMeat(CarneFatiada meat)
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

        if (meats.Count == 0 && audioSource.isPlaying)
            audioSource.Stop();
    }

    public void Interact() { }

    public string GetInteractionText()
    {
        return "Grelha";
    }
}
