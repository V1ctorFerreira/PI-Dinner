using UnityEngine;

public class Radio : MonoBehaviour,IInteragivel
{
    public void Interact() { }

    public string GetInteractionText()
    {
        return "Rádio";
    }
}
