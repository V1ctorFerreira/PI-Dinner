using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CarneBurguer : MonoBehaviour, IPegavel
{
    public enum Estado { Crua, Assada, Queimada }
    public Estado CurrentState = Estado.Crua;

    [Header("Codigo do player pegar")]
    [SerializeField] private PlayerPegar player;

    public Mesh rawMesh;
    public Mesh cookedMesh;
    public Mesh burnedMesh;

    public Material burnedMaterial;

    public bool IsHeld = false;

    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private Material originalMaterial;
    private Rigidbody rb;

    private void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();
        rb = GetComponent<Rigidbody>();
        originalMaterial = meshRenderer.material;
        UpdateMesh();
    }

    public void Cook() => ChangeState(Estado.Assada);
    public void Burn() => ChangeState(Estado.Queimada);

    private void ChangeState(Estado newState)
    {
        CurrentState = newState;
        UpdateMesh();
    }

    private void UpdateMesh()
    {
        switch (CurrentState)
        {
            case Estado.Crua:
                meshFilter.mesh = rawMesh;
                meshRenderer.material = originalMaterial;
                break;
            case Estado.Assada:
                meshFilter.mesh = cookedMesh;
                meshRenderer.material = originalMaterial;
                break;
            case Estado.Queimada:
                meshFilter.mesh = burnedMesh;
                if (burnedMaterial != null)
                    meshRenderer.material = burnedMaterial;
                break;
        }
    }

    public void SetHeld(bool held)
    {
        IsHeld = held;

        Grelha grill = GetComponentInParent<Grelha>();
        if (grill != null)
        {
            if (held) grill.RemoveMeat(this);
            else grill.PlaceMeat(this);
        }
    }

    public Rigidbody GetRigidbody() => rb;

    public void Interact()
    {
        if (player != null)
            player.TryPickUp(this);
    }
}
