using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private static string savePath = Application.persistentDataPath + "/save.json";

   
    public static bool continuarCarregado = false;

    [System.Serializable]
    public class SaveData
    {
        public bool temSave;
        public string cena;

        public float playerX;
        public float playerY;
        public float playerZ;

        public float rotX;
        public float rotY;
        public float rotZ;

        public int clienteAtual;
        public int clientesAtendidos;

        public bool telefoneAtendido;
        public int telefoneDialogoCount;
    }

    public static void Salvar(SaveData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
    }

    public static SaveData Carregar()
    {
        if (!File.Exists(savePath)) return null;

        string json = File.ReadAllText(savePath);
        return JsonUtility.FromJson<SaveData>(json);
    }

    public static bool ExisteSave()
    {
        return File.Exists(savePath);
    }

    public static void Deletar()
    {
        if (File.Exists(savePath))
            File.Delete(savePath);
    }
}
