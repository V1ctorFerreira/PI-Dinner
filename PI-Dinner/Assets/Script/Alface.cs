using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Alface : MonoBehaviour, IPegavel
{
    public bool IsHeld = false;
    private Rigidbody rb;

    [Header("Codigo do player pegar")]
    [SerializeField] private PlayerPegar player; 

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void SetHeld(bool held)
    {
        IsHeld = held;
    }

    public Rigidbody GetRigidbody() => rb;

    public void Interact()
    {
        if (player != null)
            player.TryPickUp(this);
    }
}
