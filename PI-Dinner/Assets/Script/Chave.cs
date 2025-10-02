using TMPro;
using UnityEngine;

public class Chave : MonoBehaviour,IInteragivel
{
    [Header("Tag Player")]
    [SerializeField] private string playerTag = "Player";
 public void Interact()
    {
        if (PlayerInventario.Instance != null)
        {
            PlayerInventario.Instance.PickKey();
           
        }
        

       
        gameObject.SetActive(false);
    }

    public string GetInteractionText()
    {
        return "Chaves";
    }
}
