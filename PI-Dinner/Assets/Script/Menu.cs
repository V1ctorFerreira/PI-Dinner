using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class Menu : MonoBehaviour
{
    [Header("Text Começo")]
    [SerializeField] private GameObject pressAnyKeyScreen;
    [Header("Painel Menu")]
    [SerializeField] private GameObject mainMenuPanel;
    [Header("Animaçao")]
    [SerializeField] private Animator introAnimator;  

    [Header("Som")]
    [SerializeField] private AudioSource clickSound;
    [SerializeField] private AudioSource introSound;

    [Header("Cena do Jogo")]
    [SerializeField] private string gameSceneName = "Dia1";

    private bool introStarted = false;

    void Start()
    {
       
        mainMenuPanel.SetActive(false);
        pressAnyKeyScreen.SetActive(true);
    }

    void Update()
    {
       
        if (!introStarted && Input.anyKeyDown)
        {
            StartCoroutine(StartIntro());
        }
    }

    private IEnumerator StartIntro()
    {
        introStarted = true;

        
        pressAnyKeyScreen.SetActive(false);

        if (introSound) introSound.Play();
        if (introAnimator) introAnimator.SetTrigger("Play");

       
        float waitTime = 0f;
        if (introAnimator)
        {
            AnimatorClipInfo[] clipInfo = introAnimator.GetCurrentAnimatorClipInfo(0);
            if (clipInfo.Length > 0)
                waitTime = clipInfo[0].clip.length;
        }

        yield return new WaitForSeconds(waitTime > 0 ? waitTime : 3f);

        
        mainMenuPanel.SetActive(true);
    }

  
    public void PlayGame()
    {
        if (clickSound) clickSound.Play();
        StartCoroutine(LoadGameScene());
    }

    private IEnumerator LoadGameScene()
    {
        if (clickSound)
            yield return new WaitForSeconds(clickSound.clip.length);

        SceneManager.LoadScene(gameSceneName);
    }

 
    public void QuitGame()
    {
        if (clickSound) clickSound.Play();
        StartCoroutine(QuitAfterSound());
    }

    private IEnumerator QuitAfterSound()
    {
        if (clickSound)
            yield return new WaitForSeconds(clickSound.clip.length);

        Debug.Log("Quitting game...");
        Application.Quit();
    }
}