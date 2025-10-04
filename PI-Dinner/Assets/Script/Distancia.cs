using UnityEngine;
using UnityEngine.UI;
public class Distancia : MonoBehaviour
{
    [Header("Player distancia do lugar")]
    [SerializeField] private Transform player;        
    [SerializeField] private Transform targetPoint;   
    [SerializeField] private Image fadeImage;          

    [Header("Distancia de escurecer")]
    [SerializeField] private float startFadeDistance = 30f; 
    [SerializeField] private float maxFadeDistance = 100f;   
    [SerializeField, Range(0f, 1f)] private float maxDarkness = 0.5f; 

    private void Update()
    {
        float distance = Vector3.Distance(player.position, targetPoint.position);

       
        float t = Mathf.InverseLerp(startFadeDistance, maxFadeDistance, distance);
        float alpha = Mathf.Lerp(0f, maxDarkness, t);

        Color color = fadeImage.color;
        color.a = alpha;
        fadeImage.color = color;
    }
}