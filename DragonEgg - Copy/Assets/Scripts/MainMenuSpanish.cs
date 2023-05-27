using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuSpanish : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("EggChoiceSpanish");
    }
    public void SettingsScreen()
    {
        SceneManager.LoadScene("SettingsSpanish");
    }
}
