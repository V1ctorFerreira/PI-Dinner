using UnityEngine;

public class PaoTopoClick : MonoBehaviour
{
    private Tabua tabua;
    private Camera playerCamera;
    [SerializeField] private float interacaoDistancia = 2f;

    public void Setup(Tabua t)
    {
        tabua = t;
        playerCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            if (PodeInteragir())
            {
                tabua.FecharHamburguer();
            }
        }
    }

    private bool PodeInteragir()
    {
        if (playerCamera == null) return false;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interacaoDistancia))
        {
           
            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                return true;
            }
        }

        return false;
    }
}
