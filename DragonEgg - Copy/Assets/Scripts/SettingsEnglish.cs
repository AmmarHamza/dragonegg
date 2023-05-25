using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsEnglish : MonoBehaviour
{
    public void EnglishToRussian()
    {
        SceneManager.LoadScene("MainMenuRussian");
    }
}
