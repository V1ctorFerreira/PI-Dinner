using System.Collections;
using UnityEngine;
using TMPro;

public class Telefone : MonoBehaviour, IInteragivel
{
    [Header("Player")]
    [SerializeField] private Transform player;
    [SerializeField] FirstPersonController player4;

    [Header("Diálogo Telefone")]
    [SerializeField] private TextMeshProUGUI textDisplay;
    [TextArea][SerializeField] private string[] firstDialogue;
    [TextArea][SerializeField] private string[] secondDialogue;
    [SerializeField] private float typingSpeed = 0.05f;
    [SerializeField] private Color dialogueColor = Color.green;

    [Header("Distância de interação")]
    [SerializeField] private float interactDistance = 3f;

    [Header("Sons")]
    [SerializeField] private AudioSource typingAudio;
    [SerializeField] private AudioSource ringAudio; 

    [Header("Tempo pra comecar tocar")]
    [SerializeField] private float ringDelay = 5f; 

    [Header("Cliente")]
    [SerializeField] private NPCInteractTMP npcScript;


    [Header("Particula")]
    [SerializeField] ParticleSystem particle;

    private bool canInteract = true;
    private bool hasAnswered = false;
    private int dialogueCount = 0;
    private bool isRinging = false;

    private void Start()
    {
        particle.gameObject.SetActive(true);

        textDisplay.color = dialogueColor;

        if (typingAudio != null)
            typingAudio.loop = true;

        if (npcScript != null)
            npcScript.enabled = false;

     
        StartCoroutine(AutoRingTelefone());
    }

    private IEnumerator AutoRingTelefone()
    {
        yield return new WaitForSeconds(ringDelay);

        if (ringAudio != null)
        {
            ringAudio.loop = true;  
            ringAudio.Play();
            isRinging = true;
        }
    }

    public void Interact()
    {
        if (!canInteract) return;

        if (Vector3.Distance(player.position, transform.position) <= interactDistance)
        {
            
            if (isRinging && ringAudio != null)
            {
                ringAudio.Stop();
                isRinging = false;
            }

            StartCoroutine(AnswerPhone());
           
        }
    }

    public string GetInteractionText()
    {
        return hasAnswered ? "Telephone" : "Answer ";
    }

    private IEnumerator AnswerPhone()
    {
        canInteract = false;
        player4.playerCanMove = false;
        player4.cameraCanMove = false;
        particle.gameObject.SetActive(false);

        yield return new WaitUntil(() => !Input.GetButton("Fire1"));

        string[] currentDialogue = (dialogueCount == 0) ? firstDialogue : secondDialogue;

        foreach (string line in currentDialogue)
        {
            textDisplay.text = "";
            bool skipTyping = false;

            if (typingAudio != null)
                typingAudio.Play();

           
            for (int i = 0; i < line.Length; i++)
            {
                textDisplay.text += line[i];

                float timer = 0f;
                while (timer < typingSpeed)
                {
                   
                    if (Input.GetButtonDown("Fire1"))
                    {
                        textDisplay.text = line;
                        skipTyping = true;
                        break;
                    }

                    timer += Time.deltaTime;
                    yield return null;
                }

                if (skipTyping) break;
            }

            if (typingAudio != null && typingAudio.isPlaying) typingAudio.Stop();

           
            if (skipTyping)
                yield return new WaitUntil(() => !Input.GetButton("Fire1"));

           
            yield return new WaitUntil(() => Input.GetButtonDown("Fire1"));

            
            yield return null;
        }

        textDisplay.text = "";
        dialogueCount++;

        if (!hasAnswered && npcScript != null)
        {
            npcScript.enabled = true;
            hasAnswered = true;
            Crosshair.SetNormal();
        }

        canInteract = true;
        player4.playerCanMove = true;
        player4.cameraCanMove = true;
    }


}
