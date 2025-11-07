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

    [Header("Painel de Dificuldade")]
    [SerializeField] private GameObject dificuldadePanel;
    [SerializeField] private Button[] dificuldadeButtons;

    [Header("Timeline")]
    [SerializeField] private PlayableDirector introTimeline;

    [Header("Som")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip moveSound;
    [SerializeField] private AudioClip confirmSound;

    [Header("Músicas")]
    [SerializeField] private AudioClip introMusic;
    [SerializeField] private AudioClip menuMusic;

    [Header("Cena do Jogo")]
    [SerializeField] private string gameSceneName = "GameScene";

    [Header("Botões Menu Principal")]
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
    private bool menuActive = false;
    private bool escolhendoDificuldade = false;
    private int currentIndex = 0;
    private bool ignoreNextInput = false;

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        pressAnyKeyScreen.SetActive(true);
        mainMenuPanel.SetActive(false);

        if (dificuldadePanel)
            dificuldadePanel.SetActive(false);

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

        PlayMusic(introMusic, true);
    }

    private void Update()
    {
        if (!introStarted && Input.anyKeyDown)
        {
            StartCoroutine(PlayIntroTimeline());
            return;
        }

        if (menuActive)
        {
            if (ignoreNextInput)
            {
                if (Input.anyKeyDown == false)
                    ignoreNextInput = false;
                return;
            }

            if (escolhendoDificuldade)
                NavegarEntreBotoes(dificuldadeButtons, EscolherDificuldade);
            else
                NavegarEntreBotoes(menuButtons, ConfirmSelection);
        }
    }

    private void NavegarEntreBotoes(Button[] botoes, System.Action confirmAction)
    {
        if (botoes.Length == 0) return;

        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            MoveSelection(-1, botoes);
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            MoveSelection(1, botoes);
        else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            confirmAction.Invoke();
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

        PlayMusic(menuMusic, true);

        yield return StartCoroutine(FadeIn());
        SelectButton(menuButtons, currentIndex);
    }

    private void OnIntroFinished(PlayableDirector director)
    {
        introFinished = true;
        introTimeline.stopped -= OnIntroFinished;
    }

    private void MoveSelection(int direction, Button[] botoes)
    {
        SetButtonTextColor(botoes[currentIndex], normalTextColor);

        currentIndex += direction;
        if (currentIndex < 0) currentIndex = botoes.Length - 1;
        else if (currentIndex >= botoes.Length) currentIndex = 0;

        SelectButton(botoes, currentIndex);
        PlaySound(moveSound);
    }

    private void SelectButton(Button[] botoes, int index)
    {
        if (botoes.Length == 0) return;

        foreach (var b in botoes)
            SetButtonTextColor(b, normalTextColor);

        Button btn = botoes[index];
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

    private void PlayMusic(AudioClip music, bool loop)
    {
        if (audioSource == null || music == null) return;
        audioSource.Stop();
        audioSource.clip = music;
        audioSource.loop = loop;
        audioSource.Play();
    }

    public void PlayGame()
    {
        dificuldadePanel.SetActive(true);
        escolhendoDificuldade = true;
        currentIndex = 0;
        SelectButton(dificuldadeButtons, currentIndex);
        ignoreNextInput = true;
    }

    private void EscolherDificuldade()
    {
        PlaySound(confirmSound);
        Button btn = dificuldadeButtons[currentIndex];

        if (btn.name.ToLower().Contains("normal"))
            GameSettings.DificuldadeDificil = false;
        else
            GameSettings.DificuldadeDificil = true;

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
}
