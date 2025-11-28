using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tabua : MonoBehaviour
{
    [Header("Tabua")]
    [SerializeField] private Transform basePoint;
    [SerializeField] private float ingredientHeight = 0.025f;
    [SerializeField] private PlayerPegar player;

    [Header("Rotações dos Ingredientes")]
    [SerializeField] private Vector3 paoHamburguerRotation;
    [SerializeField] private Vector3 carneRotation;
    [SerializeField] private Vector3 queijoRotation;
    [SerializeField] private Vector3 alfaceRotation;
    [SerializeField] private Vector3 paoHotDogRotation;
    [SerializeField] private Vector3 salsichaRotation;

    [Header("Limites de Ingredientes")]
    [SerializeField] private int maxLettuce = 4;
    [SerializeField] private int maxMeat = 3;
    [SerializeField] private int maxCheese = 4;

    private List<GameObject> ingredients = new List<GameObject>();
    private int lettuceCount = 0;
    private int meatCount = 0;
    private int cheeseCount = 0;
    private bool buildingHotDog = false;
    private GameObject hamburguerPreview;
    private Transform topBread;
    private Transform bottomBread;
    private Vector3 topBreadClosedPos;
    private Vector3 topBreadOpenPos;
    private bool isBreadOpen = false;

    private void OnTriggerEnter(Collider other)
    {
        if (ingredients.Contains(other.gameObject)) return;

     
        if (player != null && player.IsHoldingItem())
        {
            IPegavel held = other.GetComponent<IPegavel>();
            if (held != null)
            {
                
                player.ForceDropItem();
            }
        }

        if (ingredients.Contains(other.gameObject)) return;

        Vector3 rotation = Vector3.zero;
        bool canAdd = false;

        if (other.TryGetComponent<Pao>(out var bread))
        {
            if (ingredients.Exists(i => i.CompareTag("Bread"))) return;
            if (bread.GetTipo() == Pao.BreadType.HotDog)
            {
                canAdd = true;
                rotation = paoHotDogRotation;
                buildingHotDog = true;
            }
            else if (bread.GetTipo() == Pao.BreadType.Hamburguer)
            {
                canAdd = true;
                rotation = paoHamburguerRotation;
                SetupHamburguerBread(bread);
            }
        }
        else
        {
            if (!ingredients.Exists(i => i.CompareTag("Bread"))) return;
            if (other.CompareTag("Meat") && meatCount < maxMeat)
            {
                canAdd = true;
                rotation = carneRotation;
            }
            else if (other.CompareTag("Cheese") && cheeseCount < maxCheese)
            {
                canAdd = true;
                rotation = queijoRotation;
            }
            else if (other.CompareTag("Lettuce") && lettuceCount < maxLettuce)
            {
                canAdd = true;
                rotation = alfaceRotation;
            }
            else if (other.CompareTag("Sausage"))
            {
                canAdd = true;
                rotation = salsichaRotation;
            }
        }

        if (!canAdd) return;

        AddIngredient(other.gameObject, rotation);

        if (other.CompareTag("Meat")) meatCount++;
        else if (other.CompareTag("Cheese")) cheeseCount++;
        else if (other.CompareTag("Lettuce")) lettuceCount++;

        if (buildingHotDog && ingredients.Exists(i => i.CompareTag("Bread")) && ingredients.Exists(i => i.CompareTag("Sausage")))
            CompleteHotDog();
        else if (!buildingHotDog)
            TryCompleteHamburguer();
    }

    private void AddIngredient(GameObject ingredient, Vector3 rotation)
    {
        if (hamburguerPreview == null)
        {
            hamburguerPreview = new GameObject("burger assembly");
            hamburguerPreview.transform.position = basePoint.position;
        }

        ingredients.Add(ingredient);

        if (ingredient.TryGetComponent<Collider>(out var col)) col.enabled = false;
        if (ingredient.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        int index = ingredients.Count - 1;
        ingredient.transform.SetParent(hamburguerPreview.transform);
        ingredient.transform.localPosition = Vector3.up * ingredientHeight * index;
        ingredient.transform.localRotation = Quaternion.Euler(rotation);
    }

    private void SetupHamburguerBread(Pao bread)
    {
        topBread = bread.transform.Find("Topo");
        bottomBread = bread.transform.Find("Base");

        if (topBread == null || bottomBread == null) return;

        topBreadClosedPos = topBread.localPosition;
        topBreadOpenPos = topBreadClosedPos + new Vector3(3f, -0.32f, 0f);

        StartCoroutine(MoveBreadTop(topBreadClosedPos, topBreadOpenPos, 0.5f));
        isBreadOpen = true;

        var click = topBread.gameObject.AddComponent<PaoTopoClick>();
        click.Setup(this);
    }

    public void FecharHamburguer()
    {
       
        bool temIngrediente = ingredients.Exists(i => !i.CompareTag("Bread"));
        if (!temIngrediente)
        {
           
            return;
        }

        if (topBread == null || !isBreadOpen) return;

        StartCoroutine(MoveBreadTop(topBread.localPosition, topBreadClosedPos, 0.5f));
        isBreadOpen = false;

        StartCoroutine(FinishAfterDelay(0.6f));
    }

    private IEnumerator MoveBreadTop(Vector3 from, Vector3 to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            if (topBread != null)
                topBread.localPosition = Vector3.Lerp(from, to, t / duration);
            yield return null;
        }
        if (topBread != null)
            topBread.localPosition = to;
    }

    private void TryCompleteHamburguer()
    {
        bool temPao = ingredients.Exists(i => i.GetComponent<Pao>() != null && i.GetComponent<Pao>().GetTipo() == Pao.BreadType.Hamburguer);
        bool temIngrediente = ingredients.Exists(i => !i.CompareTag("Bread"));

        if (temPao && temIngrediente && !isBreadOpen)
            StartCoroutine(FinishAfterDelay(0.5f));
    }

    private IEnumerator FinishAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        CompleteHamburguer();
    }

    private void CompleteHamburguer()
    {
        ingredients.RemoveAll(i => i == null);
        if (ingredients.Count == 0) return;

        GameObject hamburguer = new GameObject("Ready burger");
        hamburguer.layer = LayerMask.NameToLayer("HeldItem");
        hamburguer.transform.position = basePoint.position;
        hamburguer.transform.rotation = Quaternion.identity;

        foreach (var ingredient in ingredients)
        {
            ingredient.transform.SetParent(hamburguer.transform, true);
            if (ingredient.TryGetComponent<Collider>(out var col)) col.enabled = false;
            if (ingredient.TryGetComponent<Rigidbody>(out var rb)) Destroy(rb);
        }

        var hbScript = hamburguer.AddComponent<Hamburguer>();
        if (player != null) hbScript.SetPlayer(player);

        var sphere = hamburguer.AddComponent<SphereCollider>();
        Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
        bool firstBoundsSet = false;
        foreach (var ing in ingredients)
        {
            if (ing != null && ing.TryGetComponent<Renderer>(out var rend))
            {
                if (!firstBoundsSet)
                {
                    bounds = new Bounds(rend.bounds.center, rend.bounds.size);
                    firstBoundsSet = true;
                }
                else bounds.Encapsulate(rend.bounds);
            }
        }
        sphere.center = hamburguer.transform.InverseTransformPoint(bounds.center);
        sphere.radius = Mathf.Max(bounds.extents.x, bounds.extents.y, bounds.extents.z);

        Rigidbody rbHamburguer = hamburguer.GetComponent<Rigidbody>();
        if (rbHamburguer == null)
        {
            rbHamburguer = hamburguer.AddComponent<Rigidbody>();
            rbHamburguer.isKinematic = true;
            rbHamburguer.useGravity = false;
        }

        var outline = hamburguer.AddComponent<Outline>();
        outline.OutlineMode = Outline.Mode.OutlineAll;
        outline.OutlineColor = Color.white;
        outline.OutlineWidth = 10f;
        outline.enabled = false;

        Destroy(hamburguerPreview);
        hamburguerPreview = null;
        ingredients.Clear();
        lettuceCount = 0;
        meatCount = 0;
        cheeseCount = 0;
        buildingHotDog = false;
        topBread = null;
    }

    private void CompleteHotDog()
    {
        ingredients.RemoveAll(i => i == null);
        if (ingredients.Count == 0) return;

        GameObject hotdog = new GameObject("Ready hotDog");
        hotdog.layer = LayerMask.NameToLayer("HeldItem");
        hotdog.transform.position = ingredients[0].transform.position;
        hotdog.transform.rotation = Quaternion.identity;

        foreach (var ingredient in ingredients)
        {
            ingredient.transform.SetParent(hotdog.transform, true);
            if (ingredient.TryGetComponent<Rigidbody>(out var rb)) Destroy(rb);
            if (ingredient.TryGetComponent<Collider>(out var col)) col.enabled = false;
        }

        var hdScript = hotdog.AddComponent<CachorroQuente>();
        if (player != null) hdScript.SetPlayer(player);

        var box = hotdog.GetComponent<BoxCollider>();
        if (box == null)
        {
            box = hotdog.AddComponent<BoxCollider>();
            box.size = new Vector3(0.09f, 0.15f, 0.19f);
        }

        Rigidbody rbHotDog = hotdog.GetComponent<Rigidbody>();
        if (rbHotDog == null)
        {
            rbHotDog = hotdog.AddComponent<Rigidbody>();
            rbHotDog.isKinematic = false;
        }

        var outline = hotdog.GetComponent<Outline>();
        if (outline == null)
        {
            outline = hotdog.AddComponent<Outline>();
            outline.OutlineMode = Outline.Mode.OutlineAll;
            outline.OutlineColor = Color.white;
            outline.OutlineWidth = 10f;
            outline.enabled = false;
        }

        ingredients.Clear();
        buildingHotDog = false;
        Destroy(hamburguerPreview);
        hamburguerPreview = null;
    }
}
