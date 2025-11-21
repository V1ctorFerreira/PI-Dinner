using TMPro;
using System.Collections;
using UnityEngine;

public class PlayerFalaSusto : MonoBehaviour
{
    [Header("UI ")]
    [SerializeField] private TextMeshProUGUI textDisplay;
    [SerializeField] private GameObject falaUI;
    [SerializeField] private AudioSource typingAudio;

    [Header("Player")]
    [SerializeField] private FirstPersonController player;
    [SerializeField] private GameObject crosshair;

    [Header("Fala e tempo da escrita")]
    [TextArea] public string[] lines;
    public float typingSpeed = 0.05f;

    public void StartAutoDialogue()
    {
        StopAllCoroutines();
        StartCoroutine(DialogueRoutine(lines));
    }

    IEnumerator DialogueRoutine(string[] lines)
    {
        player.playerCanMove = false;
        player.cameraCanMove = false;
        crosshair.SetActive(false);

        falaUI.SetActive(true);
        textDisplay.text = "";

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
                        skipTyping = true;
                        textDisplay.text = line;
                        break;
                    }

                    timer += Time.deltaTime;
                    yield return null;
                }

                if (skipTyping)
                    break;
            }

            if (typingAudio != null && typingAudio.isPlaying)
                typingAudio.Stop();

            if (skipTyping)
                yield return new WaitUntil(() => !Input.GetButton("Fire1"));

            yield return new WaitUntil(() => Input.GetButtonDown("Fire1"));
        }

        textDisplay.text = "";
        falaUI.SetActive(false);

        player.playerCanMove = true;
        player.cameraCanMove = true;
        crosshair.SetActive(true);
    }
}
