using System.Collections;
using UnityEngine;
using TMPro;

public class NPCInteractTMP : MonoBehaviour
{
    [Header("Cleinte e Player")]
    [SerializeField] private LookAtFunction lookAtScript;
    [SerializeField] private Transform player;
    [SerializeField] private FirstPersonController player1;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform npcFacePoint;
    [SerializeField] private Animator anim;

    [Header("Texto fala cliente")]
    [SerializeField] private TextMeshProUGUI textDisplay;
    [TextArea][SerializeField] private string[] firstDialogue;
    [TextArea][SerializeField] private string[] secondDialogue;
    [TextArea][SerializeField] private string[] thirdDialogue;
    [SerializeField] private float typingSpeed = 0.05f;

    [Header("Mira")]
    [SerializeField] private GameObject mira;

    [Header("Cor dialogo")]
    [SerializeField] private Color dialogueColor = Color.white;

    [Header("Distancia de interaçao pra falar")]
    [SerializeField] private float interactDistance = 5f;

    [Header("Zoom")]
    [SerializeField] private float zoomFOV = 30f;
    [SerializeField] private float zoomSpeed = 8f;

    [Header("Local do cliente ir")]
    [SerializeField] private Transform destinationPoint;

    [Header("Velocidade dele")]
    [SerializeField] private float walkSpeed = 2f;

    [Header("Som Escrita")]
    [SerializeField] private AudioSource typingAudio;

    [Header("Sino para tocar quando chegar")]
    [SerializeField] private Sino sino;

    private bool canInteract = true;
    private int talkCount = 0;
    private float originalFOV;
    private Quaternion originalRot;
    private bool reachedPoint = false;

    void Start()
    {
        if (playerCamera != null)
            originalFOV = playerCamera.fieldOfView;

        textDisplay.color = dialogueColor;

        if (typingAudio != null)
            typingAudio.loop = true;
    }

    void Update()
    {
       
        if (!reachedPoint)
        {
            MoveToPoint();
            return;
        }

       
        if (!canInteract) return;


        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            if (hit.collider == this.GetComponent<Collider>())
            {
                
                PlayerPegar playerPegar = player1.GetComponent<PlayerPegar>();
                if (playerPegar != null && playerPegar.IsHoldingItem()) return;

                if (Input.GetButtonDown("Fire1"))
                {
                    canInteract = false;
                    StartCoroutine(StartDialogue());
                }
            }
        }
    }

    void MoveToPoint()
    {
        anim.SetBool("isWalking", true);
        transform.position = Vector3.MoveTowards(transform.position, destinationPoint.position, Time.deltaTime * walkSpeed);

        Vector3 dir = destinationPoint.position - transform.position;
        dir.y = 0;
        if (dir != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(dir);

        if (Vector3.Distance(transform.position, destinationPoint.position) < 0.2f)
        {
            reachedPoint = true;
            anim.SetBool("isWalking", false);

            Vector3 targetDir = destinationPoint.forward;
            targetDir.y = 0;
            if (targetDir != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(targetDir);

            if (sino != null)
            {
                sino.Interact();
            }
        }
    }

    IEnumerator StartDialogue()
    {
        lookAtScript.IKActive = true;

        player1.playerCanMove = false;
        player1.cameraCanMove = false;
        mira.SetActive(false);

        originalRot = playerCamera.transform.rotation;
        StartCoroutine(LookAtTarget(npcFacePoint.position));
        yield return StartCoroutine(ZoomCamera(playerCamera.fieldOfView, zoomFOV));
        yield return new WaitForSeconds(0.2f);

        string[] currentDialogue;

        if (talkCount == 0)
            currentDialogue = firstDialogue;
        else if (talkCount == 1)
            currentDialogue = secondDialogue;
        else
            currentDialogue = thirdDialogue;

        foreach (string line in currentDialogue)
        {
            textDisplay.text = "";

            if (typingAudio != null)
                typingAudio.Play();

            foreach (char c in line)
            {
                textDisplay.text += c;
                yield return new WaitForSeconds(typingSpeed);
            }

            if (typingAudio != null)
                typingAudio.Stop();

            yield return new WaitUntil(() => Input.GetButtonDown("Fire1"));
        }

        textDisplay.text = "";
        talkCount++;

        lookAtScript.IKActive = false;
        player1.playerCanMove = true;
        player1.cameraCanMove = true;
        mira.SetActive(true);

        yield return StartCoroutine(ZoomCamera(playerCamera.fieldOfView, originalFOV));
        StartCoroutine(RestoreOriginalRotation());

        canInteract = true;
    }

    IEnumerator RestoreOriginalRotation()
    {
        Quaternion startRot = playerCamera.transform.rotation;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * 5f;
            playerCamera.transform.rotation = Quaternion.Slerp(startRot, originalRot, t);
            yield return null;
        }
        playerCamera.transform.rotation = originalRot;
    }

    IEnumerator ZoomCamera(float startFOV, float targetFOV)
    {
        float elapsed = 0f;
        float duration = Mathf.Abs(startFOV - targetFOV) / zoomSpeed;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            playerCamera.fieldOfView = Mathf.Lerp(startFOV, targetFOV, elapsed / duration);
            yield return null;
        }
        playerCamera.fieldOfView = targetFOV;
    }

    IEnumerator LookAtTarget(Vector3 targetPos)
    {
        Quaternion startRot = playerCamera.transform.rotation;
        Quaternion targetRot = Quaternion.LookRotation((targetPos - playerCamera.transform.position).normalized);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * 2f;
            playerCamera.transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }
    }
}
