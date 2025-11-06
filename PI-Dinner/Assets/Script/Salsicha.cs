using UnityEngine;

public class Salsicha : MonoBehaviour, IPegavel, IInteragivel
{
    public enum State { Raw, Cooked, Burned, Spoiled }
    public State CurrentState = State.Raw;

    [Header("Player pegar")]
    [SerializeField] private PlayerPegar player;

    [Header("Materiais")]
    [SerializeField] private Material rawMaterial;
    [SerializeField] private Material cookedMaterial;
    [SerializeField] private Material burnedMaterial;

    [Header("Estragar Salsicha")]
    [SerializeField] private float timeToSpoil = 15f;
    [SerializeField] private ParticleSystem spoiledParticlesPrefab;
    private float spoilTimer = 0f;
    private bool onGrill = false;
    private ParticleSystem spoiledParticleInstance;

    private MeshRenderer meshRenderer;
    private Rigidbody rb;
    public bool IsHeld { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        meshRenderer = GetComponent<MeshRenderer>();
        UpdateMaterial();
    }

    private void Update()
    {
        
        if (!onGrill && CurrentState == State.Raw)
        {
            spoilTimer += Time.deltaTime;
            if (spoilTimer >= timeToSpoil)
                Spoil();
        }

       
        if (spoiledParticleInstance != null)
            spoiledParticleInstance.transform.position = transform.position + Vector3.up * 0.05f;
    }

    public void EnterGrill()
    {
        onGrill = true;
        if (CurrentState != State.Spoiled)
            spoilTimer = 0f;
    }

    public void ExitGrill() => onGrill = false;

    private void Spoil()
    {
        if (CurrentState == State.Spoiled) return;

        CurrentState = State.Spoiled;
        UpdateMaterial();

        if (spoiledParticlesPrefab != null && spoiledParticleInstance == null)
        {
            spoiledParticleInstance = Instantiate(spoiledParticlesPrefab, transform.position + Vector3.up * 0.05f, Quaternion.identity, transform);
            spoiledParticleInstance.Play();
        }
    }

    public void Cook()
    {
        if (CurrentState == State.Raw)
        {
            CurrentState = State.Cooked;
            UpdateMaterial();
        }
    }

    public void Burn()
    {
        if (CurrentState == State.Cooked)
        {
            CurrentState = State.Burned;
            UpdateMaterial();
        }
    }

    private void UpdateMaterial()
    {
        switch (CurrentState)
        {
            case State.Raw: meshRenderer.material = rawMaterial; break;
            case State.Cooked: meshRenderer.material = cookedMaterial; break;
            case State.Burned: meshRenderer.material = burnedMaterial; break;
            case State.Spoiled: break;
        }
    }

    public void SetHeld(bool held)
    {
        IsHeld = held;
        rb.isKinematic = held;
        if (held)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    public Rigidbody GetRigidbody() => rb;

    public void Interact()
    {
        if (player != null)
            player.TryPickUp(this);
    }

    public string GetInteractionText()
    {
        return CurrentState switch
        {
            State.Raw => "Salsicha Crua",
            State.Cooked => "Salsicha Grelhada",
            State.Burned => "Salsicha Queimada",
            State.Spoiled => "Salsicha Estragada",
            _ => "Salsicha"
        };
    }

  
    public void InjectPlayer(PlayerPegar playerRef) => player = playerRef;
    public void SetSpoiledParticlePrefab(ParticleSystem prefab) => spoiledParticlesPrefab = prefab;

  
    public void ResetSpoilTimer() => spoilTimer = 0f;
}
