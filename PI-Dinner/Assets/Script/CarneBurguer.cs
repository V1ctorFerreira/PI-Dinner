using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CarneBurguer : MonoBehaviour, IInteragivel
{
    public enum Estado { Crua, Assada, Queimada }
    public Estado CurrentState = Estado.Crua;

    public Mesh rawMesh;
    public Mesh cookedMesh;
    public Mesh burnedMesh;

    public Material burnedMaterial;

    public bool IsHeld = false;

    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private Material originalMaterial;

    private void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();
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

    public void Interact()
    {
        FindFirstObjectByType<PlayerPegar>()?.TryPickUp(this);
    }
}
