using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(Collider))]
public class Grelha : MonoBehaviour, IInteragivel
{
    [Header("Tempos de cozimento")]
    [SerializeField] private float timeToCook = 5f;
    [SerializeField] private float timeToBurn = 10f;

    [Header("Partículas")]
    [SerializeField] private ParticleSystem smokeParticlePrefab;

    [Header("Som Assando")]
    [SerializeField] private AudioClip cookingSound;
    private AudioSource audioSource;

    [Header("Som Distancia")]
    [SerializeField] private Transform player;
    [SerializeField] private float maxHearingDistance = 10f;
    [SerializeField] private float minVolume = 0.05f;

    [Header("Progresso Assando")]
    [SerializeField] private ProgressoComida progressBarPrefab;

    private List<CarneFatiada> meats = new List<CarneFatiada>();
    private List<ParticleSystem> smokeParticles = new List<ParticleSystem>();
    private List<float> timers = new List<float>();
    private List<ProgressoComida> meatBars = new List<ProgressoComida>();

    private List<Salsicha> sausages = new List<Salsicha>();
    private List<ParticleSystem> sausageSmoke = new List<ParticleSystem>();
    private List<float> sausageTimers = new List<float>();
    private List<ProgressoComida> sausageBars = new List<ProgressoComida>();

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
                {
                    audioSource.clip = cookingSound;
                    audioSource.Play();
                }
            }

            if (state == CarneFatiada.State.Burned || state == CarneFatiada.State.Spoiled)
            {
                if (smokeParticles[i].isPlaying)
                    smokeParticles[i].Stop();

                if (meatBars[i] != null)
                {
                    Destroy(meatBars[i].gameObject);
                    meatBars[i] = null;
                }
            }


            if (meatBars[i] != null)
            {
                float progress = 0f;
                if (state == CarneFatiada.State.Raw)
                    progress = timers[i] / timeToCook;
                else if (state == CarneFatiada.State.Cooked)
                    progress = timers[i] / (timeToBurn - timeToCook);
                meatBars[i].UpdateBar(progress);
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
                {
                    audioSource.clip = cookingSound;
                    audioSource.Play();
                }
            }

            if (state == Salsicha.State.Burned || state == Salsicha.State.Spoiled)
            {
                if (sausageSmoke[i].isPlaying)
                    sausageSmoke[i].Stop();

                if (sausageBars[i] != null)
                {
                    Destroy(sausageBars[i].gameObject);
                    sausageBars[i] = null;
                }
            }

           
            if (sausageBars[i] != null)
            {
                float progress = 0f;
                if (state == Salsicha.State.Raw)
                    progress = sausageTimers[i] / timeToCook;
                else if (state == Salsicha.State.Cooked)
                    progress = sausageTimers[i] / (timeToBurn - timeToCook);
                sausageBars[i].UpdateBar(progress);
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

    private void AtualizarVolumeComDistancia()
    {
        if (player == null || audioSource == null || !audioSource.isPlaying)
            return;

        float distance = Vector3.Distance(player.position, transform.position);
        float normalized = Mathf.Clamp01(distance / maxHearingDistance);
        audioSource.volume = Mathf.Lerp(1f, minVolume, normalized);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out CarneFatiada carne))
            PlaceMeat(carne);
        else if (collision.gameObject.TryGetComponent(out Salsicha salsicha))
            PlaceSausage(salsicha);
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out CarneFatiada carne))
            RemoveMeat(carne);
        else if (collision.gameObject.TryGetComponent(out Salsicha salsicha))
            RemoveSausage(salsicha);
    }

    private void PlaceMeat(CarneFatiada meat)
    {
        if (!meats.Contains(meat))
        {
            meats.Add(meat);
            meat.EnterGrill();

            ParticleSystem smoke = smokeParticlePrefab != null ? Instantiate(smokeParticlePrefab) : null;
            if (smoke != null) smoke.Stop();
            smokeParticles.Add(smoke);
            timers.Add(0f);

           ProgressoComida bar = Instantiate(progressBarPrefab);
            bar.Initialize(meat.transform);
            meatBars.Add(bar);
        }
    }

    private void RemoveMeat(CarneFatiada meat)
    {
        int index = meats.IndexOf(meat);
        if (index >= 0)
        {
            meat.ExitGrill();
            if (smokeParticles[index] != null)
                smokeParticles[index].Stop();

            if (meatBars[index] != null)
                Destroy(meatBars[index].gameObject);

            meats.RemoveAt(index);
            smokeParticles.RemoveAt(index);
            timers.RemoveAt(index);
            meatBars.RemoveAt(index);
        }
    }

    private void PlaceSausage(Salsicha salsicha)
    {
        if (!sausages.Contains(salsicha))
        {
            sausages.Add(salsicha);
            salsicha.EnterGrill();

            ParticleSystem smoke = smokeParticlePrefab != null ? Instantiate(smokeParticlePrefab) : null;
            if (smoke != null) smoke.Stop();
            sausageSmoke.Add(smoke);
            sausageTimers.Add(0f);

            ProgressoComida bar = Instantiate(progressBarPrefab);
            bar.Initialize(salsicha.transform);
            sausageBars.Add(bar);
        }
    }

    private void RemoveSausage(Salsicha salsicha)
    {
        int index = sausages.IndexOf(salsicha);
        if (index >= 0)
        {
            salsicha.ExitGrill();
            if (sausageSmoke[index] != null)
                sausageSmoke[index].Stop();

            if (sausageBars[index] != null)
                Destroy(sausageBars[index].gameObject);

            sausages.RemoveAt(index);
            sausageSmoke.RemoveAt(index);
            sausageTimers.RemoveAt(index);
            sausageBars.RemoveAt(index);
        }
    }

    public void Interact() { }
    public string GetInteractionText() => "Grelha";
}
