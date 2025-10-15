using System.Collections;
using UnityEngine;
using TMPro;

public class Telefone : MonoBehaviour, IInteragivel
{
    [Header("Player")]
    [SerializeField] private Transform player;

    [Header("Diálogo Telefone")]
    [SerializeField] private TextMeshProUGUI textDisplay;
    [TextArea][SerializeField] private string[] firstDialogue;
    [TextArea][SerializeField] private string[] secondDialogue;
    [SerializeField] private float typingSpeed = 0.05f;
    [SerializeField] private Color dialogueColor = Color.green;

    [Header("Distância de interação")]
    [SerializeField] private float interactDistance = 3f;

    [Header("Som de digitação")]
    [SerializeField] private AudioSource typingAudio;

    [Header("Cliente")]
    [SerializeField] private NPCInteractTMP npcScript;

    private bool canInteract = true;
    private bool hasAnswered = false;
    private int dialogueCount = 0;

    private void Start()
    {
        textDisplay.color = dialogueColor;

        if (typingAudio != null)
            typingAudio.loop = true;

        if (npcScript != null)
            npcScript.enabled = false;
    }

    public void Interact()
    {
        if (!canInteract) return;

        if (Vector3.Distance(player.position, transform.position) <= interactDistance)
        {
            StartCoroutine(AtenderTelefone());
        }
    }

    public string GetInteractionText()
    {
      
        if (hasAnswered)
            return "Telefone";
        else
            return "Atender";
    }

    private IEnumerator AtenderTelefone()
    {
        canInteract = false;

        string[] currentDialogue = (dialogueCount == 0) ? firstDialogue : secondDialogue;

        foreach (string line in currentDialogue)
        {
            textDisplay.text = "";

            if (typingAudio != null)
                typingAudio.Play();

            foreach (char c in line)
            {
                textDisplay.text += c;
                yield return new WaitForSeconds(typingSpeed);
            }

            if (typingAudio != null)
                typingAudio.Stop();

            yield return new WaitUntil(() => Input.GetButtonDown("Fire1"));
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
    }
}
