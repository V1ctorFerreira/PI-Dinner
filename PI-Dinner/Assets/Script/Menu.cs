using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Playables;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class Menu : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject pressAnyKeyScreen;
    [SerializeField] private GameObject mainMenuPanel;

    [Header("Idioma")]
    [SerializeField] private GameObject painelLinguage;
    [SerializeField] private Button br;
    [SerializeField] private Button eua;

    private bool idiomaSelecionado = false;

    [Header("Timeline")]
    [SerializeField] private PlayableDirector introTimeline;

    [Header("Som")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip moveSound;
    [SerializeField] private AudioClip confirmSound;

    [Header("Cena do Jogo")]
    [SerializeField] private string gameSceneName = "GameScene";

    [Header("Botões Menu")]
    [SerializeField] private Button[] menuButtons;
    [SerializeField] private GameObject selectionIndicator;
    [SerializeField] private float indicatorOffsetX = -120f;
    [SerializeField] private float indicatorOffsetY = 5f;

    [Header("Cor")]
    [SerializeField] private Color normalTextColor = Color.white;
    [SerializeField] private Color selectedTextColor = Color.yellow;

    [Header("Fade")]
    [SerializeField] private CanvasGroup fadeCanvas;
    [SerializeField] private float fadeDuration = 1.5f;

    private bool introStarted = false;
    private bool introFinished = false;
    private int currentIndex = 0;
    private bool menuActive = false;

    private void Start()
    {
       
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        mainMenuPanel.SetActive(false);
        pressAnyKeyScreen.SetActive(false);
        painelLinguage.SetActive(true);

        if (selectionIndicator)
            selectionIndicator.SetActive(false);

        foreach (var btn in menuButtons)
            SetButtonTextColor(btn, normalTextColor);

      
        if (fadeCanvas)
        {
            fadeCanvas.alpha = 1f;
            fadeCanvas.gameObject.SetActive(true);
            StartCoroutine(FadeIn());
        }
    }

    private void Update()
    {
     
        if (!idiomaSelecionado) return;

        if (!introStarted && Input.anyKeyDown)
        {
            StartCoroutine(PlayIntroTimeline());
            return;
        }

        if (menuActive)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
                MoveSelection(-1);

            else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
                MoveSelection(1);

            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
                ConfirmSelection();
        }
    }

    private IEnumerator PlayIntroTimeline()
    {
        introStarted = true;
        pressAnyKeyScreen.SetActive(false);

        introFinished = false;

        if (introTimeline)
        {
            introTimeline.Play();
            introTimeline.stopped += OnIntroFinished;
        }

        yield return new WaitUntil(() => introFinished);
        yield return StartCoroutine(FadeOut());
        yield return new WaitForSeconds(0.5f);

        mainMenuPanel.SetActive(true);
        menuActive = true;

     
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        yield return StartCoroutine(FadeIn());

        SelectButton(currentIndex);
    }

    private void OnIntroFinished(PlayableDirector director)
    {
        introFinished = true;
        introTimeline.stopped -= OnIntroFinished;
    }

    private void MoveSelection(int direction)
    {
        if (menuButtons.Length == 0) return;

        SetButtonTextColor(menuButtons[currentIndex], normalTextColor);

        currentIndex += direction;
        if (currentIndex < 0) currentIndex = menuButtons.Length - 1;
        else if (currentIndex >= menuButtons.Length) currentIndex = 0;

        SelectButton(currentIndex);
        PlaySound(moveSound);
    }

    private void SelectButton(int index)
    {
        Button btn = menuButtons[index];
        if (btn == null) return;

        foreach (var b in menuButtons)
            SetButtonTextColor(b, normalTextColor);

        SetButtonTextColor(btn, selectedTextColor);
        btn.Select();

        if (selectionIndicator)
        {
            selectionIndicator.SetActive(true);

            RectTransform btnRect = btn.GetComponent<RectTransform>();
            Vector3 buttonPos = btnRect.position;

            selectionIndicator.transform.position = new Vector3(
                buttonPos.x + indicatorOffsetX,
                buttonPos.y + indicatorOffsetY,
                buttonPos.z
            );
        }
    }

    private void SetButtonTextColor(Button button, Color color)
    {
        TMP_Text text = button.GetComponentInChildren<TMP_Text>();
        if (text != null)
            text.color = color;
    }

    private void ConfirmSelection()
    {
        PlaySound(confirmSound);
        Button btn = menuButtons[currentIndex];
        if (btn != null)
            btn.onClick.Invoke();
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }

    public void PlayGame()
    {
        StartCoroutine(LoadGameSceneWithFade());
    }

    private IEnumerator LoadGameSceneWithFade()
    {
        yield return new WaitForSeconds(confirmSound != null ? confirmSound.length : 0f);
        yield return StartCoroutine(FadeOut());
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        PlaySound(confirmSound);
        StartCoroutine(QuitAfterSound());
    }

    private IEnumerator QuitAfterSound()
    {
        yield return new WaitForSeconds(confirmSound != null ? confirmSound.length : 0f);
        Application.Quit();
    }

    private IEnumerator FadeIn()
    {
        if (fadeCanvas == null) yield break;

        fadeCanvas.gameObject.SetActive(true);
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            fadeCanvas.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        fadeCanvas.alpha = 0f;
        fadeCanvas.gameObject.SetActive(false);
    }

    private IEnumerator FadeOut()
    {
        if (fadeCanvas == null) yield break;

        fadeCanvas.gameObject.SetActive(true);
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            fadeCanvas.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        fadeCanvas.alpha = 1f;
    }

   
    private IEnumerator FadeOutLanguagePanel()
    {
        CanvasGroup cg = painelLinguage.GetComponent<CanvasGroup>();

        if (cg == null)
        {
            cg = painelLinguage.AddComponent<CanvasGroup>();
            cg.alpha = 1f;
        }

        float duration = 0.8f;
        float time = 0f;

        while (time < duration)
        {
            cg.alpha = Mathf.Lerp(1f, 0f, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        cg.alpha = 0f;
        painelLinguage.SetActive(false);
    }

   
    public void DesativePainelLinguage()
    {
        idiomaSelecionado = true;

        
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

       
        StartCoroutine(FadeOutLanguagePanel());

       
        pressAnyKeyScreen.SetActive(true);
    }
}
