using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Grelha : MonoBehaviour, IInteragivel
{
    [Header("Tempos de cozimento")]
    [SerializeField] private float timeToCook = 5f;
    [SerializeField] private float timeToBurn = 10f;

    [Header("Partícula de fumaça")]
    [SerializeField] private ParticleSystem smokeParticle;

    private CarneBurguer currentMeat;
    private float timer;

    private void Start()
    {
        if (smokeParticle != null)
            smokeParticle.Stop();
    }

    private void Update()
    {
        if (currentMeat == null) return;

        timer += Time.deltaTime;

        if (smokeParticle != null)
        {
            smokeParticle.transform.position = currentMeat.transform.position + Vector3.up * 0.01f;

            if ((currentMeat.CurrentState == CarneBurguer.State.Raw || currentMeat.CurrentState == CarneBurguer.State.Cooked)
                && !smokeParticle.isPlaying)
            {
                smokeParticle.Play();
            }

            if (currentMeat.CurrentState == CarneBurguer.State.Burned && smokeParticle.isPlaying)
            {
                smokeParticle.Stop();
            }
        }

        if (currentMeat.CurrentState == CarneBurguer.State.Raw && timer >= timeToCook)
        {
            currentMeat.Cook();
            timer = 0f;
        }
        else if (currentMeat.CurrentState == CarneBurguer.State.Cooked && timer >= timeToBurn - timeToCook)
        {
            currentMeat.Burn();
            timer = 0f;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out CarneBurguer meat))
        {
            PlaceMeat(meat);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out CarneBurguer meat))
        {
            RemoveMeat(meat);
        }
    }

    public void PlaceMeat(CarneBurguer meat)
    {
        if (currentMeat == null)
        {
            currentMeat = meat;
            timer = 0f;
        }
    }

    public void RemoveMeat(CarneBurguer meat)
    {
        if (currentMeat == meat)
        {
            currentMeat = null;
            timer = 0f;
            if (smokeParticle != null && smokeParticle.isPlaying)
                smokeParticle.Stop();
        }
    }

    public void Interact()
    {
        
    }

    public string GetInteractionText()
    {
        return "Grelha";
    }
}
