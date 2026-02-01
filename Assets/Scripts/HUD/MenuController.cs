using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuController : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string gameSceneName = "SampleScene";

    [Header("Sound Settings")]
    [SerializeField] private AudioSource buttonAudioSource; // Referência ao AudioSource do botão
    [SerializeField] private float delayBeforeSceneLoad = 0.3f; // Delay antes de carregar cena

    private bool isTransitioning = false;

    private void Start()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void PlayGame()
    {
        if (!isTransitioning)
        {
            StartCoroutine(PlayGameWithDelay());
        }
    }

    private IEnumerator PlayGameWithDelay()
    {
        isTransitioning = true;

        // Espera o som tocar (ou um tempo fixo)
        yield return new WaitForSecondsRealtime(delayBeforeSceneLoad);

        // Carrega a cena
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        if (!isTransitioning)
        {
            StartCoroutine(QuitGameWithDelay());
        }
    }

    private IEnumerator QuitGameWithDelay()
    {
        isTransitioning = true;

        // Espera o som tocar
        yield return new WaitForSecondsRealtime(delayBeforeSceneLoad);

        // Fecha o jogo
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}