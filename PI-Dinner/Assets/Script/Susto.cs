using UnityEngine;

public class Susto : MonoBehaviour
{
    [Header("Numero de Clientes para ativar")]
    [SerializeField] private int requiredClients = 3;
    [Header("Personagem do Susto")]
    [SerializeField] private GameObject scareNPC;
    [Header("Animacao")]
    [SerializeField] private Animator scareAnimator;
    [SerializeField] private string scareAnimationTrigger = "Susto"; 
    [Header("Som Susto")]
    [SerializeField] private AudioSource scareSound;
    [Header("Duracao Susto")]
    [SerializeField] private float disableAfterSeconds = 5f; 

    private bool scareActivated = false;

    private void Start()
    {
        if (scareNPC != null)
            scareNPC.SetActive(false); 
    }

    private void OnTriggerEnter(Collider other)
    {
        if (scareActivated) return;

        if (other.CompareTag("Player") && NPCManager.Instance != null)
        {
            int clientesAtendidos = NPCManager.Instance.GetClientesAtendidos();

            if (clientesAtendidos >= requiredClients)
            {
                scareActivated = true;
                StartCoroutine(AtivarSusto());
            }
        }
    }

    private System.Collections.IEnumerator AtivarSusto()
    {
        if (scareNPC != null)
        {
            scareNPC.SetActive(true);

            if (scareAnimator != null)
                scareAnimator.SetTrigger(scareAnimationTrigger);

            if (scareSound != null)
                scareSound.Play();
        }

        yield return new WaitForSeconds(disableAfterSeconds);

        if (scareNPC != null)
            scareNPC.SetActive(false);
    }
}
