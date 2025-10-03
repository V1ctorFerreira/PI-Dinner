using System.Collections;
using UnityEngine;
using TMPro;

public class NPCInteractTMP : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] LookAtFunction lookAtScript;
    [SerializeField] Transform player;
    [SerializeField] FirstPersonController player1;
    [SerializeField] Camera playerCamera;
    [SerializeField] Transform npcFacePoint; 

    [Header("Texto fala cliente")]
    [SerializeField] TextMeshProUGUI textDisplay;
    [TextArea][SerializeField] string[] dialogueLines;
    [SerializeField] float typingSpeed = 0.05f;

    [Header("Mira")]
    [SerializeField] GameObject mira;

    [Header("Configuração")]
    [SerializeField] float interactDistance = 5f;
    [SerializeField] float zoomFOV = 30f;
    [SerializeField] float zoomSpeed = 8f;

    private bool canInteract = true;
    private float originalFOV;
    private Quaternion originalRot;

    void Start()
    {
        if (playerCamera != null)
            originalFOV = playerCamera.fieldOfView;
    }

    void Update()
    {
        if (!canInteract) return;

        
        Ray ray = new Ray(player.position, player.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            if (hit.collider == this.GetComponent<Collider>())
            {
                if (Input.GetButtonDown("Fire1"))
                {
                    canInteract = false;
                    StartCoroutine(StartDialogue());
                }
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

        
        foreach (string line in dialogueLines)
        {
            textDisplay.text = "";
            foreach (char c in line)
            {
                textDisplay.text += c;
                yield return new WaitForSeconds(typingSpeed);
            }

            yield return new WaitUntil(() => Input.GetButtonDown("Fire1"));
        }

        
        textDisplay.text = "";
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
