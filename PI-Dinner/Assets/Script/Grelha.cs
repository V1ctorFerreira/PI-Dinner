using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Grelha : MonoBehaviour
{
    [Header("Tempos de cozimento")]
    [SerializeField] private float tempoParaAssar = 5f;
    [SerializeField] private float tempoParaQueimar = 10f;

    [Header("Partícula de fumaça")]
    [SerializeField] private ParticleSystem particulaFumaca;

    private CarneBurguer carneAtual;
    private float timer;

    private void Start()
    {
        if (particulaFumaca != null)
            particulaFumaca.Stop();
    }

    private void Update()
    {
        if (carneAtual == null)
            return;

        
        timer += Time.deltaTime;

       
        if (particulaFumaca != null)
        {
            Vector3 posParticula = carneAtual.transform.position + Vector3.up * 0.01f;
            particulaFumaca.transform.position = posParticula;

          
            if ((carneAtual.estadoAtual == CarneBurguer.Estado.Crua ||
                 carneAtual.estadoAtual == CarneBurguer.Estado.Assada) &&
                !particulaFumaca.isPlaying)
            {
                particulaFumaca.Play();
            }

          
            if (carneAtual.estadoAtual == CarneBurguer.Estado.Queimada &&
                particulaFumaca.isPlaying)
            {
                particulaFumaca.Stop();
            }
        }

       
        if (carneAtual.estadoAtual == CarneBurguer.Estado.Crua && timer >= tempoParaAssar)
        {
            carneAtual.Assar();
            timer = 0f;
        }
        else if (carneAtual.estadoAtual == CarneBurguer.Estado.Assada && timer >= tempoParaQueimar - tempoParaAssar)
        {
            carneAtual.Queimar();
            timer = 0f;
        }
    }

   

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out CarneBurguer carne))
        {
            ColocarCarne(carne);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out CarneBurguer carne))
        {
            RemoverCarneDaGrelha(carne);
        }
    }
   public void ColocarCarne(CarneBurguer carne)
    {
        if (carneAtual == null)
        {
            carneAtual = carne;
            timer = 0f;
        }
    }

    public void RemoverCarneDaGrelha(CarneBurguer carne)
    {
        if (carneAtual == carne)
        {
            carneAtual = null;
            timer = 0f;
            if (particulaFumaca != null && particulaFumaca.isPlaying)
                particulaFumaca.Stop();
        }
    }

    
}
