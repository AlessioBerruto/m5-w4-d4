using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void NewGame()
    {
        SceneManager.LoadScene("ReverseFantasy");
    }

    public void ExitGame()
    {
        Debug.Log("Game exited"); 
        Application.Quit();       
    }
}
