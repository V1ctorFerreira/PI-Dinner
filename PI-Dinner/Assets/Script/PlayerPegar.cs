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
    }

    private void FixedUpdate()
    {
        if (heldItem != null)
        {
            Rigidbody rb = heldItem.GetRigidbody();
            if (rb != null)
            {
                rb.useGravity = false;
                rb.isKinematic = false;

                Vector3 targetPos = heldItem is SacoLixo ?
                    playerCamera.position + playerCamera.forward * cameraOffset + new Vector3(0, -0.5f, 0) :
                    playerCamera.position + playerCamera.forward * cameraOffset;

                rb.MovePosition(targetPos);
                rb.MoveRotation(playerCamera.rotation);
            }

            if (heldOutline != null)
                heldOutline.enabled = false;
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

            InTray inTray = (item as MonoBehaviour).GetComponent<InTray>();
            if (inTray != null)
            {
                inTray.bandeja.LiberarSlot(inTray.slotIndex);
                Destroy(inTray);
            }

            Rigidbody rb = heldItem.GetRigidbody();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = false;
                rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            }

            (item as MonoBehaviour).transform.SetParent(null);

            heldOutline = (item as MonoBehaviour).GetComponent<Outline>();
            if (heldOutline != null)
                heldOutline.enabled = false;
        }
        else
        {
            heldItem.SetHeld(false);

            Rigidbody rb = heldItem.GetRigidbody();
            if (rb != null)
            {
                rb.useGravity = true;
                rb.isKinematic = false;
                rb.collisionDetectionMode = CollisionDetectionMode.Discrete;

                if (heldItem is Faca faca)
                    rb.linearVelocity = playerCamera.forward * throwForceFaca;
                else
                    rb.linearVelocity = playerCamera.forward * throwForce;
            }

            if (heldOutline != null)
                heldOutline.enabled = true;

            heldItem = null;
            heldOutline = null;
        }
    }
}
