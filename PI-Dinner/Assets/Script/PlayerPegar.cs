using UnityEngine;

public class PlayerPegar : MonoBehaviour
{
    [SerializeField] private Transform cameraPlayer;
    [SerializeField] private float distanciaMaxima = 3f;
    [SerializeField] private float offsetFrenteCamera = 1f;
    [SerializeField] private float forcaJogar = 3f;

    private CarneBurguer carneNaMao;
    private Outline outlineNaMao;

    private void Update()
    {
        AtualizarCrosshair();

        if (Input.GetButtonDown("Fire1"))
        {
            Ray ray = new Ray(cameraPlayer.position, cameraPlayer.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, distanciaMaxima))
            {
                if (hit.collider.TryGetComponent(out IInteragivel interagivel))
                    interagivel.Interagir();
            }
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

    private void AtualizarCrosshair()
    {
        Ray ray = new Ray(cameraPlayer.position, cameraPlayer.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, distanciaMaxima))
        {
            if (hit.collider.TryGetComponent(out IInteragivel _))
            {
                Crosshair.SetInteragir();
                return;
            }
        }
        Crosshair.SetNormal();
    }

    public void TentarPegar(CarneBurguer carne)
    {
        if (carneNaMao == null)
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
        else
        {
            carneNaMao.SetSegurada(false);

            Rigidbody rb = carneNaMao.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.linearVelocity = cameraPlayer.forward * forcaJogar;
            }

            if (outlineNaMao != null)
                outlineNaMao.enabled = true;

            carneNaMao = null;
            outlineNaMao = null;
        }
    }
}
