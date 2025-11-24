using UnityEngine;

public class SacoLixo : MonoBehaviour, IPegavel, IInteragivel
{
    [Header("Player pegar")]
    [SerializeField] private PlayerPegar player;

    private Rigidbody rb;
    public bool IsHeld { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (!rb) rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    public void SetHeld(bool held)
    {
        IsHeld = held;
        rb.isKinematic = held;

       
    }

    public Rigidbody GetRigidbody() => rb;

    public void Interact()
    {
        if (player != null)
            player.TryPickUp(this);
    }

    public string GetInteractionText() => "trash bag";

    private void OnCollisionEnter(Collision collision)
    {
       
        if (collision.gameObject.CompareTag("Trash can"))
        {
          
            if (IsHeld && player != null)
                player.TryPickUp(this);

            Destroy(gameObject);
        }
    }
}
