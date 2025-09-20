using UnityEngine;

public class Portas : MonoBehaviour, IPorta, IInteragivel
{
    [SerializeField] private float portaAberta = 90f;
    [SerializeField] private float portaFechada = 0f;
    [SerializeField] private float velocidade = 2f;

    private bool aberta;

    private void Update()
    {
        float alvo = aberta ? portaAberta : portaFechada;
        Vector3 rotacaoAtual = transform.localEulerAngles;
        rotacaoAtual.y = Mathf.LerpAngle(rotacaoAtual.y, alvo, Time.deltaTime * velocidade);
        transform.localEulerAngles = rotacaoAtual;
    }

    public void Interagir()
    {
        if (aberta) Close();
        else Open();
    }

    public void Open() => aberta = true;
    public void Close() => aberta = false;
}
