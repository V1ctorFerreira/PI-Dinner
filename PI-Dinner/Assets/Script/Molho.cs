using UnityEditor;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class Molho : MonoBehaviour,IInteragivel,IPegavel
{
    public enum SauceType { Ketchup, Mostarda }

    [Header("Molho")]
    [SerializeField] private SauceType type;
    [Header("Codigo player pegar")]
    [SerializeField] private PlayerPegar player;
    [Header("Particula")]
    [SerializeField] private ParticleSystem particle;
    [Header("Botao pra usar")]
    [SerializeField] private KeyCode useKey = KeyCode.E;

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
            transform.rotation = Quaternion.Euler(-90f, 0f, -174.753f);
    }

    private void Update()
    {
        if (IsHeld && Input.GetKeyDown(useKey))
            ReleaseSauce();
    }

    private void ReleaseSauce()
    {
        if (particle != null)
            Instantiate(particle, particle.transform.position, particle.transform.rotation).Play();

        IsHeld = false;
        rb.isKinematic = false;
        rb.AddForce(transform.forward * 2f, ForceMode.Impulse);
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
            case SauceType.Ketchup: return "Ketchup";
            case SauceType.Mostarda: return "Mostarda";
            default: return "Sauce";
        }
    }
}