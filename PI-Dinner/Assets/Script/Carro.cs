using UnityEngine;

public class Carro : MonoBehaviour,IInteragivel
{
    public void Interact() { }

    public string GetInteractionText()
    {
        return "Carro";
    }
}
