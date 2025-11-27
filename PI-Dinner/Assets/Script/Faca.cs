using UnityEngine;
using System.Collections;
[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Faca : MonoBehaviour, IPegavel, IInteragivel
{
    [Header("Impacto rotacao e distancia")]
    [SerializeField] private Vector3 impactRotationOffset = Vector3.zero;
    [SerializeField] private float impactDistanceOffset = 0.1f;
    [Header("Player")]
    [SerializeField] private PlayerPegar player;
    [Header("Som lancamento")]
    [SerializeField] private AudioClip throwSound;

    private AudioSource audioSource;
    private Rigidbody rb;
    private Collider col;

    public bool IsHeld { get; private set; }
    private bool wasThrown = false;
    public bool stuck = false;

  
    public bool thrownByPlayer { get; private set; } = false;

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

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    private void LateUpdate()
    {
        if (!IsHeld && !stuck && !wasThrown)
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
            stuck = false;
            wasThrown = false;
            thrownByPlayer = false; 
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

    public string GetInteractionText() => "Knife";

    public void MarkThrown()
    {
        StartCoroutine(SetThrownNextFrame());
        if (throwSound != null)
            audioSource.PlayOneShot(throwSound);
    }

    private IEnumerator SetThrownNextFrame()
    {
        yield return null; 
        wasThrown = true;
        thrownByPlayer = true;
        rb.constraints = RigidbodyConstraints.None;
    }
    private void OnCollisionEnter(Collision collision)
    {
       

        if (!IsHeld && wasThrown && !stuck)
        {
            if (collision.gameObject == player.gameObject) return;

            if (collision.gameObject.TryGetComponent<CarneBurguer>(out _) ||
                collision.gameObject.TryGetComponent<Alface>(out _) ||
                collision.gameObject.TryGetComponent<Queijo>(out _) ||
                collision.gameObject.TryGetComponent<SalsichaPacote>(out _))
            {
                wasThrown = false;
                stuck = true;
             thrownByPlayer = true;
                ContactPoint contact = collision.contacts[0];
                Vector3 impactPoint = contact.point;
                Vector3 impactNormal = contact.normal;
                rb.isKinematic = true;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                transform.position = impactPoint + impactNormal * impactDistanceOffset;
                transform.rotation = Quaternion.LookRotation(-impactNormal) * Quaternion.Euler(impactRotationOffset);
                rb.constraints = RigidbodyConstraints.FreezeAll;


                return;
            }

            stuck = true;
            wasThrown = false;
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            Vector3 point = collision.contacts[0].point;
            Vector3 normal = collision.contacts[0].normal;
            transform.position = point + normal * impactDistanceOffset;
            transform.rotation = Quaternion.LookRotation(-normal) * Quaternion.Euler(impactRotationOffset);
            transform.SetParent(collision.transform, true);

            thrownByPlayer = false;
        }
    }
    public void ResetKnifeState()
    {
        stuck = false;
        wasThrown = false;
        thrownByPlayer = false;

        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.None;

        transform.SetParent(null);
    }

}
