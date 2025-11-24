using UnityEngine;

public class Bebidas : MonoBehaviour, IPegavel, IInteragivel
{
    public enum TypeDrink {Nada, Soda, Water, Beer, Puro_Coco}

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
            case TypeDrink.Water:

                transform.rotation = Quaternion.Euler(-89.98f, 0f, 0f);
                break;

            case TypeDrink.Beer:

                transform.rotation = Quaternion.Euler(-89.98f, 0f, 0f);
                break;

            case TypeDrink.Soda:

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
            case TypeDrink.Soda: return "Soda";
            case TypeDrink.Water: return "Water";
            case TypeDrink.Beer: return "Beer";
            case TypeDrink.Puro_Coco: return " Puro Coco";
            default: return "Bebida";
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!IsHeld && collision.gameObject.CompareTag("Chao"))
        {
            PlaySound();

            if (type == TypeDrink.Beer)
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
            case TypeDrink.Soda: clip = somRefrigerante; break;
            case TypeDrink.Water: clip = somAgua; break;
            case TypeDrink.Beer: clip = somCerveja; break;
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
