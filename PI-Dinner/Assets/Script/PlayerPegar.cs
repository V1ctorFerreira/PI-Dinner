using UnityEngine;

public class PlayerPegar : MonoBehaviour
{
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float maxDistance = 3f;
    [SerializeField] private float cameraOffset = 1f;
    [SerializeField] private float throwForce = 3f;
    [SerializeField] private float throwForceFaca = 8f;

    [Header("Sons")]
    [SerializeField] private AudioClip throwSoundDefault;
    [SerializeField] private AudioClip pickupSound;
    private AudioSource audioSource;

    
    [Header("Player")]
   [SerializeField] private FirstPersonController playerController;

    private IPegavel heldItem;
    private Outline heldOutline;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

      
        if (playerController == null)
            playerController = GetComponent<FirstPersonController>();
    }

    private void Update()
    {
        UpdateCrosshair();

       
        if (Input.GetButtonDown("Fire1"))
        {
            if (playerController != null && !playerController.playerCanMove)
            {
               
                return;
            }

            Ray ray = new Ray(playerCamera.position, playerCamera.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
            {
                if (hit.collider.TryGetComponent(out IInteragivel interactable))
                    interactable.Interact();
            }
        }

      
        if (Input.GetButtonDown("Fire2"))
        {
            DropItem();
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

                Vector3 targetPos = heldItem is SacoLixo
                    ? playerCamera.position + playerCamera.forward * cameraOffset + new Vector3(0, -0.5f, 0)
                    : playerCamera.position + playerCamera.forward * cameraOffset;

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
        if (item is Faca faca)
        {
            if (!faca.IsHeld && faca.stuck)
            {
                ForceDropItem();
                faca.ResetKnifeState(); 
            }
        }
        else
        {
            Faca facaNaCena = FindObjectOfType<Faca>();
            if (facaNaCena != null && !facaNaCena.IsHeld)
            {
                facaNaCena.ResetKnifeState();
            }
        }

        if (heldItem == null)
        {
            heldItem = item;
            heldItem.SetHeld(true);

            var bandejaComp = (item as MonoBehaviour).GetComponent<ItemBandeja>();
            if (bandejaComp != null)
                Destroy(bandejaComp);

            (item as MonoBehaviour).transform.SetParent(null);

            heldOutline = (item as MonoBehaviour).GetComponent<Outline>();
            if (heldOutline != null)
                heldOutline.enabled = false;

            Rigidbody rb = heldItem.GetRigidbody();
            if (rb != null)
            {
                rb.useGravity = false;
                rb.isKinematic = false;
                rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            }

            if (pickupSound != null && audioSource != null)
                audioSource.PlayOneShot(pickupSound);

            if (ItemSegurando.Instance != null)
                ItemSegurando.Instance.Appear();
        }
        else
        {
            PickUpItem();
        }
    }

    private void PickUpItem()
    {
        if (heldItem == null) return;

        heldItem.SetHeld(false);

        Rigidbody rb = heldItem.GetRigidbody();
        if (rb != null)
        {
            rb.useGravity = true;
            rb.collisionDetectionMode = CollisionDetectionMode.Discrete;

            if (heldItem is Faca faca)
            {
                rb.linearVelocity = playerCamera.forward * throwForceFaca;
                faca.MarkThrown();
            }
            else
            {
                rb.linearVelocity = playerCamera.forward * throwForce;

                if (throwSoundDefault != null && audioSource != null)
                    audioSource.PlayOneShot(throwSoundDefault);
            }
        }

        if (heldOutline != null)
            heldOutline.enabled = false;

        heldItem = null;
        heldOutline = null;

        if (ItemSegurando.Instance != null)
            ItemSegurando.Instance.Hide();
    }

    private void DropItem()
    {
        if (heldItem == null) return;

        heldItem.SetHeld(false);

        Rigidbody rb = heldItem.GetRigidbody();
        if (rb != null)
        {
            rb.useGravity = true;
            rb.collisionDetectionMode = CollisionDetectionMode.Discrete;
            rb.linearVelocity = Vector3.zero;
        }

        if (heldOutline != null)
            heldOutline.enabled = false;

        heldItem = null;
        heldOutline = null;

        if (ItemSegurando.Instance != null)
            ItemSegurando.Instance.Hide();
    }

    public bool IsHoldingItem()
    {
        return heldItem != null;
    }
    public void ForceDropItem()
    {
        if (heldItem == null) return;

        heldItem.SetHeld(false);

        Rigidbody rb = heldItem.GetRigidbody();
        if (rb != null)
        {
            rb.useGravity = true;
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
        }

        if (heldOutline != null)
            heldOutline.enabled = true;

        heldItem = null;
        heldOutline = null;

        if (ItemSegurando.Instance != null)
            ItemSegurando.Instance.Hide();
    }
}
