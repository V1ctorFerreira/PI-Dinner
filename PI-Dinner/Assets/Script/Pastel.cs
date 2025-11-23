using UnityEngine;

public class Pastel : MonoBehaviour, IPegavel, IInteragivel
{
    private Rigidbody rb;
    public PlayerPegar player;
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

    public string GetInteractionText() => "Pastel Cru";
}

