using UnityEngine;

public class SalsichaPacote : MonoBehaviour, IPegavel, IInteragivel
{
    [Header("Player pegar")]
    [SerializeField] private PlayerPegar player;

    [Header("Salsicha crua")]
    [SerializeField] private GameObject sausagePrefab;

    [Header("Particula  Estragar")]
    [SerializeField] private ParticleSystem spoiledParticlesPrefab;

    [Header("Quantidade de salsichas que vai sair ao cortar")]
    [SerializeField] private int sliceCount = 3;

    [Header("Força para dar um pulinho ao cortar")]
    [SerializeField] private float initialForce = 1f;

    [Header("Rotação ao segurar")]
    [SerializeField] private Vector3 heldRotation = new Vector3(-0.2f, 0f, 0f);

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
            transform.rotation = Quaternion.Euler(heldRotation);
    }

    public Rigidbody GetRigidbody() => rb;

    public void Interact()
    {
        if (player != null)
            player.TryPickUp(this);
    }

    public string GetInteractionText() => "Salsicha Embalada";

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<Faca>(out Faca knife))
        {

            if (knife.thrownByPlayer)
            {
                CutSausage(collision.contacts[0].point, collision.contacts[0].normal);
            }
        }
    }

    private void CutSausage(Vector3 impactPoint, Vector3 impactNormal)
    {
        gameObject.SetActive(false);

        for (int i = 0; i < sliceCount; i++)
        {
            Vector3 spawnPos = impactPoint + Random.insideUnitSphere * 0.05f;
            Quaternion spawnRot = Random.rotation;

            GameObject slice = Instantiate(sausagePrefab, spawnPos, spawnRot);

           
            if (slice.TryGetComponent<Salsicha>(out Salsicha sausage))
            {
                sausage.InjectPlayer(player);
                sausage.SetSpoiledParticlePrefab(spoiledParticlesPrefab);
                sausage.ResetSpoilTimer();
            }

            if (slice.TryGetComponent<Rigidbody>(out Rigidbody sliceRb))
            {
                sliceRb.AddForce(
                    impactNormal * initialForce + Random.insideUnitSphere * (initialForce * 0.3f),
                    ForceMode.Impulse
                );
            }
        }

        Destroy(gameObject, 0.1f);
    }
}
