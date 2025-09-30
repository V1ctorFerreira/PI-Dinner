using UnityEngine;

public class PlayerPegar : MonoBehaviour
{
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float maxDistance = 3f;
    [SerializeField] private float cameraOffset = 1f;
    [SerializeField] private float throwForce = 3f;
    [SerializeField] private float throwForceFaca = 8f;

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

           
            if (heldItem is SacoLixo)
                t.position = playerCamera.position + playerCamera.forward * cameraOffset + new Vector3(0, -0.5f, 0);
            else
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
            if (hit.collider.TryGetComponent(out IInteragivel interactable))
            {
                Crosshair.SetInteract(interactable.GetInteractionText());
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

            (item as MonoBehaviour).transform.SetParent(null);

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

                if (heldItem is Faca faca)
                {
                    rb.linearVelocity = playerCamera.forward * throwForceFaca;
                    faca.MarkThrown();
                }
                else
                {
                    rb.linearVelocity = playerCamera.forward * throwForce;
                }
            }

            if (heldOutline != null)
                heldOutline.enabled = true;

            heldItem = null;
            heldOutline = null;
        }
    }
}
