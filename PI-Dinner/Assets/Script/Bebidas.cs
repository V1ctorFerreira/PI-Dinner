using UnityEngine;

public class Bebidas : MonoBehaviour, IPegavel, IInteragivel
{
    public enum TypeDrink {Nada, Refrigerante, Água, Cerveja, Puro_Coco}

    [Header("Bebida")]
    [SerializeField] private TypeDrink type;

    [Header("Codigo player pegar")]
    [SerializeField] private PlayerPegar player;

    [Header("Particula vidro quebrado")]
    [SerializeField] private ParticleSystem brokenGlass;

    [Header("Audio ao cair")]
    [SerializeField] private AudioClip somRefrigerante;
    [SerializeField] private AudioClip somAgua;
    [SerializeField] private AudioClip somCerveja;
    [SerializeField] private AudioClip somCoco;

    private Rigidbody rb;
    public bool IsHeld { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    public TypeDrink GetTypeDrink()
    {
        return type;
    }

    public void SetHeld(bool held)
    {
        IsHeld = held;
        rb.isKinematic = held;
    }

    private void LateUpdate()
    {
        if (!IsHeld) return;

        switch (type)
        {
            case TypeDrink.Água:

                transform.rotation = Quaternion.Euler(-89.98f, 0f, 0f);
                break;

            case TypeDrink.Cerveja:

                transform.rotation = Quaternion.Euler(-89.98f, 0f, 0f);
                break;

            case TypeDrink.Refrigerante:

                transform.rotation = Quaternion.Euler(-89.98f, 0f, 0f);
                break;


            case TypeDrink.Puro_Coco:

                transform.rotation = Quaternion.Euler(0, 0f, 0f);
                break;
        }
    }


    public Rigidbody GetRigidbody() => rb;

    public void Interact()
    {
        if (player != null)
            player.TryPickUp(this);
    }

    public string GetInteractionText()
    {
        switch (type)
        {
            case TypeDrink.Refrigerante: return "Refrigerante";
            case TypeDrink.Água: return "Água";
            case TypeDrink.Cerveja: return "Cerveja";
            case TypeDrink.Puro_Coco: return " Puro Coco";
            default: return "Bebida";
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!IsHeld && collision.gameObject.CompareTag("Chao"))
        {
            PlaySound();

            if (type == TypeDrink.Cerveja)
            {
                Broken();
            }
        }
    }

    private void PlaySound()
    {
        AudioClip clip = null;

        switch (type)
        {
            case TypeDrink.Refrigerante: clip = somRefrigerante; break;
            case TypeDrink.Água: clip = somAgua; break;
            case TypeDrink.Cerveja: clip = somCerveja; break;
            case TypeDrink.Puro_Coco: clip = somCoco; break;
        }

        if (clip != null)
        {
            
            GameObject tempAudio = new GameObject("SomBebida");
            tempAudio.transform.position = transform.position;
            AudioSource a = tempAudio.AddComponent<AudioSource>();
            a.PlayOneShot(clip);
            Destroy(tempAudio, clip.length); 
        }
    }

    private void Broken()
    {
        if (brokenGlass != null)
        {
            ParticleSystem ps = Instantiate(brokenGlass, transform.position, Quaternion.identity);
            Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
        }

        Destroy(gameObject);
    }
}
