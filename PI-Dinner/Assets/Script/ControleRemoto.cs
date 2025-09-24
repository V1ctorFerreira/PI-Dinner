using UnityEngine;
using UnityEngine.Video;

public class ControleRemoto : MonoBehaviour, IPegavel, IInteragivel
{
    [Header("Player pegar")]
    [SerializeField] private PlayerPegar player;

    [Header("Objeto que está o vídeo")]
    [SerializeField] private GameObject videoObject;

    private Rigidbody rb;
    public bool IsHeld { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void SetHeld(bool held)
    {
        IsHeld = held;
        rb.isKinematic = held;
    }

    private void LateUpdate()
    {
        if (IsHeld)
        {
            transform.rotation = Quaternion.Euler(-89.98f, 0f, 3.794f);

            
            if (Input.GetKeyDown(KeyCode.E) && videoObject != null)
            {
                videoObject.SetActive(!videoObject.activeSelf);
            }
        }
    }

    public Rigidbody GetRigidbody() => rb;

    public void Interact()
    {
        if (player != null)
            player.TryPickUp(this);
    }

    public string GetInteractionText()
    {
        return "Controle Remoto";
    }
}
