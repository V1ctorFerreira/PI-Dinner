using UnityEngine;
using System.Collections;

public class Alucinacao : MonoBehaviour
{
    [Header("Ativação")]
    [SerializeField] private int requiredClients = 3;
    [SerializeField] private bool canRepeat = true;

    private bool scareExecuted = false;
    private bool activated = false;

    [Header("Personagem Susto")]
    [SerializeField] private GameObject scareCharacter;
    [SerializeField] private Animator anim;
    [SerializeField] private string triggerAnimacao = "Susto2";

    [Header("Som Susto")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip scareClip;

    [Header("Tempo Susto")]
    [SerializeField] private float scareTime = 0.5f;

    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (NPCManager.Instance.GetClientesAtendidos() < requiredClients)
            return;

        if (!activated)
        {
            activated = true;
            StartCoroutine(ExecuteScare());
        }
    }

    IEnumerator ExecuteScare()
    {
        scareExecuted = true;

        if (scareCharacter != null)
            scareCharacter.SetActive(true);

        if (anim != null)
            anim.SetTrigger(triggerAnimacao);

        if (audioSource && scareClip)
            audioSource.PlayOneShot(scareClip);

        yield return new WaitForSeconds(scareTime);

        if (scareCharacter != null)
            scareCharacter.SetActive(false);

        if (canRepeat)
        {
            activated = false;
            scareExecuted = false;
        }
    }
}
