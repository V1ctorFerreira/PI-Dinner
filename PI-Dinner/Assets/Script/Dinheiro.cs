using UnityEngine;

public class Dinheiro : MonoBehaviour, IInteragivel
{
    [Header("Tag Player")]
    [SerializeField] private string playerTag = "Player";

    public void Interact()
    {
        if (PlayerInventario.Instance != null)
        {
            PlayerInventario.Instance.PickMoney();
        }

        if (NPCManager.Instance != null)
        {
           NPCManager.Instance.ChamarProximoCliente();
        }

        gameObject.SetActive(false);
    }

    public string GetInteractionText()
    {
        return "Dinheiro";
    }
}
