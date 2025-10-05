using UnityEngine;

public class CarneFatiada : MonoBehaviour, IPegavel, IInteragivel
{
    public enum State { Raw, Cooked, Burned }
    public State CurrentState = State.Raw;

    [Header("Codigo Player Pegar")]
    [SerializeField] private PlayerPegar player;
    [Header("Mesh das carnes")]
    [SerializeField] private Mesh rawMesh;
    [SerializeField] private Mesh cookedMesh;
    [SerializeField] private Mesh burnedMesh;
    [SerializeField] private Material burnedMaterial;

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
        }
    }

    public void Cook()
    {
        CurrentState = State.Cooked;
        UpdateMesh();
    }

    public void Burn()
    {
        CurrentState = State.Burned;
        UpdateMesh();
    }

    public void SetHeld(bool held)
    {
        IsHeld = held;
        if (held)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        else
        {
            rb.isKinematic = false;
        }
    }

    public Rigidbody GetRigidbody() => rb;

    public void Interact()
    {
        if (player != null) player.TryPickUp(this);
    }

    public string GetInteractionText()
    {
        switch (CurrentState)
        {
            case State.Raw:
                return "Carne Crua";
            case State.Cooked:
                return "Carne Grelhada";
            case State.Burned:
                return "Carne Queimada";
            default:
                return "Carne";
        }
    }
}
