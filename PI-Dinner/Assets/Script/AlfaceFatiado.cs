using UnityEngine;

public class AlfaceFatiado : MonoBehaviour, IPegavel, IInteragivel
{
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
        return "Slice Lettuce";
    }
}
