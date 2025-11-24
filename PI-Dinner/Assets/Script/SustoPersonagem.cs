using System.Collections;
using UnityEngine;
using TMPro;

public class SustoPersonagem : MonoBehaviour
{
    [Header("Jumpscare")]
    [SerializeField] GameObject characterJumpscare;
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip jumpscareClip;
    [SerializeField] private Animator animJumpscare;

    [Header("Diálogo")]
    [SerializeField] private TextMeshProUGUI textDisplay;
    [TextArea][SerializeField] private string[] scareDialogue;
    [SerializeField] private float typingSpeed = 0.05f;
    [SerializeField] private AudioSource typingAudio;
    [SerializeField] private GameObject falaUI;

    [Header("Player")]
    [SerializeField] private FirstPersonController player;
    [SerializeField] private GameObject crosshair;

    

    private void Start()
    {
       
        textDisplay.text = "";
        if (typingAudio != null) typingAudio.loop = true;
    }

    public void AtivarSustoBanheiro()
    {
       

        animJumpscare.SetTrigger("Jumpscare");
        StartCoroutine(ManeqScareCO());
    }

    IEnumerator ManeqScareCO()
    {
        yield return new WaitForSeconds(0.36f);
        characterJumpscare.SetActive(true);
        source.PlayOneShot(jumpscareClip);
        yield return new WaitForSeconds(0.36f);
        StartCoroutine(DialogueRoutine(scareDialogue));
    }

    IEnumerator DialogueRoutine(string[] lines)
    {
        player.playerCanMove = false;
        player.cameraCanMove = false;
        crosshair.SetActive(false);
        falaUI.SetActive(false);

        foreach (string line in lines)
        {
            textDisplay.text = "";
            bool skipTyping = false;

            if (typingAudio != null && typingAudio.clip != null)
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
        falaUI.SetActive(true);

        player.playerCanMove = true;
        player.cameraCanMove = true;
        crosshair.SetActive(true);

        SustoController.Instance?.LiberarSaida();
    }
}
