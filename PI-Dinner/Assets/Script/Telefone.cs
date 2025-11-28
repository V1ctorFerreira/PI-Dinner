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

    [Header("Tempo pra começar tocar")]
    [SerializeField] private float ringDelay = 5f;

    [Header("Cliente")]
    [SerializeField] private NPCInteractTMP npcScript;

    [Header("Partícula")]
    [SerializeField] ParticleSystem particle;

    private bool canInteract = true;
    private bool hasAnswered = false;
    private int dialogueCount = 0;
    private bool isRinging = false;

    // GETTERS PARA O SISTEMA DE SAVE
    public bool HasAnswered => hasAnswered;
    public int DialogueCount => dialogueCount;

    private void Start()
    {
        textDisplay.color = dialogueColor;

        if (typingAudio != null)
            typingAudio.loop = true;

        // 🔥 SE EXISTE SAVE E O TELEFONE JÁ FOI ATENDIDO
        if (SaveSystem.ExisteSave())
        {
            var data = SaveSystem.Carregar();
            if (data != null && data.telefoneAtendido)
            {
                ForceLoadState(data.telefoneAtendido, data.telefoneDialogoCount);
                return; // Impede partícula e som do telefone
            }
        }

        // 🔥 SE AINDA NÃO FOI ATENDIDO
        particle.gameObject.SetActive(true);

        if (npcScript != null)
            npcScript.enabled = false;

        StartCoroutine(AutoRingTelefone());
    }

    // 🔥 MÉTODO PARA O SISTEMA DE SAVE CARREGAR O ESTADO DO TELEFONE
    public void ForceLoadState(bool atendido, int dialogoSalvo)
    {
        hasAnswered = atendido;
        dialogueCount = dialogoSalvo;

        // Se já atendeu antes:
        if (hasAnswered)
        {
            if (ringAudio != null)
                ringAudio.Stop();

            isRinging = false;

            if (particle != null)
                particle.gameObject.SetActive(false);

            if (npcScript != null)
                npcScript.enabled = true;
        }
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
            // Se está tocando, para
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
        return hasAnswered ? "Telephone" : "Answer";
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

            if (typingAudio != null && typingAudio.isPlaying)
                typingAudio.Stop();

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

            
            SaveManager saveManager = FindObjectOfType<SaveManager>();
            if (saveManager != null)
            {
                saveManager.Salvar();
            }
            else
            {
                var data = SaveSystem.Carregar() ?? new SaveSystem.SaveData();
                data.telefoneAtendido = true;
                data.telefoneDialogoCount = dialogueCount;
                SaveSystem.Salvar(data);
            }
        }


        canInteract = true;
        player4.playerCanMove = true;
        player4.cameraCanMove = true;
    }
}
