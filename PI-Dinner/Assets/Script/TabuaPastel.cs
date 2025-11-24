using System.Collections;
using UnityEngine;

public class TabuaPastel : MonoBehaviour
{
    [Header("Player Pegar")]
    [SerializeField] private PlayerPegar player;

    [Header("Pontos Montagem")]
    [SerializeField] private Transform basePoint;

    [Header("Massa Aberta e Fechada")]
    [SerializeField] private GameObject openDoughPrefab;
    [SerializeField] private GameObject closedDoughPrefab;

    [Header("Carne Moida na Massa")]
    [SerializeField] private GameObject meatPrefab;
    [SerializeField] private Vector3 meatScale = Vector3.one;

    [Header("Rotação da Massa")]
    [SerializeField] private Vector3 openDoughRotation = Vector3.zero;

    private bool doughPlaced = false;
    private bool meatAdded = false;

    private GameObject pastelPreview;
    private GameObject openDoughInst;
    private GameObject meatInst;

    private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
            ClosePastel();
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

        if (!doughPlaced && other.CompareTag("Pastry dough"))
        {
            doughPlaced = true;
            Destroy(other.gameObject);

            if (pastelPreview != null)
                Destroy(pastelPreview);

            pastelPreview = new GameObject("PastelPreview");
            pastelPreview.transform.position = basePoint.position;
            pastelPreview.transform.rotation = basePoint.rotation;

            openDoughInst = Instantiate(openDoughPrefab, basePoint.position, Quaternion.Euler(openDoughRotation));
            openDoughInst.transform.SetParent(pastelPreview.transform);
            openDoughInst.transform.localPosition = Vector3.zero;
            openDoughInst.transform.localRotation = Quaternion.Euler(openDoughRotation);
            DisablePhysics(openDoughInst);

            return;
        }

        if (doughPlaced && !meatAdded && other.CompareTag("Minced meat"))
        {
            meatAdded = true;
            Destroy(other.gameObject);

            meatInst = Instantiate(meatPrefab, basePoint.position, Quaternion.identity);
            meatInst.transform.SetParent(pastelPreview.transform);

            Vector3 offset = new Vector3(0, 0.05f, 0);
            meatInst.transform.localPosition = offset;

            meatInst.transform.localRotation = Quaternion.identity;
            meatInst.transform.localScale = meatScale;

            meatInst.SetActive(true);

            DisablePhysics(meatInst);

            return;
        }
    }

    private void DisablePhysics(GameObject obj)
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

    public void ClosePastel()
    {
        if (!doughPlaced || !meatAdded)
            return;

        GameObject closedDoughInst = Instantiate(closedDoughPrefab, basePoint.position, basePoint.rotation);
        closedDoughInst.SetActive(true);

        doughPlaced = false;
        meatAdded = false;
        openDoughInst = null;
        meatInst = null;

        if (pastelPreview != null)
        {
            Destroy(pastelPreview);
            pastelPreview = null;
        }

        StartCoroutine(FinalizePastel(closedDoughInst));
    }

    private IEnumerator FinalizePastel(GameObject closedDoughInst)
    {
        yield return new WaitForSeconds(0.25f);

        if (!closedDoughInst.TryGetComponent<Pastel>(out var script))
            closedDoughInst.AddComponent<Pastel>();
    }
}
