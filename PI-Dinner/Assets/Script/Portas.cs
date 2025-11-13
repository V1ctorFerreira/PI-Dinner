using UnityEngine;

public enum TypeDoor { Normal, Freezer, FreezerRotation }
public enum SideDoor { Left, Right }

public class Porta : MonoBehaviour, IInteragivel
{
    [Header("Tipo da Porta")]
    [SerializeField] private TypeDoor type = TypeDoor.Normal;
    [SerializeField] private SideDoor side = SideDoor.Left;

    [Header("Rotação da Porta Normal")]
    [SerializeField] private float openRotation = 90f;
    [SerializeField] private float closedRotation = 0f;

    [Header("Posição da Porta Freezer")]
    [SerializeField] private Vector3 openOffsetEsquerda = new Vector3(-0.5f, 0, 0);
    [SerializeField] private Vector3 openOffsetDireita = new Vector3(0.5f, 0, 0);

    [Header("Velocidade de abertura/fechamento")]
    [SerializeField] private float speed = 2f;

    [Header("Sons")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip freezerSound;
    [SerializeField] private AudioSource audioPorta;
    [SerializeField] private AudioClip clipPortaAbrindo;
    [SerializeField] private AudioClip clipPortaFechando;

    private Vector3 closedPosition;
    private bool isOpen;

    private void Start()
    {
        closedPosition = transform.localPosition;
    }

    private void Update()
    {
        if (type == TypeDoor.Normal || type == TypeDoor.FreezerRotation)
        {
            float target = isOpen ? openRotation : closedRotation;
            if (side == SideDoor.Right) target = -target;

            Vector3 currentRotation = transform.localEulerAngles;
            currentRotation.y = Mathf.LerpAngle(currentRotation.y, target, Time.deltaTime * speed);
            transform.localEulerAngles = currentRotation;
        }
        else if (type == TypeDoor.Freezer)
        {
            Vector3 offset = (side == SideDoor.Left) ? openOffsetEsquerda : openOffsetDireita;
            Vector3 target = isOpen ? closedPosition + offset : closedPosition;
            transform.localPosition = Vector3.Lerp(transform.localPosition, target, Time.deltaTime * speed);
        }
    }

    public void Interact()
    {
        if (isOpen) Close();
        else Open();
    }

    public string GetInteractionText()
    {
        return isOpen ? "Fechar" : "Abrir";
    }
    [ContextMenu("Open door")]
    private void Open()
    {
        isOpen = true;

        if (type == TypeDoor.FreezerRotation && audioSource && freezerSound)
            audioSource.PlayOneShot(freezerSound);

        if (type == TypeDoor.Normal && audioPorta && clipPortaAbrindo)
            audioPorta.PlayOneShot(clipPortaAbrindo);
    }
    [ContextMenu("Close door")]
    private void Close()
    {
        isOpen = false;

        if (type == TypeDoor.FreezerRotation && audioSource && freezerSound)
            audioSource.PlayOneShot(freezerSound);

        if (type == TypeDoor.Normal && audioPorta && clipPortaFechando)
            audioPorta.PlayOneShot(clipPortaFechando);
    }
}
