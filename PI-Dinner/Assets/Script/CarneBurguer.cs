using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class CarneBurguer : MonoBehaviour, IInteragivel
{
    public enum Estado { Crua, Assada, Queimada }
    public Estado estadoAtual = Estado.Crua;

    public Mesh meshCrua;
    public Mesh meshAssada;
    public Mesh meshQueimada;

    public Material materialQueimada;

    public bool EstaSegurada = false;

    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private Material materialOriginal;

    private void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();
        materialOriginal = meshRenderer.material;
        AtualizarMalha();
    }

    public void Assar() => MudarEstado(Estado.Assada);
    public void Queimar() => MudarEstado(Estado.Queimada);

    private void MudarEstado(Estado novoEstado)
    {
        estadoAtual = novoEstado;
        AtualizarMalha();
    }

    private void AtualizarMalha()
    {
        switch (estadoAtual)
        {
            case Estado.Crua:
                meshFilter.mesh = meshCrua;
                meshRenderer.material = materialOriginal;
                break;
            case Estado.Assada:
                meshFilter.mesh = meshAssada;
                meshRenderer.material = materialOriginal;
                break;
            case Estado.Queimada:
                meshFilter.mesh = meshQueimada;
                if (materialQueimada != null)
                    meshRenderer.material = materialQueimada;
                break;
        }
    }

    public void SetSegurada(bool segurada)
    {
        EstaSegurada = segurada;
        Grelha grelha = GetComponentInParent<Grelha>();
        if (grelha != null)
        {
            if (segurada)
                grelha.RemoverCarneDaGrelha(this);
            else
                grelha.ColocarCarne(this);
        }
    }

    public void Interagir()
    {
        FindFirstObjectByType<PlayerPegar>()?.TentarPegar(this);
    }
}
