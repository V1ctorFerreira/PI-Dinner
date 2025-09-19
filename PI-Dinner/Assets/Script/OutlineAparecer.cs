using UnityEngine;

public class OutlineAparecer : MonoBehaviour
{
    [Header("Configuração  Raycast")]
    [SerializeField] private float alcance = 5f;
    [SerializeField] private LayerMask camadaInterativa;

    private Outline objetoAtual;

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, alcance, camadaInterativa))
        {
            Outline outline = hit.collider.GetComponent<Outline>();

            if (outline != null)
            {
                if (objetoAtual != outline)
                {
                    DesativarAnterior();
                    objetoAtual = outline;
                    objetoAtual.enabled = true;
                }
            }
            else
            {
                DesativarAnterior();
            }
        }
        else
        {
            DesativarAnterior();
        }
    }

    void DesativarAnterior()
    {
        if (objetoAtual != null)
        {
            objetoAtual.enabled = false;
            objetoAtual = null;
        }
    }
}
