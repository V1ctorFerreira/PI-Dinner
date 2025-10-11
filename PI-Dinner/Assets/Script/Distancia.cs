using UnityEngine;
using UnityEngine.UI;

public class Distancia : MonoBehaviour
{
    [Header("Player distancia do lugar")]
    [SerializeField] private Transform player;
    [SerializeField] FirstPersonController player2;
    [SerializeField] private Transform targetPoint;
    [SerializeField] private Image fadeImage;

    [Header("Distancia de escurecer")]
    [SerializeField] private float startFadeDistance = 30f;
    [SerializeField] private float maxFadeDistance = 100f;
    [SerializeField, Range(0f, 1f)] private float maxDarkness = 0.5f;

    [Header("PLayer chegando no alcançe maximo")]
    [SerializeField] private float moveSpeed = 4.2f;
    [SerializeField] private float stopDistance = 13f;
    [SerializeField] private float rotationSpeed = 5f; 

    private bool isMoving = false;

    private void Update()
    {
        float distance = Vector3.Distance(player.position, targetPoint.position);

        float t = Mathf.InverseLerp(startFadeDistance, maxFadeDistance, distance);
        float alpha = Mathf.Lerp(0f, maxDarkness, t);

        Color color = fadeImage.color;
        color.a = alpha;
        fadeImage.color = color;

       
        if (distance >= maxFadeDistance)
        {
            isMoving = true;
            player2.playerCanMove = false;
            player2.cameraCanMove = false;
        }

        
        if (isMoving)
        {
            Vector3 direction = (targetPoint.position - player.position).normalized;

           
            player.position += direction * moveSpeed * Time.deltaTime;

           
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                player.rotation = Quaternion.Slerp(player.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }

            
            if (Vector3.Distance(player.position, targetPoint.position) <= stopDistance)
            {
                isMoving = false;
                player2.playerCanMove = true;
                player2.cameraCanMove = true;
            }
        }
    }
}
