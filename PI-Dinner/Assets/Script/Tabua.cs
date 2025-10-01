using System.Collections.Generic;
using UnityEngine;

public class Tabua : MonoBehaviour
{
    [Header("Tábua")]
    [SerializeField] private Transform basePoint;
    [SerializeField] private float ingredientHeight = 0.005f;
    [SerializeField] private PlayerPegar player;

    [Header("Rotacoes dos Ingrediente")]
    [SerializeField] private Vector3 bottomBreadRotation;
    [SerializeField] private Vector3 topBreadRotation;
    [SerializeField] private Vector3 meatRotation;
    [SerializeField] private Vector3 cheeseRotation;
    [SerializeField] private Vector3 lettuceRotation;

    [Header("Limites do Queijo,Carne e Alface")]
    [SerializeField] private int maxLettuce = 4;
    [SerializeField] private int maxMeat = 3;
    [SerializeField] private int maxCheese = 4;

    private List<GameObject> ingredients = new List<GameObject>();
    private int lettuceCount = 0;
    private int meatCount = 0;
    private int cheeseCount = 0;

    private void OnTriggerEnter(Collider other)
    {
        Vector3 rotation = Vector3.zero;
        bool canAdd = false;

        if (other.TryGetComponent<Pao>(out var bread))
        {
            canAdd = true;
            rotation = bread.GetTipo() == Pao.BreadType.Baixo ? bottomBreadRotation : topBreadRotation;
        }
        else if (other.CompareTag("Carne"))
        {
            if (meatCount >= maxMeat) return;
            canAdd = true;
            rotation = meatRotation;
        }
        else if (other.CompareTag("Queijo"))
        {
            if (cheeseCount >= maxCheese) return; 
            canAdd = true;
            rotation = cheeseRotation;
        }
        else if (other.CompareTag("Alface"))
        {
            if (lettuceCount >= maxLettuce) return;
            canAdd = true;
            rotation = lettuceRotation;
        }

        if (!canAdd) return;

        AddIngredient(other.gameObject, rotation);

       
        if (other.CompareTag("Carne")) meatCount++;
        else if (other.CompareTag("Queijo")) cheeseCount++;
        else if (other.CompareTag("Alface")) lettuceCount++;

        if (other.TryGetComponent<Pao>(out var finalBread) && finalBread.GetTipo() == Pao.BreadType.Cima)
            CompleteHamburguer();
    }

    private void AddIngredient(GameObject ingredient, Vector3 rotation)
    {
        ingredients.Add(ingredient);
        int index = ingredients.Count - 1;
        ingredient.transform.position = basePoint.position + Vector3.up * ingredientHeight * index;
        ingredient.transform.rotation = Quaternion.Euler(rotation);

        if (ingredient.TryGetComponent<Rigidbody>(out var rb)) rb.isKinematic = true;
        if (ingredient.TryGetComponent<Collider>(out var col)) col.enabled = false;
    }

    private void CompleteHamburguer()
    {
        if (ingredients.Count == 0) return;

        GameObject hamburguer = new GameObject("HamburguerPronto");
        hamburguer.transform.position = ingredients[0].transform.position;
        hamburguer.transform.rotation = Quaternion.identity;

        foreach (var ingredient in ingredients)
            ingredient.transform.SetParent(hamburguer.transform);

        var hbScript = hamburguer.AddComponent<Hamburguer>();
        if (player != null) hbScript.SetPlayer(player);

        var sphere = hamburguer.AddComponent<SphereCollider>();
        Bounds bounds = new Bounds(ingredients[0].transform.position, Vector3.zero);
        foreach (var ing in ingredients)
            if (ing.TryGetComponent<Renderer>(out var rend))
                bounds.Encapsulate(rend.bounds);

        sphere.center = hamburguer.transform.InverseTransformPoint(bounds.center);
        sphere.radius = 0.15f;

        var rbHamburguer = hamburguer.GetComponent<Rigidbody>();
        if (!rbHamburguer) rbHamburguer = hamburguer.AddComponent<Rigidbody>();
        rbHamburguer.isKinematic = true;

        var outline = hamburguer.AddComponent<Outline>();
        outline.OutlineMode = Outline.Mode.OutlineAll;
        outline.OutlineColor = Color.white;
        outline.OutlineWidth = 10f;
        outline.enabled = false;

        ingredients.Clear();
        
        lettuceCount = 0;
        meatCount = 0;
        cheeseCount = 0;
    }
}
