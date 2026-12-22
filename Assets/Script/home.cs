using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public string gameSceneName = "Hell1"; 
    public string firstSceneName = "Hell1"; 

    void Start()
    {
        gameSceneName = PlayerPrefs.GetString("LastSavedScene", gameSceneName);
    }
    public void StartGame()
    {
        Time.timeScale = 1f; 

        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Application.Quit(); 
    }

    public void Restart()
    {
        PlayerPrefs.DeleteAll();

        SceneManager.LoadScene(firstSceneName);  
    }
}