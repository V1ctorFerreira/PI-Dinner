using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCManager : MonoBehaviour
{
    [Header("Clientes")]
    [SerializeField] private List<GameObject> clientes = new List<GameObject>();
    [Header("Tempo pro próximo cliente andar")]
    [SerializeField] private float delayProximoCliente = 3f;
    private int clienteAtual = -1;
    private int clientesAtendidos = 0;

    public static NPCManager Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ChamarProximoCliente();
    }

    public void ChamarProximoCliente()
    {
        StartCoroutine(ChamarComDelay());
    }

    private IEnumerator ChamarComDelay()
    {
        yield return new WaitForSeconds(delayProximoCliente);

        clienteAtual++;
        if (clienteAtual < clientes.Count)
        {
            clientes[clienteAtual].SetActive(true);
        }
        else
        {
           
            GameManager.Instance.CheckClientsFinished();
        }
    }

  
    public void ClienteAtendido(GameObject cliente)
    {
        if (clientes.Contains(cliente))
        {
            clientes.Remove(cliente);

            clientesAtendidos++;

            if (clientes.Count == 0)
            {
               
                GameManager.Instance.CheckClientsFinished();
            }
        }
    }
    public int GetClientesAtendidos()
    {
        return clientesAtendidos;
    }


    public bool AllClientsServed()
    {
        return clientes.Count == 0;
    }
}