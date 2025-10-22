using UnityEngine;
using TMPro;

public class QuadroPedido : MonoBehaviour
{
    [Header("Textos dos Pedidos")]
    [SerializeField] private TextMeshPro textoComida;
    [SerializeField] private TextMeshPro textoIngredientes;
    [SerializeField] private TextMeshPro textoBebida;

    [Header("Icones de X")]
    [SerializeField] private GameObject xComida;
    [SerializeField] private GameObject xBebida;

    public void AtualizarPedido(string comida, string[] ingredientes, string bebida)
    {
        textoComida.text = comida;

        textoIngredientes.text = "\n";
        foreach (string item in ingredientes)
        {
            textoIngredientes.text += "- " + item + "\n";
        }

        textoBebida.text = "\n" + bebida;

       
        if (xComida != null) xComida.SetActive(false);
        if (xBebida != null) xBebida.SetActive(false);
    }

    public void MarcarComidaEntregue()
    {
        if (xComida != null)
            xComida.SetActive(true);
    }

    public void MarcarBebidaEntregue()
    {
        if (xBebida != null)
            xBebida.SetActive(true);
    }
    public void LimparQuadro()
    {
        if (xComida != null) xComida.SetActive(false);
        if (xBebida != null) xBebida.SetActive(false);

        if (textoComida != null) textoComida.text = "";
        if (textoIngredientes != null) textoIngredientes.text = "";
        if (textoBebida != null) textoBebida.text = "";

       
    }
}
