using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuRussian : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("EggChoiceRussian");
    }
    public void SettingsScreen()
    {
        SceneManager.LoadScene("SettingsRussian");
    }
}
