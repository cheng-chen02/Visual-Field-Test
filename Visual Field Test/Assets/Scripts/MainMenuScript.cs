using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    public void PlayButton()
    {
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); Before was used
        SceneManager.LoadScene("Game-Initial");
    }
    public void ExitButton()
    {
        UnityEditor.EditorApplication.isPlaying = false;
    }
    public void GoSettingsMenu()
    {
        SceneManager.LoadScene("SettingsMenu");
    }
    public void GoDatabase()
    {
        SceneManager.LoadScene("Database Login");
    }
    public void GoMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
