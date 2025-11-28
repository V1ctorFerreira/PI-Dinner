using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SaveManager : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private NPCManager npc;

    private void Start()
    {
        if (SaveSystem.ExisteSave())
            Carregar();

        StartCoroutine(AutoSave());
    }

    private IEnumerator AutoSave()
    {
        while (true)
        {
            yield return new WaitForSeconds(180f);
            Salvar();
        }
    }

    public void Salvar()
    {
        SaveSystem.SaveData data = new SaveSystem.SaveData();

        data.temSave = true;
        data.cena = SceneManager.GetActiveScene().name;

        data.playerX = player.position.x;
        data.playerY = player.position.y;
        data.playerZ = player.position.z;

        data.rotX = player.eulerAngles.x;
        data.rotY = player.eulerAngles.y;
        data.rotZ = player.eulerAngles.z;

        data.clienteAtual = npc.GetClienteAtual();
        data.clientesAtendidos = npc.GetClientesAtendidos();

       
        Telefone tel = FindObjectOfType<Telefone>();
        if (tel != null)
        {
            data.telefoneAtendido = tel.HasAnswered;
            data.telefoneDialogoCount = tel.DialogueCount;
        }
        else
        {
           
            var existing = SaveSystem.Carregar();
            if (existing != null)
            {
                data.telefoneAtendido = existing.telefoneAtendido;
                data.telefoneDialogoCount = existing.telefoneDialogoCount;
            }
        }

        SaveSystem.Salvar(data);
    }

    private void Carregar()
    {
        var data = SaveSystem.Carregar();
        if (data == null) return;

        player.position = new Vector3(data.playerX, data.playerY, data.playerZ);
        player.eulerAngles = new Vector3(data.rotX, data.rotY, data.rotZ);

        npc.SetProgresso(data.clienteAtual, data.clientesAtendidos);

        
        Telefone tel = FindObjectOfType<Telefone>();
        if (tel != null)
        {
            tel.ForceLoadState(data.telefoneAtendido, data.telefoneDialogoCount);
        }
    }
}
