using UnityEngine;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Player")]
    [SerializeField] FirstPersonController player;
    [Header("Codigo do NPCManager")]
    [SerializeField] private NPCManager npcManager;
    [Header("Codigo do Carro")]
    [SerializeField] private Carro carro;
   [Header("Fala do Player)")]
    [SerializeField] private TextMeshProUGUI playerDialogueText;
    [SerializeField][TextArea] private string finalMessage = "Terminei todos os pedidos.";
    [SerializeField] private float typingSpeed = 0.05f;
    [SerializeField] private AudioSource typingAudio;
    [Header("Tempo para o Player falar")]
    [SerializeField] private float delayBeforePlayerSpeaks = 3f;

    private bool allClientsDone = false;

    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        if (GameSettings.DificuldadeDificil)
        {
            RenderSettings.fogDensity *= 2.62f; 
        }
    }

    public void CheckClientsFinished()
    {
        if (npcManager.AllClientsServed() && !allClientsDone)
        {
            allClientsDone = true;
            StartCoroutine(FinalSequence());
        }
    }

    private IEnumerator FinalSequence()
    {
       
        yield return new WaitForSeconds(delayBeforePlayerSpeaks);

        if (playerDialogueText != null)
        {
            playerDialogueText.gameObject.SetActive(true);
            player.playerCanMove = false;
            yield return StartCoroutine(TypePlayerDialogue(finalMessage));
            playerDialogueText.gameObject.SetActive(false);
            player.playerCanMove = true;
        }

        carro.EnableCarInteraction();
    }

    private IEnumerator TypePlayerDialogue(string message)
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

}
