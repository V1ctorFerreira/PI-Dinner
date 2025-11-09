using UnityEngine;

public class ProgressoComida : MonoBehaviour
{
    [SerializeField] private Transform fill; 
    [SerializeField] private float heightOffset = 0.15f; 
    [SerializeField] private Color startColor = Color.yellow;
    [SerializeField] private Color endColor = Color.red;

    private Material fillMaterial;
    private Transform target;
    private Camera mainCam;

    public void Initialize(Transform targetTransform)
    {
        target = targetTransform;
        mainCam = Camera.main;
        fillMaterial = fill.GetComponent<Renderer>().material;
        UpdateBar(0f);
    }

    private void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = target.position + Vector3.up * heightOffset;

       
        if (mainCam != null)
            transform.LookAt(mainCam.transform);
    }

    public void UpdateBar(float progress)
    {
        progress = Mathf.Clamp01(progress);
        fill.localScale = new Vector3(progress, fill.localScale.y, fill.localScale.z);
        fill.localPosition = new Vector3(-0.5f + progress / 2f, 0, 0);
        fillMaterial.color = Color.Lerp(startColor, endColor, progress);
    }
}