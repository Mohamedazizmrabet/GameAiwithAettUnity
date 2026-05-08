using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        Debug.Log("StartGame called!");
        SceneManager.LoadScene(1);
    }

    public void ContinueGame()
    {
        // Load last saved scene (for now same as StartGame)
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        Application.Quit();
        // For editor testing:
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

  
}