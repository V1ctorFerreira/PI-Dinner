using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager3 : MonoBehaviour
{
    public static GameManager3 Instance { get; private set; }

    [Header("Player")]
    [SerializeField] private FirstPersonController player;

    [Header("NPC Manager")]
    [SerializeField] private NPCManager npcManager;

    [Header("Som ao terminar os clientes")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somFinalClientes;

    [Header("Fala do Player")]
    [SerializeField] private TextMeshProUGUI playerDialogueText;
    [SerializeField]
    [TextArea] private string mensagemFinalDia3 = "";

    [Header("Fala Som")]
    [SerializeField] private float typingSpeed = 0.05f;
    [SerializeField] private AudioSource typingAudio;

    [Header("Boitata")]
    [SerializeField] private GameObject boitata;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private AudioClip somMonstro;

    [Header("Trocar Cena")]
    [SerializeField] private float tempoAteMenu = 5f;

    [Header("Delay Som final")]
    [SerializeField] private float delaySomFinal = 2f;

    [Header("Porta Boitata")]
    public Porta portaQueAtiva;

    private bool allClientsDone = false;
    private bool monstroAtivado = false;

    private void Awake()
    {
        Instance = this;
    }

    public void CheckClientsFinished()
    {
        if (npcManager.AllClientsServed() && !allClientsDone)
        {
            allClientsDone = true;
            StartCoroutine(FinalSequenceDia3());
        }
    }

    private IEnumerator FinalSequenceDia3()
    {
        
        yield return new WaitForSeconds(delaySomFinal);

        
        if (somFinalClientes != null)
            audioSource.PlayOneShot(somFinalClientes);

        yield return new WaitForSeconds(2f);

     
        playerDialogueText.gameObject.SetActive(true);
        player.playerCanMove = false;

        yield return StartCoroutine(TypeSentence(mensagemFinalDia3));

        playerDialogueText.gameObject.SetActive(false);
        player.playerCanMove = true;
    }

    private IEnumerator TypeSentence(string message)
    {
        playerDialogueText.text = "";
        bool skipTyping = false;

        if (typingAudio != null && typingAudio.clip != null)
            typingAudio.Play();

        for (int i = 0; i < message.Length; i++)
        {
            playerDialogueText.text += message[i];

            float timer = 0f;
            while (timer < typingSpeed)
            {
                if (Input.GetButtonDown("Fire1"))
                {
                    playerDialogueText.text = message;
                    skipTyping = true;
                    break;
                }

                timer += Time.deltaTime;
                yield return null;
            }

            if (skipTyping) break;
        }

        if (typingAudio != null && typingAudio.isPlaying)
            typingAudio.Stop();

       
        yield return new WaitUntil(() => !Input.GetButton("Fire1"));

        
        yield return new WaitUntil(() => Input.GetButtonDown("Fire1"));
    }


    public void AtivarMonstro()
    {
        if (monstroAtivado) return;
        monstroAtivado = true;


        boitata.SetActive(true);

        
        if (somMonstro != null)
            audioSource.PlayOneShot(somMonstro);

       
        StartCoroutine(TrocarParaMenu());
    }
    public bool AllClientsDone()
    {
        return allClientsDone;
    }

    private IEnumerator TrocarParaMenu()
    {
        yield return new WaitForSeconds(tempoAteMenu);

        SceneManager.LoadScene("Menu");
    }
}
