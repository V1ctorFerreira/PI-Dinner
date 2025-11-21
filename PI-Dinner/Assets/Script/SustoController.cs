using UnityEngine;

public class SustoController : MonoBehaviour
{
    public static SustoController Instance;

    private enum SustoState
    {
        IndoParaPorta,
        AbrindoPorta,
        AtravessandoPorta,
        FechandoPorta,
        IndoParaPontoIntermediario,
        IndoParaBanheiro,
        DentroBanheiro,
        SaindoBanheiro,
        SaindoParaPontoIntermediario,
        SaindoParaPortaDepois,
        AbrindoPortaSaida,
        SaindoRestaurante,
        Fim
    }

    private SustoState estadoAtual;

    [Header("Caminho e Porta")]
    [SerializeField] private Transform portaPos;
    [SerializeField] private Transform portaDepoisPos;
    [SerializeField] private Porta portaRestaurante;

    [Header("Ponto Antes da porta Banheiro")]
    [SerializeField] private Transform pontoIntermediario;

    [Header("Banheiro")]
    [SerializeField] private Transform banheiroPos;
    [SerializeField] public Porta portaBanheiro;

    [Header("Saída")]
    [SerializeField] private Transform saidaPos;

    [Header("Velocidade e Animator")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private Animator anim;

    [Header("Fala Player se nao abrir a porta")]
    [SerializeField] private PlayerFalaSusto playerAutoTalk;
    [SerializeField] private float tempoParaPlayerFalar = 6f;
    private bool playerFalou = false;
    private bool portaBanheiroAberta = false;
    private float timerFala = 0f;

    private bool podeSair = false;
    private bool podeComecar = false;
    public bool npcDentroDoBanheiro = false;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        estadoAtual = SustoState.Fim;
    }

    void Update()
    {
        if (npcDentroDoBanheiro && !playerFalou && !portaBanheiroAberta)
        {
            timerFala -= Time.deltaTime;

            if (timerFala <= 0f)
            {
                playerFalou = true;
                playerAutoTalk.StartAutoDialogue();
            }
        }

        if (!podeComecar)
            return;

        switch (estadoAtual)
        {
            case SustoState.IndoParaPorta:
                CaminharPara(portaPos);
                if (Chegou(portaPos)) estadoAtual = SustoState.AbrindoPorta;
                break;

            case SustoState.AbrindoPorta:
                portaRestaurante.Open();
                estadoAtual = SustoState.AtravessandoPorta;
                break;

            case SustoState.AtravessandoPorta:
                CaminharPara(portaDepoisPos);
                if (Chegou(portaDepoisPos)) estadoAtual = SustoState.FechandoPorta;
                break;

            case SustoState.FechandoPorta:
                portaRestaurante.Close();
                estadoAtual = SustoState.IndoParaPontoIntermediario;
                break;

            case SustoState.IndoParaPontoIntermediario:
                CaminharPara(pontoIntermediario);
                if (Chegou(pontoIntermediario)) estadoAtual = SustoState.IndoParaBanheiro;
                break;

            case SustoState.IndoParaBanheiro:
                CaminharPara(banheiroPos);
                if (Chegou(banheiroPos))
                {
                    transform.rotation = Quaternion.Euler(0, -87.167f, 0);
                    npcDentroDoBanheiro = true;

                    timerFala = tempoParaPlayerFalar;
                    playerFalou = false;
                    portaBanheiroAberta = false;

                    estadoAtual = SustoState.DentroBanheiro;
                }
                break;

            case SustoState.DentroBanheiro:
                anim.SetBool("isWalking", false);
                if (podeSair) estadoAtual = SustoState.SaindoBanheiro;
                break;

            case SustoState.SaindoBanheiro:
                anim.SetBool("isWalking", true);
                CaminharPara(pontoIntermediario);
                if (Chegou(pontoIntermediario))
                    estadoAtual = SustoState.SaindoParaPortaDepois;
                break;

            case SustoState.SaindoParaPortaDepois:
                CaminharPara(portaDepoisPos);
                if (Chegou(portaDepoisPos))
                    estadoAtual = SustoState.AbrindoPortaSaida;
                break;

            case SustoState.AbrindoPortaSaida:
                portaRestaurante.Open();
                estadoAtual = SustoState.SaindoRestaurante;
                break;

            case SustoState.SaindoRestaurante:
                CaminharPara(saidaPos);
                if (Chegou(saidaPos))
                {
                    portaRestaurante.Close();
                    estadoAtual = SustoState.Fim;
                    Destroy(gameObject, 1f);
                }
                break;
        }
    }

    void CaminharPara(Transform alvo)
    {
        anim.SetBool("isWalking", true);

        Vector3 dir = (alvo.position - transform.position).normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;

        Vector3 lookDir = new Vector3(dir.x, 0, dir.z);
        if (lookDir != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(lookDir),
                10f * Time.deltaTime
            );
        }
    }

    bool Chegou(Transform alvo)
    {
        return Vector3.Distance(transform.position, alvo.position) < 0.8f;
    }

    public void LiberarSaida()
    {
        podeSair = true;
    }

    public void LiberarInicio()
    {
        podeComecar = true;
        estadoAtual = SustoState.IndoParaPorta;
    }
    public void NotificarPortaBanheiroAberta()
    {
        portaBanheiroAberta = true;
    }
}
