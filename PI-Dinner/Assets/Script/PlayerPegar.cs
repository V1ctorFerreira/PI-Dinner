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

    private IPegavel heldItem;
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

        if (heldItem != null)
        {
            Transform t = (heldItem as MonoBehaviour).transform;
            t.position = playerCamera.position + playerCamera.forward * cameraOffset;
            t.rotation = playerCamera.rotation;

            if (heldOutline != null)
                heldOutline.enabled = false;

            Rigidbody rb = heldItem.GetRigidbody();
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

    public void TryPickUp(IPegavel item)
    {
        if (heldItem == null)
        {
            heldItem = item;
            heldItem.SetHeld(true);

            heldOutline = (item as MonoBehaviour).GetComponent<Outline>();
            if (heldOutline != null)
                heldOutline.enabled = false;

            Rigidbody rb = heldItem.GetRigidbody();
            if (rb != null)
                rb.isKinematic = true;
        }
        else
        {
            heldItem.SetHeld(false);

            Rigidbody rb = heldItem.GetRigidbody();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.linearVelocity = playerCamera.forward * throwForce;
            }

            if (heldOutline != null)
                heldOutline.enabled = true;

            heldItem = null;
            heldOutline = null;
        }
    }
}
