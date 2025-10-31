using UnityEngine;

public class Pao : MonoBehaviour, IPegavel, IInteragivel
{
    public enum BreadType { Hamburguer, HotDog }

    [Header("Qual é o Pão")]
    [SerializeField] private BreadType breadType;

    [Header("Player pegar")]
    [SerializeField] private PlayerPegar player;

    private Rigidbody rb;
    public bool IsHeld { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();
    }

    public void SetHeld(bool held)
    {
        IsHeld = held;
        rb.isKinematic = held;
    }

    private void LateUpdate()
    {
        if (!IsHeld) return;

        switch (breadType)
        {
            case BreadType.Hamburguer:
               
                transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                break;

            case BreadType.HotDog:
                
                transform.rotation = Quaternion.Euler(-89.98f, 0f, 0f);
                break;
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
        return breadType switch
        {
            BreadType.Hamburguer => "Pão Hambúrguer",
            BreadType.HotDog => "Pão Cachorro-Quente",
            _ => "Pão"
        };
    }

    public BreadType GetTipo() => breadType;
}
