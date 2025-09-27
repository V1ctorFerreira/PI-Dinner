using UnityEngine;
public enum TypeDoor { Normal, Freezer }
public enum SideDoor { Left, Rigth}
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

    private Vector3 closedPosition;

    [Header("Tempo de abrir")]
    [SerializeField] private float speed = 2f;

    private bool isOpen;

    private void Start()
    {
        closedPosition = transform.localPosition;
    }

    private void Update()
    {
        if (type == TypeDoor.Normal)
        {
            float target = isOpen ? openRotation : closedRotation;

           
            if (side == SideDoor.Rigth)
                target = -target;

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

    private void Open() => isOpen = true;
    private void Close() => isOpen = false;
}
