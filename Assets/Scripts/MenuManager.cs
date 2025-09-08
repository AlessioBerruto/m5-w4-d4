using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject winMenuCanvas;
    [SerializeField] private GameObject loseMenuCanvas;

    void Start()
    {
        if (winMenuCanvas != null) winMenuCanvas.SetActive(false);
        if (loseMenuCanvas != null) loseMenuCanvas.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ShowWinMenu()
    {
        if (winMenuCanvas != null) winMenuCanvas.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ShowLoseMenu()
    {
        if (loseMenuCanvas != null) loseMenuCanvas.SetActive(true);
        Time.timeScale = 0f;
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
