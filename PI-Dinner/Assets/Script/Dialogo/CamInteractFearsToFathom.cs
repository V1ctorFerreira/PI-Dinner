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
    [TextArea][SerializeField] private string[] afterDrinkDialogue;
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

    [Header("Saida Cliente")]
    [SerializeField] private Transform exitPoint;

    [Header("Pedido do cliente")]
    [SerializeField] private Bebidas.TypeDrink pedidoDoCliente;

    [Header("Dinheiro Cliente")]
    [SerializeField] private GameObject dinheiroPrefab;
    [SerializeField] private Transform posicaoEntregaDinheiro;

    private bool canInteract = true;
    private int talkCount = 0;
    private float originalFOV;
    private Quaternion originalRot;
    private bool reachedPoint = false;
    private bool receivedCorrectDrink = false;
    private bool leaving = false;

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
            MoveToPoint(destinationPoint);
            return;
        }

        if (leaving)
        {
            MoveToPoint(exitPoint);
            if (Vector3.Distance(transform.position, exitPoint.position) < 0.2f)
                Destroy(gameObject, 0.5f);
            return;
        }

        if (!canInteract) return;

        DetectDrinkThrow();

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

    void DetectDrinkThrow()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, 1.5f);
        foreach (Collider c in hits)
        {
            Bebidas drink = c.GetComponent<Bebidas>();
            if (drink != null && !receivedCorrectDrink)
            {
               
                if (drink.GetInteractionText().ToLower() == pedidoDoCliente.ToString().ToLower())
                {
                    receivedCorrectDrink = true;
                    Destroy(drink.gameObject);


                    if (dinheiroPrefab != null && posicaoEntregaDinheiro != null)
                    {
                        StartCoroutine(DeliverMoney());
                    }


                    StartCoroutine(DelayedAfterDrinkDialogue());
                    break;
                }
            }
        }
    }

    IEnumerator DelayedAfterDrinkDialogue()
    {
        yield return new WaitForSeconds(3f); 
        StartCoroutine(DialogueAfterDrink());
    }
    IEnumerator DeliverMoney()
    {
       
        if (anim != null)
            anim.SetTrigger("GiveMoney");

        yield return new WaitForSeconds(1.2f);

       
        Instantiate(dinheiroPrefab, posicaoEntregaDinheiro.position, posicaoEntregaDinheiro.rotation);
    }

    void MoveToPoint(Transform point)
    {
        anim.SetBool("isWalking", true);
        Vector3 dir = point.position - transform.position;
        dir.y = 0;

        transform.position = Vector3.MoveTowards(transform.position, point.position, Time.deltaTime * walkSpeed);

        if (dir != Vector3.zero)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 5f);

        if (Vector3.Distance(transform.position, point.position) < 0.2f)
        {
            anim.SetBool("isWalking", false);
            reachedPoint = true;

           
            Vector3 targetDir = point.forward;
            targetDir.y = 0;
            if (targetDir != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(targetDir);

            if (sino != null && point == destinationPoint)
                sino.Interact();
        }
    }

    IEnumerator StartDialogue()
    {
        string[] currentDialogue;
        if (talkCount == 0) currentDialogue = firstDialogue;
        else if (talkCount == 1) currentDialogue = secondDialogue;
        else currentDialogue = thirdDialogue;

        lookAtScript.IKActive = true;
        player1.playerCanMove = false;
        player1.cameraCanMove = false;
        mira.SetActive(false);

        originalRot = playerCamera.transform.rotation;
        StartCoroutine(LookAtTarget(npcFacePoint.position));
        yield return StartCoroutine(ZoomCamera(playerCamera.fieldOfView, zoomFOV));
        yield return new WaitForSeconds(0.2f);

        foreach (string line in currentDialogue)
        {
            textDisplay.text = "";
            if (typingAudio != null && typingAudio.clip != null) typingAudio.Play();

            foreach (char c in line)
            {
                textDisplay.text += c;
                yield return new WaitForSeconds(typingSpeed);
            }

            if (typingAudio != null && typingAudio.isPlaying) typingAudio.Stop();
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

    IEnumerator DialogueAfterDrink()
    {
        canInteract = false;
        lookAtScript.IKActive = true;
        player1.playerCanMove = false;
        player1.cameraCanMove = false;
        mira.SetActive(false);

        originalRot = playerCamera.transform.rotation;
        StartCoroutine(LookAtTarget(npcFacePoint.position));
        yield return StartCoroutine(ZoomCamera(playerCamera.fieldOfView, zoomFOV));
        yield return new WaitForSeconds(0.2f);

        foreach (string line in afterDrinkDialogue)
        {
            textDisplay.text = "";
            if (typingAudio != null && typingAudio.clip != null) typingAudio.Play();

            foreach (char c in line)
            {
                textDisplay.text += c;
                yield return new WaitForSeconds(typingSpeed);
            }

            if (typingAudio != null && typingAudio.isPlaying) typingAudio.Stop();

           
            yield return new WaitUntil(() => Input.GetButtonDown("Fire1"));
        }

        textDisplay.text = "";
        lookAtScript.IKActive = false;

       
        player1.playerCanMove = true;
        player1.cameraCanMove = true;
        mira.SetActive(true);

      
        yield return StartCoroutine(ZoomCamera(playerCamera.fieldOfView, originalFOV));
        StartCoroutine(RestoreOriginalRotation());

       
        leaving = true;
        anim.SetBool("isWalking", true);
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
