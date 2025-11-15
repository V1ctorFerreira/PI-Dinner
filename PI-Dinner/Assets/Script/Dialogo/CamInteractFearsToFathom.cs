using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public enum TipoComida { Nenhum, Hambúrguer, CachorroKQuente }

public enum HeadLookType { FullLook, PartialLook }

public class NPCInteractTMP : MonoBehaviour, IInteragivel
{
    [Header("Cliente e Player")]
    [SerializeField] private Transform player;
    [SerializeField] private FirstPersonController player1;
    [SerializeField] private Animator anim;

    [Header("Cabeça do NPC")]
    [SerializeField] private Transform headBone;
    [SerializeField] private HeadLookType lookType = HeadLookType.FullLook;
    [SerializeField] private float headTurnSpeed = 5f;
    private Quaternion originalHeadRot;

    [Header("Texto fala cliente")]
    [SerializeField] private TextMeshProUGUI textDisplay;
    [TextArea][SerializeField] private string[] firstDialogue;
    [TextArea][SerializeField] private string[] secondDialogue;
    [TextArea][SerializeField] private string[] thirdDialogue;
    [TextArea][SerializeField] private string[] afterOrderDialogue;
    [TextArea][SerializeField] private string[] wrongOrderDialogue;
    [SerializeField] private float typingSpeed = 0.05f;

    [Header("Mira")]
    [SerializeField] private GameObject crosshair;

    [Header("Motrar Fala")]
    [SerializeField] GameObject falaCliente;

    [Header("Cor dialogo")]
    [SerializeField] private Color dialogueColor = Color.white;

    [Header("Distância de interação")]
    [SerializeField] private float interactDistance = 5f;

    [Header("Destino do cliente")]
    [SerializeField] private Transform destinationPoint;
    [SerializeField] private float walkSpeed = 2f;

    [Header("Som da escrita")]
    [SerializeField] private AudioSource typingAudio;

   [Header("Saída do cliente")]
    [SerializeField] private Transform exitPoint;

    [Header("Pedido do Cliente")]
    [SerializeField] private TipoComida foodType;
    [SerializeField] private string[] requiredIngredients;
    [SerializeField] private string[] forbiddenIngredients;
    [SerializeField] private Bebidas.TypeDrink desiredDrink;

    [Header("Dinheiro Cliente")]
    [SerializeField] private GameObject moneyPrefab;
    [SerializeField] private Transform moneySpawnPoint;

    [Header("Quadro dos Pedido")]
    [SerializeField] private QuadroPedido quadro;

    private bool canInteract = true;
    private int talkCount = 0;
    private bool reachedPoint = false;

    private bool receivedFood = false;
    private bool receivedDrink = false;
    private bool leaving = false;
    private bool finalDialogueRunning = false;
    private bool wrongOrderRunning = false;
   

    void Start()
    {
        textDisplay.color = dialogueColor;

        if (typingAudio != null)
            typingAudio.loop = true;

        if (headBone != null)
            originalHeadRot = headBone.localRotation;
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

        if (!canInteract || finalDialogueRunning || wrongOrderRunning) return;

        DetectOrderItems();

        Ray ray = new Ray(player.position, player.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            if (hit.collider == this.GetComponent<Collider>())
            {
                PlayerPegar playerPickup = player1.GetComponent<PlayerPegar>();
                if (playerPickup != null && playerPickup.IsHoldingItem()) return;

                if (Input.GetButtonDown("Fire1"))
                {
                    canInteract = false;
                    StartCoroutine(StartDialogue());
                }
            }
        }
    }

    void DetectOrderItems()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, 1.5f);
        foreach (Collider c in hits)
        {
            Bebidas drink = c.GetComponent<Bebidas>();
            if (drink != null && !receivedDrink && desiredDrink != Bebidas.TypeDrink.Nada)
            {
                if (drink.GetInteractionText().ToLower() == desiredDrink.ToString().ToLower())
                {
                    receivedDrink = true;
                    Destroy(drink.gameObject);
                    if (quadro != null)
                        quadro.MarcarBebidaEntregue();
                }
                else
                {
                    Destroy(drink.gameObject);
                    StartCoroutine(HandleWrongOrder());
                    return;
                }
            }

            Hamburguer burger = c.GetComponent<Hamburguer>();
            CachorroQuente hotdog = c.GetComponent<CachorroQuente>();
            CarneFatiada meat = c.GetComponent<CarneFatiada>();
            Salsicha sausage = c.GetComponent<Salsicha>();

            if (foodType != TipoComida.Nenhum && !receivedFood && (burger != null || hotdog != null || meat != null || sausage != null))
            {
                bool correctOrder = false;

                if (foodType == TipoComida.Hambúrguer && burger != null)
                    correctOrder = CheckIngredients(burger.gameObject);
                else if (foodType == TipoComida.CachorroKQuente && hotdog != null)
                    correctOrder = CheckIngredients(hotdog.gameObject);
                else if (foodType == TipoComida.Hambúrguer && meat != null)
                    correctOrder = meat.CurrentState == CarneFatiada.State.Cooked;
                else if (foodType == TipoComida.CachorroKQuente && sausage != null)
                    correctOrder = sausage.CurrentState == Salsicha.State.Cooked;

                if (correctOrder)
                {
                    receivedFood = true;
                    Destroy(c.gameObject);
                    if (quadro != null)
                        quadro.MarcarComidaEntregue();
                }
                else
                {
                    Destroy(c.gameObject);
                    StartCoroutine(HandleWrongOrder());
                    return;
                }
            }
        }

        bool foodRequired = foodType != TipoComida.Nenhum;
        bool drinkRequired = desiredDrink != Bebidas.TypeDrink.Nada;
        bool orderComplete = (!foodRequired || receivedFood) && (!drinkRequired || receivedDrink);

        if (orderComplete && !leaving && !finalDialogueRunning)
        {
            finalDialogueRunning = true;
            StartCoroutine(AfterOrderSequence());
            receivedFood = false;
            receivedDrink = false;
        }
    }

    IEnumerator HandleWrongOrder()
    {
        wrongOrderRunning = true;

        player1.playerCanMove = false;
        player1.cameraCanMove = false;
        crosshair.SetActive(false);
        falaCliente.SetActive(false);

        yield return LookAtPlayerHeadRoutine();

        yield return DialogueRoutineSimple(wrongOrderDialogue);

        yield return ResetHeadRotationRoutine();

        player1.playerCanMove = true;
        player1.cameraCanMove = true;
        crosshair.SetActive(true);
        falaCliente.SetActive(true);

        wrongOrderRunning = false;
    }

    IEnumerator DialogueRoutineSimple(string[] lines)
    {
        foreach (string line in lines)
        {
            textDisplay.text = "";
            bool skipTyping = false;

            if (typingAudio != null && typingAudio.clip != null) typingAudio.Play();

            for (int i = 0; i < line.Length; i++)
            {
                textDisplay.text += line[i];

                float timer = 0f;
                while (timer < typingSpeed)
                {
                    if (Input.GetButtonDown("Fire1"))
                    {
                        textDisplay.text = line;
                        skipTyping = true;
                        break;
                    }
                    timer += Time.deltaTime;
                    yield return null;
                }

                if (skipTyping) break;
            }

            if (typingAudio != null && typingAudio.isPlaying) typingAudio.Stop();

            if (skipTyping)
                yield return new WaitUntil(() => !Input.GetButton("Fire1"));

            yield return new WaitUntil(() => Input.GetButtonDown("Fire1"));
            yield return null;
        }

        textDisplay.text = "";
    }

    private bool CheckIngredients(GameObject food)
    {
        List<string> names = new List<string>();
        foreach (Transform child in food.transform)
            names.Add(child.gameObject.name.ToLower());

        foreach (string required in requiredIngredients)
        {
            if (!names.Exists(n => n.Contains(required.ToLower())))
                return false;
        }

        foreach (string forbidden in forbiddenIngredients)
        {
            if (names.Exists(n => n.Contains(forbidden.ToLower())))
                return false;
        }

        return true;
    }

    IEnumerator AfterOrderSequence()
    {
        if (anim != null)
            anim.SetTrigger("GiveMoney");

        yield return new WaitForSeconds(1.2f);
        Instantiate(moneyPrefab, moneySpawnPoint.position, moneySpawnPoint.rotation);

        yield return DialogueAfterOrder();

        if (quadro != null)
            quadro.LimparQuadro();

        NPCManager.Instance.ClienteAtendido(gameObject);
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

           
        }
    }

    IEnumerator StartDialogue()
    {
        string[] currentDialogue;
        if (talkCount == 0) currentDialogue = firstDialogue;
        else if (talkCount == 1) currentDialogue = secondDialogue;
        else currentDialogue = thirdDialogue;

        yield return DialogueRoutine(currentDialogue);
        talkCount++;

        if (quadro != null)
        {
            quadro.gameObject.SetActive(true);
            quadro.AtualizarPedido(foodType.ToString(), requiredIngredients, desiredDrink.ToString());
        }

        canInteract = true;
    }

    IEnumerator DialogueAfterOrder()
    {
        yield return DialogueRoutine(afterOrderDialogue);
        leaving = true;
        anim.SetBool("isWalking", true);
    }

    IEnumerator DialogueRoutine(string[] lines)
    {
        player1.playerCanMove = false;
        player1.cameraCanMove = false;
        crosshair.SetActive(false);
        falaCliente.SetActive(false);

        yield return LookAtPlayerHeadRoutine();

        foreach (string line in lines)
        {
            textDisplay.text = "";
            bool skipTyping = false;

            if (typingAudio != null && typingAudio.clip != null) typingAudio.Play();

            for (int i = 0; i < line.Length; i++)
            {
                textDisplay.text += line[i];

                float timer = 0f;
                while (timer < typingSpeed)
                {
                    if (Input.GetButtonDown("Fire1"))
                    {
                        textDisplay.text = line;
                        skipTyping = true;
                        break;
                    }
                    timer += Time.deltaTime;
                    yield return null;
                }

                if (skipTyping) break;
            }

            if (typingAudio != null && typingAudio.isPlaying) typingAudio.Stop();

            if (skipTyping)
                yield return new WaitUntil(() => !Input.GetButton("Fire1"));

            yield return new WaitUntil(() => Input.GetButtonDown("Fire1"));
            yield return null;
        }

        textDisplay.text = "";

        yield return ResetHeadRotationRoutine();

        player1.playerCanMove = true;
        player1.cameraCanMove = true;
        crosshair.SetActive(true);
        falaCliente.SetActive(true);
    }

    IEnumerator LookAtPlayerHeadRoutine()
    {
        

        if (headBone == null) yield break;

        Quaternion startRot = headBone.localRotation;
        Vector3 targetDir = (player.position - headBone.position).normalized;
        Quaternion targetRot = Quaternion.LookRotation(targetDir);

        if (lookType == HeadLookType.PartialLook)
        {
            targetRot = Quaternion.Slerp(startRot, targetRot, 0.5f); 
        }

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * headTurnSpeed;
            headBone.localRotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }
    }

    IEnumerator ResetHeadRotationRoutine()
    {
        if (headBone == null) yield break;

        Quaternion startRot = headBone.localRotation;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * headTurnSpeed;
            headBone.localRotation = Quaternion.Slerp(startRot, originalHeadRot, t);
            yield return null;
        }

        headBone.localRotation = originalHeadRot;
    }

    public void Interact() { }

    public string GetInteractionText()
    {
        return "Falar";
    }
}
