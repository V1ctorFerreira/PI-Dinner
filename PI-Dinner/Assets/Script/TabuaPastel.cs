using System.Collections;
using UnityEditor;
using UnityEngine;

public class TabuaPastel : MonoBehaviour
{
    [Header("Player Pegar")]
    [SerializeField] private PlayerPegar player;

    [Header("Pontos Montagem")]
    [SerializeField] private Transform basePoint;

    [Header("Massa Aberta e Fechada")]
    [SerializeField] private GameObject massaAbertaPrefab;
    [SerializeField] private GameObject massaFechadaPrefab;

    [Header("Carne Moida na Massa")]
    [SerializeField] private GameObject carnePrefab;
    [SerializeField] private Vector3 carneScale = Vector3.one;

    [Header("Rotação da Massa")]
    [SerializeField] private Vector3 massaAbertaRotation = Vector3.zero;

    private bool massaColocada = false;
    private bool carneAdicionada = false;

    private GameObject pastelPreview;
    private GameObject massaAbertaInst;
    private GameObject carneInst;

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


            Destroy(other.gameObject);


            if (pastelPreview != null)
            {
                Destroy(pastelPreview);
                pastelPreview = null;
            }


            massaAbertaInst = Instantiate(massaAbertaPrefab, basePoint.position, Quaternion.Euler(massaAbertaRotation));
            massaAbertaInst.SetActive(true);


            pastelPreview = new GameObject("PastelPreview");
            pastelPreview.transform.position = basePoint.position;
            pastelPreview.transform.rotation = basePoint.rotation;

            massaAbertaInst.transform.SetParent(pastelPreview.transform);
            massaAbertaInst.transform.localPosition = Vector3.zero;
            massaAbertaInst.transform.localRotation = Quaternion.Euler(massaAbertaRotation);
            DesativarFisica(massaAbertaInst);

            return;
        }

        if (massaColocada && !carneAdicionada && other.CompareTag("CarneMoida"))
        {
            carneAdicionada = true;

            Destroy(other.gameObject);


            carneInst = Instantiate(carnePrefab, basePoint.position, Quaternion.identity);
            carneInst.SetActive(true);
            carneInst.transform.localScale = carneScale;
            carneInst.transform.SetParent(pastelPreview.transform);
            carneInst.transform.localPosition = Vector3.zero;
            carneInst.transform.localRotation = Quaternion.identity;
            DesativarFisica(carneInst);

            return;
        }
    }

    private void DesativarFisica(GameObject obj)
    {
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


        GameObject massaFechadaInst = Instantiate(massaFechadaPrefab, basePoint.position, basePoint.rotation);
        massaFechadaInst.SetActive(true);

        StartCoroutine(FinalizarPastel(massaFechadaInst));
    }

    private IEnumerator FinalizarPastel(GameObject massaFechadaInst)
    {
        yield return new WaitForSeconds(0.25f);

        if (!massaFechadaInst.TryGetComponent<Pastel>(out var script))
            massaFechadaInst.AddComponent<Pastel>();


        if (pastelPreview != null)
        {
            Destroy(pastelPreview);
            pastelPreview = null;
        }

        massaAbertaInst = null;
        carneInst = null;
        massaColocada = false;
        carneAdicionada = false;
    }
}
