using UnityEngine;

public class Bebidas : MonoBehaviour,IPegavel,IInteragivel
{
    public enum TypeDrink { Refrigerante, Agua, Cerveja }

    [Header("Bebida")]
    [SerializeField] private TypeDrink type;
    [Header("Codigo player pegar")]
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

        if (held)
        {
            rb.isKinematic = true;
        }
        else
        {
            rb.isKinematic = false;
        }
    }

    private void LateUpdate()
    {
        if (IsHeld)
        {
            transform.rotation = Quaternion.Euler(-89.98f, 0f, 0f);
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
        switch (type)
        {
            case TypeDrink.Refrigerante: return "Refrigerante";
            case TypeDrink.Agua: return "Água";
            case TypeDrink.Cerveja: return "Cerveja";
            default: return "Bebida";
        }
    }
}
