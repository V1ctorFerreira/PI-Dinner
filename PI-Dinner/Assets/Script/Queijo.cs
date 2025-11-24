using UnityEngine;
using UnityEngine.Events;

public class Queijo : MonoBehaviour, IInteragivel, IPegavel
{
   
    [Header("Player pegar")]
    [SerializeField] private PlayerPegar player;

    [Header("Prefab Queijo fatia e quantos vai ter")]
    [SerializeField] private GameObject slicePrefab;
    [SerializeField] private int sliceCount = 3;

    [Header("Força")]
    [SerializeField] private float initialForce = 1f;

    private Rigidbody rb;
    public bool IsHeld { get; private set; }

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
    private void LateUpdate()
    {
        if (IsHeld)
        {

            transform.rotation = Quaternion.Euler(-89.98f, 0f, 0f);
        }
    }

    public string GetInteractionText()
    {
        return "Packaged cheese";
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<Faca>(out Faca knife))
        {

            if (knife.thrownByPlayer)
            {
                CutLettuce(collision.contacts[0].point, collision.contacts[0].normal);
            }
        }
    }

    private void CutLettuce(Vector3 impactPoint, Vector3 impactNormal)
    {
        gameObject.SetActive(false);

        for (int i = 0; i < sliceCount; i++)
        {
            GameObject slice = Instantiate(slicePrefab, impactPoint, Quaternion.identity);

            slice.transform.position += Random.insideUnitSphere * 0.05f;
            slice.transform.rotation = Random.rotation;

            if (slice.TryGetComponent<Rigidbody>(out Rigidbody sliceRb))
            {
                sliceRb.AddForce(impactNormal * initialForce, ForceMode.Impulse);
            }
        }

        Destroy(gameObject);
    }
}

