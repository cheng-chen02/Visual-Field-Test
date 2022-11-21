using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenuScript : MonoBehaviour
{
    public void PlayButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void ExitButton()
    {
        UnityEditor.EditorApplication.isPlaying = false;
    }
    public void GoSettingsMenu()
    {
        SceneManager.LoadScene("SettingsMenu");
    }
    public void GoMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
