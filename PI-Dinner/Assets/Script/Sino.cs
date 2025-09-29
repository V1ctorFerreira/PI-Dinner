using UnityEngine;
using System.Collections;
public class Sino : MonoBehaviour, IInteragivel
{
    [Header("Tremida")]
    [SerializeField] private float amplitude = 30f;
    [SerializeField] private float duracao = 1f;

    [Header("Bandeja")]
    [SerializeField] private Bandeja bandeja;

    private bool isRinging = false;
    private Quaternion initialRotation;
    private Vector3 initialPosition;

    private void Awake()
    {
        initialRotation = transform.rotation;
        initialPosition = transform.position;
    }


    public void Interact()
    {
        if (!isRinging)
        {
            StartCoroutine(Tremor());

            
            if (bandeja != null)
            {
                bandeja.ClearTray();
            }
        }
    }

    public string GetInteractionText()
    {
        return "Sino";
    }

    private IEnumerator Tremor()
    {
        isRinging = true;
        float elapsed = 0f;

        while (elapsed < duracao)
        {
            float angle = Mathf.Sin(elapsed * Mathf.PI * 6f) * amplitude * Mathf.Exp(-3f * elapsed / duracao);

            
            transform.rotation = initialRotation * Quaternion.Euler(angle, 0f, 0f);
            transform.position = initialPosition; 

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.rotation = initialRotation;
        transform.position = initialPosition;
        isRinging = false;
    }
}
