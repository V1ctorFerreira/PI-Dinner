using UnityEngine;

public class Caixa : MonoBehaviour, IInteragivel
{
    [Header("Qual o item da caixa")]
    [SerializeField] private GameObject item;

    [Header("Player")]
    [SerializeField] private PlayerPegar player;

    public void Interact()
    {
        if (player == null || item == null)
            return;

        GameObject newItem = Instantiate(item);

        if (newItem.TryGetComponent<IPegavel>(out IPegavel pegavel))
        {
            player.TryPickUp(pegavel);
        }
    }

    public string GetInteractionText()
    {
        if (item == null)
            return "Nada para pegar";

        return  item.name;
    }
}
