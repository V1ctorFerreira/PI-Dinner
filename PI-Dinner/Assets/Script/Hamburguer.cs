using UnityEngine;

public class Hamburguer : MonoBehaviour, IInteragivel, IPegavel
{
    private Rigidbody rb;
    private PlayerPegar player;
    public bool IsHeld { get; private set; }

    private void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        if (!rb) rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    public void SetPlayer(PlayerPegar p)
    {
        player = p;
    }

    public void SetHeld(bool held)
    {
        IsHeld = held;
        if (rb) rb.isKinematic = held;
    }

    public Rigidbody GetRigidbody() => rb;

    public void Interact()
    {
        if (player != null)
            player.TryPickUp(this);
    }

    public string GetInteractionText() => "Hambúrguer";
}
