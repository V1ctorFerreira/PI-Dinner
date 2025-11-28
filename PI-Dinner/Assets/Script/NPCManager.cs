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
    private bool chamando = false;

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
        if (chamando || clienteAtual >= clientes.Count - 1)
            return;

        StartCoroutine(ChamarComDelay());
    }

    private IEnumerator ChamarComDelay()
    {
        chamando = true;
        yield return new WaitForSeconds(delayProximoCliente);

        clienteAtual++;
        if (clienteAtual < clientes.Count)
        {
            if (clientes[clienteAtual] != null)
                clientes[clienteAtual].SetActive(true);
        }
        else
        {
            GameManager.Instance.CheckClientsFinished();
        }

        chamando = false;
    }

    public void ClienteAtendido(GameObject cliente)
    {
        clientesAtendidos++;

<<<<<<< HEAD
<<<<<<< HEAD
       
        cliente.SetActive(false);

       
        int index = clientes.IndexOf(cliente);
        if (index >= 0)
            clientes[index] = null;

        FindObjectOfType<SaveManager>().Salvar();

        
=======
=======
        FindObjectOfType<SaveManager>().Salvar();

>>>>>>> parent of 1337c2c (save acabado)
        if (clientesAtendidos == 2)
        {
          
        }

<<<<<<< HEAD
>>>>>>> parent of c1c16d1 (quase acabando o save)
=======
>>>>>>> parent of 1337c2c (save acabado)
        if (clienteAtual + 1 < clientes.Count)
        {
            ChamarProximoCliente();
        }
        else
        {
            NotificarQueClientesTerminaram();
        }
    }

    public int GetClientesAtendidos()
    {
        return clientesAtendidos;
    }

    public bool AllClientsServed()
    {
        return clientesAtendidos >= clientes.Count;
    }
    private void NotificarQueClientesTerminaram()
    {
      
        if (GameManager.Instance != null)
        {
            GameManager.Instance.CheckClientsFinished();
            return;
        }

       
        if (GameManager3.Instance != null)
        {
            GameManager3.Instance.CheckClientsFinished();
            return;
        }
<<<<<<< HEAD
    }
<<<<<<< HEAD
=======
>>>>>>> parent of 1337c2c (save acabado)

       
    }
    public int GetClienteAtual()
    {
        return clienteAtual;
    }

    public void SetProgresso(int atual, int atendidos)
    {
        clienteAtual = atual;
        clientesAtendidos = atendidos;

        for (int i = 0; i <= clienteAtual && i < clientes.Count; i++)
            clientes[i].SetActive(true);
    }
<<<<<<< HEAD
=======
>>>>>>> parent of c1c16d1 (quase acabando o save)
=======

>>>>>>> parent of 1337c2c (save acabado)
}
