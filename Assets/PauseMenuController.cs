using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private string listaSceneName = "Listas";
    [SerializeField] private string menuSceneName = "Menu";

    public static bool IsPaused { get; private set; }
    public static double TotalPausedDspDuration { get; private set; }

    private double pauseStartDspTime;

    private void Start()
    {
        IsPaused = false;
        TotalPausedDspDuration = 0d;
        Time.timeScale = 1f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (IsPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        if (IsPaused) return;

        IsPaused = true;
        pauseStartDspTime = AudioSettings.dspTime;
        Time.timeScale = 0f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }
    }

    public void ResumeGame()
    {
        if (!IsPaused) return;

        TotalPausedDspDuration += AudioSettings.dspTime - pauseStartDspTime;
        IsPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    public void GoToLista()
    {
        Time.timeScale = 1f;
        IsPaused = false;
        SceneManager.LoadScene(listaSceneName);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        IsPaused = false;
        SceneManager.LoadScene(menuSceneName);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
        IsPaused = false;
    }
}