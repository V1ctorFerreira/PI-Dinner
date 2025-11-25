using UnityEngine;
using UnityEngine.SceneManagement;

public enum TypeDoor { Normal, FreezerRotation }
public class Porta : MonoBehaviour, IInteragivel
{
    [Header("Tipo da Porta")]
    [SerializeField] private TypeDoor type = TypeDoor.Normal;
   

    [Header("Rotação da Porta")]
    [SerializeField] private float openRotation = 90f;
    [SerializeField] private float closedRotation = 0f;

    [Header("Velocidade de abertura/fechamento")]
    [SerializeField] private float speed = 2f;

    [Header("Sons")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip freezerSound;
    [SerializeField] private AudioSource audioPorta;
    [SerializeField] private AudioClip clipPortaAbrindo;
    [SerializeField] private AudioClip clipPortaFechando;

    [Header("Susto")]
    [SerializeField] private SustoPersonagem sustoDaPorta;
    [SerializeField] private bool ativaSustoAoAbrir = false;

    private bool isOpen;
    private bool sustoAtivado = false;

    private void Update()
    {
       
        if (type == TypeDoor.Normal)
        {
            float target = isOpen ? openRotation : closedRotation;
           

            Vector3 currentRotation = transform.localEulerAngles;
            currentRotation.y = Mathf.LerpAngle(currentRotation.y, target, Time.deltaTime * speed);
            transform.localEulerAngles = currentRotation;
        }

       
        else if (type == TypeDoor.FreezerRotation)
        {
            float target = isOpen ? openRotation : closedRotation;
           

            Vector3 currentRotation = transform.localEulerAngles;
            currentRotation.z = Mathf.LerpAngle(currentRotation.z, target, Time.deltaTime * speed);
            transform.localEulerAngles = currentRotation;
        }
    }

    public void Interact()
    {
        if (isOpen) Close();
        else Open();
    }

    public string GetInteractionText()
    {
        return isOpen ? "Close" : "Open";
    }

    [ContextMenu("Open door")]
    public void Open()
    {
        isOpen = true;

        if (type == TypeDoor.FreezerRotation && audioSource && freezerSound)
            audioSource.PlayOneShot(freezerSound);

        if (type == TypeDoor.Normal && audioPorta && clipPortaAbrindo)
            audioPorta.PlayOneShot(clipPortaAbrindo);

        if (!sustoAtivado && ativaSustoAoAbrir && sustoDaPorta != null)
        {
            
            if (SustoController.Instance != null && SustoController.Instance.npcDentroDoBanheiro)
            {
                sustoAtivado = true;
                sustoDaPorta.AtivarSustoBanheiro();
            }
        }
        if (SceneManager.GetActiveScene().name == "Dia1")
        {
            if (this == SustoController.Instance.portaBanheiro)
            {
                SustoController.Instance.NotificarPortaBanheiroAberta();
            }
        }
    }

    [ContextMenu("Close door")]
    public void Close()
    {
        isOpen = false;

        if (type == TypeDoor.FreezerRotation && audioSource && freezerSound)
            audioSource.PlayOneShot(freezerSound);

        if (type == TypeDoor.Normal && audioPorta && clipPortaFechando)
            audioPorta.PlayOneShot(clipPortaFechando);
    }
}
