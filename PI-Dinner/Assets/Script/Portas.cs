using UnityEngine;

public enum TypeDoor { Normal, Freezer, FreezerRotation }
public enum SideDoor { Left, Rigth }

public class Porta : MonoBehaviour, IInteragivel
{
    [Header("Tipo da Porta")]
    [SerializeField] private TypeDoor type = TypeDoor.Normal;
    [SerializeField] private SideDoor side = SideDoor.Left;
    [Header("Rotacaoo da Porta Normal")]
    [SerializeField] private float openRotation = 90f;
    [SerializeField] private float closedRotation = 0f;
    [Header("Posicao da Porta Freezer")]
    [SerializeField] private Vector3 openOffsetEsquerda = new Vector3(-0.5f, 0, 0);
    [SerializeField] private Vector3 openOffsetDireita = new Vector3(0.5f, 0, 0);
    private Vector3 closedPosition;
    [Header("Tempo de abrir")]
    [SerializeField] private float speed = 2f;
    [Header("Balanco da porta trancada")]
    [SerializeField] private float shakeAngle = 15f;
    [SerializeField] private float shakeSpeed = 8f;
    [Header("Som FreezerRotation")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip freezerSound;
    [Header("Som Porta Normal")]
    [SerializeField] AudioSource audioPorta;
    [SerializeField] AudioClip clipPorta;
    [Header("Som Freezer")]
    [SerializeField] AudioSource audioFreezer;
    [SerializeField] AudioClip clipFreezer;


    [SerializeField] private bool requireKeyToLock = true;

    private bool isOpen;
    private bool isLocked = true;
    private bool tryingToOpen = false;

    private void Start()
    {
        closedPosition = transform.localPosition;
    }

    private void Update()
    {
        if (type == TypeDoor.Normal || type == TypeDoor.FreezerRotation)
        {
            float target = isOpen ? openRotation : closedRotation;
            if (side == SideDoor.Rigth) target = -target;

            Vector3 currentRotation = transform.localEulerAngles;
            currentRotation.y = Mathf.LerpAngle(currentRotation.y, target, Time.deltaTime * speed);
            transform.localEulerAngles = currentRotation;

            if (isLocked && tryingToOpen)
            {
                ShakeDoor();
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                if (!requireKeyToLock || (PlayerInventario.Instance != null && PlayerInventario.Instance.HasKey))
                {
                    ToggleLock();
                }
            }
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
        if (type == TypeDoor.Normal)
        {
            if (isLocked)
            {
                tryingToOpen = true;
                Invoke(nameof(StopShake), 0.5f);
            }
            else
            {
                if (isOpen) Close();
                else Open();
            }
        }
        else
        {
            if (isOpen) Close();
            else Open();
        }
    }

    private void StopShake()
    {
        tryingToOpen = false;
    }

    private void ShakeDoor()
    {
        float angle = Mathf.Sin(Time.time * shakeSpeed) * shakeAngle;
        Vector3 currentRotation = transform.localEulerAngles;
        currentRotation.y = Mathf.LerpAngle(currentRotation.y, closedRotation + angle, Time.deltaTime * speed * 2);
        transform.localEulerAngles = currentRotation;
    }

    public string GetInteractionText()
    {
        if (type == TypeDoor.Normal && isLocked) return "Trancada";
        return isOpen ? "Fechar" : "Abrir";
    }

    private void Open()
    {
        isOpen = true;

        
        if (type == TypeDoor.FreezerRotation && audioSource != null && freezerSound != null)
            audioSource.PlayOneShot(freezerSound);

        if (type == TypeDoor.Normal && audioPorta != null && clipPorta != null)
           audioPorta.PlayOneShot(clipPorta);

        if(type == TypeDoor.Freezer && audioFreezer != null && clipFreezer != null)
            audioFreezer.PlayOneShot(clipFreezer);

    }
    private void Close()
    {
        isOpen = false;

        
        if (type == TypeDoor.FreezerRotation && audioSource != null && freezerSound != null)
            audioSource.PlayOneShot(freezerSound);

        if (type == TypeDoor.Normal && audioPorta == null && clipPorta != null)
            audioPorta.PlayOneShot(clipPorta);

        if (type == TypeDoor.Freezer && audioFreezer == null && clipFreezer != null)
            audioFreezer.PlayOneShot(clipFreezer);
          
    }

    private void ToggleLock()
    {
        if (type != TypeDoor.Normal) return;

        if (!isLocked && isOpen)
        {
            Close();
        }

        isLocked = !isLocked;
    }
}
