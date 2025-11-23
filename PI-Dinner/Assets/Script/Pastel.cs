using UnityEngine;



public class Pastel : MonoBehaviour, IPegavel, IInteragivel
{
    public enum State { Raw, Fried, Burned }

    public State CurrentState { get; private set; } = State.Raw;

    [Header("Player Pegar")]
    [SerializeField] PlayerPegar player;

    [Header("Materiais Pastel")]
    [SerializeField] private Material pastelCruMaterial;
    [SerializeField] private Material pastelFritoMaterial;
    [SerializeField] private Material pastelQueimadoMaterial;

    private Renderer rend;
    private Rigidbody rb;
    
    public bool IsHeld { get; private set; }

    private bool isInsideFryer = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (!rb) rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;

        rend = GetComponentInChildren<Renderer>();
        if (rend == null)
          

        ApplyCorrectMaterial();
    }

    
    public void Fry()
    {
        if (CurrentState != State.Raw) return;

        CurrentState = State.Fried;
        ApplyCorrectMaterial();
    }

    public void Burn()
    {
        if (CurrentState != State.Fried) return;

        CurrentState = State.Burned;
        ApplyCorrectMaterial();
    }

    private void ApplyCorrectMaterial()
    {
        if (rend == null) return;

        switch (CurrentState)
        {
            case State.Raw:
                rend.material = pastelCruMaterial;
                break;

            case State.Fried:
                rend.material = pastelFritoMaterial;
                break;

            case State.Burned:
                rend.material = pastelQueimadoMaterial;
                break;
        }
    }

  
    public void EnterFryer()
    {
        isInsideFryer = true;
    }

    public void ExitFryer()
    {
        isInsideFryer = false;
    }

  
    public void SetPlayer(PlayerPegar p)
    {
        player = p;
    }

    public void SetHeld(bool held)
    {
        IsHeld = held;
        rb.isKinematic = held;
    }

    private void LateUpdate()
    {
        if (IsHeld)
        {
            transform.rotation = Quaternion.Euler(-88.183f, 0f, 0f);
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
        if (CurrentState == State.Raw)
            return "Pastel Cru";
        if (CurrentState == State.Fried)
            return "Pastel Frito";
        if (CurrentState == State.Burned)
            return "Pastel Queimado";

        return "Pastel";
    }
}
