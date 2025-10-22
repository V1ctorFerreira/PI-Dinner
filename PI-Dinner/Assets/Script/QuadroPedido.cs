using UnityEngine;
using TMPro;

public class QuadroPedido : MonoBehaviour
{
    [Header("Text Pedidos")]
    [SerializeField] private TextMeshPro textoComida;
    [SerializeField] private TextMeshPro textoIngredientes;
    [SerializeField] private TextMeshPro textoBebida;

    public void AtualizarPedido(string comida, string[] ingredientes, string bebida)
    {
        textoComida.text = comida;

        textoIngredientes.text = "\n";
        foreach (string item in ingredientes)
        {
            textoIngredientes.text += "- " + item + "\n";
        }

        textoBebida.text = "\n" + bebida;
    }
}
