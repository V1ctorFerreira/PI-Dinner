using UnityEngine;

public class Porta : MonoBehaviour, IInteragivel
{
    [Header("Rotaçao aberta")]
    [SerializeField] private float openRotation = 90f;
    [Header("Rotaçao fechada")]
    [SerializeField] private float closedRotation = 0f;
    [Header("Tempo de abrir")]
    [SerializeField] private float speed = 2f;

    private bool isOpen;

    private void Update()
    {
        float target = isOpen ? openRotation : closedRotation;
        Vector3 currentRotation = transform.localEulerAngles;
        currentRotation.y = Mathf.LerpAngle(currentRotation.y, target, Time.deltaTime * speed);
        transform.localEulerAngles = currentRotation;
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
