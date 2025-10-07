using UnityEngine;

public class Salsicha : MonoBehaviour, IPegavel, IInteragivel
{
    public enum State { Raw, Cooked, Burned }
    public State CurrentState = State.Raw;

    [Header("Player pegar")]
    [SerializeField] private PlayerPegar player;

    [Header("Materiais da salsicha")]
    [SerializeField] private Material rawMaterial;
    [SerializeField] private Material cookedMaterial;
    [SerializeField] private Material burnedMaterial;

    private MeshRenderer meshRenderer;
    private Rigidbody rb;

    public bool IsHeld { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        meshRenderer = GetComponent<MeshRenderer>();
        UpdateMaterial();
    }

    private void UpdateMaterial()
    {
        switch (CurrentState)
        {
            case State.Raw:
                meshRenderer.material = rawMaterial;
                break;
            case State.Cooked:
                meshRenderer.material = cookedMaterial;
                break;
            case State.Burned:
                meshRenderer.material = burnedMaterial;
                break;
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
        if (player != null)
            player.TryPickUp(this);
    }

    public string GetInteractionText()
    {
        switch (CurrentState)
        {
            case State.Raw:
                return "Salsicha Crua";
            case State.Cooked:
                return "Salsicha Grelhada";
            case State.Burned:
                return "Salsicha Queimada";
            default:
                return "Salsicha";
        }
    }
}
