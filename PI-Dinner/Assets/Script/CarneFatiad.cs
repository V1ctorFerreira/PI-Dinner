using UnityEngine;

public class CarneFatiada : MonoBehaviour, IPegavel, IInteragivel
{
    public enum State { Raw, Cooked, Burned, Spoiled }
    public State CurrentState = State.Raw;

    [Header("Player Pegar")]
    [SerializeField] private PlayerPegar player;

    [Header("Meshes e Materiais")]
    [SerializeField] private Mesh rawMesh;
    [SerializeField] private Mesh cookedMesh;
    [SerializeField] private Mesh burnedMesh;
    [SerializeField] private Material burnedMaterial;

    [Header("Estragar Carne")]
    [SerializeField] private float timeToSpoil = 15f;
    [SerializeField] private ParticleSystem spoiledParticlesPrefab;

    private float spoilTimer = 0f;
    private bool onGrill = false;
    private ParticleSystem spoiledParticleInstance;

    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private Material originalMaterial;
    private Rigidbody rb;

    public bool IsHeld { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();
        originalMaterial = meshRenderer.material;
        UpdateMesh();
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

        if (spoiledParticlesPrefab != null && spoiledParticleInstance == null)
        {
            spoiledParticleInstance = Instantiate(
                spoiledParticlesPrefab,
                transform.position + Vector3.up * 0.05f,
                Quaternion.identity,
                transform
            );
            spoiledParticleInstance.Play();
        }
    }

    public void Cook()
    {
        if (CurrentState == State.Raw)
        {
            CurrentState = State.Cooked;
            UpdateMesh();
        }
    }

    public void Burn()
    {
        if (CurrentState == State.Cooked)
        {
            CurrentState = State.Burned;
            UpdateMesh();
        }
    }

    private void UpdateMesh()
    {
        switch (CurrentState)
        {
            case State.Raw:
                if (rawMesh != null) meshFilter.mesh = rawMesh;
                meshRenderer.material = originalMaterial;
                break;

            case State.Cooked:
                if (cookedMesh != null) meshFilter.mesh = cookedMesh;
                meshRenderer.material = originalMaterial;
                break;

            case State.Burned:
                if (burnedMesh != null) meshFilter.mesh = burnedMesh;
                if (burnedMaterial != null) meshRenderer.material = burnedMaterial;
                break;

            case State.Spoiled:
               
                break;
        }
    }



    public void ResetCarneEstado()
    {
        CurrentState = State.Raw;
        spoilTimer = 0f;
        onGrill = false;
        UpdateMesh();

        if (spoiledParticleInstance != null)
            Destroy(spoiledParticleInstance.gameObject);
    }

    public void InjectPlayer(PlayerPegar playerRef)
    {
        player = playerRef;
    }

    public void SetSpoiledParticlePrefab(ParticleSystem prefab)
    {
        spoiledParticlesPrefab = prefab;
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
            State.Raw => "Carne Crua",
            State.Cooked => "Carne Grelhada",
            State.Burned => "Carne Queimada",
            State.Spoiled => "Carne Estragada",
            _ => "Carne"
        };
    }
}
