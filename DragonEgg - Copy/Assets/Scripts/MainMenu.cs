using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("EggChoiceEnglish");
    }
    public void SettingsScreen()
    {
        SceneManager.LoadScene("SettingsEnglish");
    }
    
}
