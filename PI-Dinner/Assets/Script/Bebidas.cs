using UnityEngine;

public class Bebidas : MonoBehaviour, IPegavel, IInteragivel
{
    public enum TypeDrink { Refrigerante, Agua, Cerveja }

    [Header("Bebida")]
    [SerializeField] private TypeDrink type;

    [Header("Código player pegar")]
    [SerializeField] private PlayerPegar player;

    [Header("Partícula vidro quebrado")]
    [SerializeField] private ParticleSystem brokenGlass;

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

    private void OnCollisionEnter(Collision collision)
    {
       
        if (type == TypeDrink.Cerveja && !IsHeld)
        {
            
            if (collision.gameObject.CompareTag("Chao"))
            {
                Quebrar();
            }
        }
    }

    private void Quebrar()
    {
        
        if (brokenGlass != null)
        {
            ParticleSystem ps = Instantiate(brokenGlass, transform.position, Quaternion.identity);

            
            Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
        }

      
        Destroy(gameObject);
    }
}
