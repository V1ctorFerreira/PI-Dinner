using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCManager : MonoBehaviour
{
    [Header("Clientes")]
    [SerializeField] private List<GameObject> clientes = new List<GameObject>();
    [Header("Tempo pro proximo cliente andar")]
    [SerializeField] private float delayProximoCliente = 3f;
    private int clienteAtual = -1;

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
        
    }
}