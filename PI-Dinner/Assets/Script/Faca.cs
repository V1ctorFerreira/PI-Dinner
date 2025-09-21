using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Faca : MonoBehaviour, IPegavel
{
    public bool IsHeld = false;
    private Rigidbody rb;
    private Collider col;

    private bool foiLancada = false;
    private bool cravada = false;

    [SerializeField] private PlayerPegar player;

    [Header("Impacto rotaçao que fica e distancia")]
    [SerializeField] private Vector3 offsetRotacaoImpacto = Vector3.zero;
    [SerializeField] private float offsetDistanciaImpacto = 0.1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();

        if (player != null)
        {
            Collider playerCol = player.GetComponent<Collider>();
            if (playerCol != null)
                Physics.IgnoreCollision(col, playerCol);
        }

        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    private void LateUpdate()
    {
        if (!IsHeld && !cravada && !foiLancada)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(Vector3.down),
                Time.deltaTime * 5f
            );
        }
    }

    public void SetHeld(bool held)
    {
        IsHeld = held;

        if (held)
        {
            cravada = false;
            foiLancada = false;
            transform.SetParent(null);

            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }
        else
        {
            rb.isKinematic = false;
            rb.constraints = RigidbodyConstraints.None;
        }
    }

    public Rigidbody GetRigidbody() => rb;

    public void Interact()
    {
        if (player != null)
            player.TryPickUp(this);
    }

    public void MarcarLancada()
    {
        foiLancada = true;
        rb.constraints = RigidbodyConstraints.None; 
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!IsHeld && foiLancada && !cravada)
        {
            if (collision.gameObject == player.gameObject) return;

            cravada = true;
            foiLancada = false;

            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            Vector3 pontoImpacto = collision.contacts[0].point;
            Vector3 normalImpacto = collision.contacts[0].normal;

            transform.position = pontoImpacto + normalImpacto * offsetDistanciaImpacto;

            Quaternion rotacaoImpacto = Quaternion.LookRotation(-normalImpacto);
            transform.rotation = rotacaoImpacto * Quaternion.Euler(offsetRotacaoImpacto);

            transform.SetParent(collision.transform, true);
        }
    }
}
