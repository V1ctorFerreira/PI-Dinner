using UnityEngine;

public class PlayerPegar : MonoBehaviour
{
    [Header("camera player")]
    [SerializeField] private Transform playerCamera;
    [Header("Distancia pegar")]
    [SerializeField] private float maxDistance = 3f;
    [SerializeField] private float cameraOffset = 1f;
    [Header("força jogar")]
    [SerializeField] private float throwForce = 3f;

    private CarneBurguer heldMeat;
    private Outline heldOutline;

    private void Update()
    {
        UpdateCrosshair();

        if (Input.GetButtonDown("Fire1"))
        {
            Ray ray = new Ray(playerCamera.position, playerCamera.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
            {
                if (hit.collider.TryGetComponent(out IInteragivel interactable))
                    interactable.Interact();
            }
        }

        if (heldMeat != null)
        {
            heldMeat.transform.position = playerCamera.position + playerCamera.forward * cameraOffset;
            heldMeat.transform.rotation = playerCamera.rotation;

            if (heldOutline != null)
                heldOutline.enabled = false;

            Rigidbody rb = heldMeat.GetComponent<Rigidbody>();
            if (rb != null)
                rb.isKinematic = true;
        }
    }

    private void UpdateCrosshair()
    {
        Ray ray = new Ray(playerCamera.position, playerCamera.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {
            if (hit.collider.TryGetComponent(out IInteragivel _))
            {
                Crosshair.SetInteract();
                return;
            }
        }
        Crosshair.SetNormal();
    }

    public void TryPickUp(CarneBurguer meat)
    {
        if (heldMeat == null)
        {
            heldMeat = meat;
            heldMeat.SetHeld(true);

            heldOutline = meat.GetComponent<Outline>();
            if (heldOutline != null)
                heldOutline.enabled = false;

            Rigidbody rb = heldMeat.GetComponent<Rigidbody>();
            if (rb != null)
                rb.isKinematic = true;
        }
        else
        {
            heldMeat.SetHeld(false);

            Rigidbody rb = heldMeat.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.linearVelocity = playerCamera.forward * throwForce;
            }

            if (heldOutline != null)
                heldOutline.enabled = true;

            heldMeat = null;
            heldOutline = null;
        }
    }
}
