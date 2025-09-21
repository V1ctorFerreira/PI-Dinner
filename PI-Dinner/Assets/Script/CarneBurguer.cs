using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CarneBurguer : MonoBehaviour, IPegavel, IInteragivel
{
    public enum State { Raw, Cooked, Burned }
    public State CurrentState = State.Raw;

    [Header("Codigo do player pegar")]
    [SerializeField] private PlayerPegar player;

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
        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();
        rb = GetComponent<Rigidbody>();
        originalMaterial = meshRenderer.material;
        UpdateMesh();
    }

    public void Cook() => ChangeState(State.Cooked);
    public void Burn() => ChangeState(State.Burned);

    private void ChangeState(State newState)
    {
        CurrentState = newState;
        UpdateMesh();
    }

    private void UpdateMesh()
    {
        switch (CurrentState)
        {
            case State.Raw:
                meshFilter.mesh = rawMesh;
                meshRenderer.material = originalMaterial;
                break;
            case State.Cooked:
                meshFilter.mesh = cookedMesh;
                meshRenderer.material = originalMaterial;
                break;
            case State.Burned:
                meshFilter.mesh = burnedMesh;
                if (burnedMaterial != null)
                    meshRenderer.material = burnedMaterial;
                break;
        }
    }

    public void SetHeld(bool held) => IsHeld = held;
    public Rigidbody GetRigidbody() => rb;

    public void Interact()
    {
        if (player != null)
            player.TryPickUp(this);
    }

    public string GetInteractionText()
    {
        return "Carne";
    }
}
