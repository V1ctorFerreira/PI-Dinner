using UnityEngine;

public class PlayerCarne : MonoBehaviour
{
    [SerializeField] private Transform cameraPlayer;
    [SerializeField] private float distanciaMaximaParaPegar = 2f;
    [SerializeField] private float offsetFrenteCamera = 1f;
    [SerializeField] private float forcaJogar = 5f;

    private CarneBurguer carneNaMao;
    private Outline outlineNaMao;

    private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            if (carneNaMao == null)
                TentarPegarCarne();
            else
                SoltarCarne();
        }

        if (carneNaMao != null)
        {
            carneNaMao.transform.position = cameraPlayer.position + cameraPlayer.forward * offsetFrenteCamera;
            carneNaMao.transform.rotation = cameraPlayer.rotation;

            if (outlineNaMao != null)
                outlineNaMao.enabled = false;

            Rigidbody rb = carneNaMao.GetComponent<Rigidbody>();
            if (rb != null)
                rb.isKinematic = true;
        }
    }

    private void TentarPegarCarne()
    {
        Ray ray = new Ray(cameraPlayer.position, cameraPlayer.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, distanciaMaximaParaPegar))
        {
            if (hit.collider.TryGetComponent(out CarneBurguer carne))
            {
                carneNaMao = carne;
                carneNaMao.SetSegurada(true);

                outlineNaMao = carne.GetComponent<Outline>();
                if (outlineNaMao != null)
                    outlineNaMao.enabled = false;

                Rigidbody rb = carneNaMao.GetComponent<Rigidbody>();
                if (rb != null)
                    rb.isKinematic = true;
            }
        }
    }

    private void SoltarCarne()
    {
        if (carneNaMao == null) return;

        carneNaMao.SetSegurada(false);

        Rigidbody rb = carneNaMao.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.velocity = cameraPlayer.forward * forcaJogar;
        }

        if (outlineNaMao != null)
            outlineNaMao.enabled = true;

        carneNaMao = null;
        outlineNaMao = null;
    }
}
