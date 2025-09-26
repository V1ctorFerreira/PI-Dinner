using UnityEngine;

public class Pao : MonoBehaviour, IPegavel, IInteragivel
{
    public enum BreadType { Cima, Baixo }

    [Header("Qual é o Pão")]
    [SerializeField] private BreadType breadType;

    [Header("Player pegar")]
    [SerializeField] private PlayerPegar player;

    private Rigidbody rb;
    public bool IsHeld { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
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
            if (breadType == BreadType.Cima)
            {
               
                transform.rotation = Quaternion.Euler(90f, 0f, 180f);
            }
            else if (breadType == BreadType.Baixo)
            {
               
                transform.rotation = Quaternion.Euler(-91.018f, 0.01899719f, 179.981f);
            }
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
        return breadType == BreadType.Cima ? "Pão Cima" : "Pão Baixo";
    }
    public BreadType GetTipo() => breadType;
}
