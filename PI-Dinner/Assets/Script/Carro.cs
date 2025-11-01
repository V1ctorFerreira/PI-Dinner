using UnityEngine;
using UnityEngine.SceneManagement;

public class Carro : MonoBehaviour,IInteragivel
{
    private bool podeEntrar = false;

    public void Interact()
    {
        if (podeEntrar)
        {
            SceneManager.LoadScene("Dia2");
        }
    }

    public string GetInteractionText()
    {
        return podeEntrar ? "Entrar" : "Carro";
    }

    public void EnableCarInteraction()
    {
        podeEntrar = true;
        Crosshair.SetNormal(); 
    }
}