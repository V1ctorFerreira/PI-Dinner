using UnityEngine;

public class Lixeira : MonoBehaviour, IInteragivel
{
    [Header("Balanco")]
    [SerializeField] private float maxAngle = 3.9f;
    [SerializeField] private float duration = 1f;

    [Header("Som")]
    [SerializeField] private AudioClip throwSound; 
    private AudioSource audioSource;

    private float initialRotationX;
    private bool isSwinging = false;

    private void Start()
    {
        initialRotationX = transform.localEulerAngles.x;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
           
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.TryGetComponent(out IPegavel throwable))
        {
            Rigidbody rb = throwable.GetRigidbody();
            if (rb != null && rb.linearVelocity.magnitude > 0.7f)
            {
                Destroy(rb.gameObject);

                
                if (throwSound != null)
                    audioSource.PlayOneShot(throwSound);

                
                StartCoroutine(Swing());
            }
        }
    }

    private System.Collections.IEnumerator Swing()
    {
        if (isSwinging) yield break;
        isSwinging = true;

        float time = 0f;
        while (time < duration)
        {
            float x = initialRotationX + Mathf.Sin(time / duration * Mathf.PI * 2) * maxAngle;
            transform.localEulerAngles = new Vector3(x, transform.localEulerAngles.y, transform.localEulerAngles.z);
            time += Time.deltaTime;
            yield return null;
        }

        transform.localEulerAngles = new Vector3(initialRotationX, transform.localEulerAngles.y, transform.localEulerAngles.z);
        isSwinging = false;
    }

    public void Interact() { }

    public string GetInteractionText()
    {
        return "Trash can";
    }
}