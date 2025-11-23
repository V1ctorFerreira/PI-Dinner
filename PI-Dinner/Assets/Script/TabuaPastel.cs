using System.Collections;
using UnityEngine;

public class TabuaPastel : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private PlayerPegar player;

    [Header("Pontos de Montagem")]
    [SerializeField] private Transform basePoint;

    [Header("Objetos de Massa")]
    [SerializeField] private GameObject massaAbertaObjeto;
    [SerializeField] private GameObject massaFechadaObjeto;

    [Header("Carne Já na Massa")]
    [SerializeField] private GameObject carneNaMassaObjeto;

    [Header("Rotação da Massa")]
    [SerializeField] private Vector3 massaAbertaRotation = Vector3.zero;

    private bool massaColocada = false;
    private bool carneAdicionada = false;

    private GameObject pastelPreview;

    private void Start()
    {
        massaFechadaObjeto.SetActive(false);
        carneNaMassaObjeto.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
            FecharPastel();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (player == null) return;

       
        if (player.IsHoldingItem())
        {
            IPegavel held = other.GetComponent<IPegavel>();
            if (held != null)
                player.ForceDropItem();
        }

        
        if (!massaColocada && other.CompareTag("Massa"))
        {
            massaColocada = true;
            SetupPastelPreview(massaAbertaObjeto, massaAbertaRotation);
            return;
        }

        
        if (massaColocada && !carneAdicionada && other.CompareTag("CarneMoida"))
        {
            carneAdicionada = true;
            Destroy(other.gameObject);
            SetupPastelPreview(carneNaMassaObjeto);
            return;
        }
    }

    private void SetupPastelPreview(GameObject obj, Vector3? customRotation = null)
    {
        if (pastelPreview == null)
        {
            pastelPreview = new GameObject("PastelPreview");
            pastelPreview.transform.position = basePoint.position;
            pastelPreview.transform.rotation = basePoint.rotation;
        }

        obj.SetActive(true);
        obj.transform.SetParent(pastelPreview.transform);
        obj.transform.localPosition = Vector3.zero;

        
        obj.transform.localRotation = customRotation.HasValue ? Quaternion.Euler(customRotation.Value) : Quaternion.identity;

       
        if (obj.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        if (obj.TryGetComponent<Collider>(out var col))
        {
            col.enabled = false;
        }
    }

    public void FecharPastel()
    {
        if (!massaColocada || !carneAdicionada)
            return;

        
        massaAbertaObjeto.SetActive(false);
        carneNaMassaObjeto.SetActive(false);

       
        massaFechadaObjeto.transform.position = basePoint.position;
        massaFechadaObjeto.transform.rotation = basePoint.rotation;
        massaFechadaObjeto.SetActive(true);

        StartCoroutine(FinalizarPastel());
    }

    private IEnumerator FinalizarPastel()
    {
        yield return new WaitForSeconds(0.4f);

        if (!massaFechadaObjeto.TryGetComponent<Pastel>(out var script))
            massaFechadaObjeto.AddComponent<Pastel>();

       
        if (pastelPreview != null)
        {
            Destroy(pastelPreview);
            pastelPreview = null;
        }

        massaColocada = false;
        carneAdicionada = false;
    }
}
