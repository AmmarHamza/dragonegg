using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsSpanish : MonoBehaviour
{
    IEnumerator SwitchScene()
    {
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("MainMenuEnglish");
    }
    public void SpanishToEnglish()
    {
        StartCoroutine(SwitchScene());
    }
}
